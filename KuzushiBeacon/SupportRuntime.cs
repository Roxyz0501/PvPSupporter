using System.Diagnostics;
using System.Numerics;
using System.Text.Json;
using Dalamud.Game.ClientState.Objects.SubKinds;
using Dalamud.Game.ClientState.Objects.Enums;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Client.Game;

namespace KuzushiBeacon;

public sealed partial class Plugin
{
    private readonly List<Observation> observations=[];
    private readonly List<Coverage> areaCandidates=[];
    private readonly List<Observation> attackCandidates = new(3);
    private readonly List<Actor> marked = [];
    private readonly Dictionary<ulong,int> allyVotes = [];
    private readonly Stopwatch supportWatch = new();
    private Coverage currentCoverage;
    private int supportLbCount;
    private readonly Dictionary<ulong,(uint Hp,double At)> hpHistory=[];
    private readonly Dictionary<ulong,float> approachDistances=[];
    private readonly record struct HudAlert(int Id, string Text, double Until, int Priority);
    private readonly Dictionary<int,HudAlert> alerts=[];
    private readonly List<HudAlert> visibleAlerts=[];
    private readonly AlertLatch alertLatch=new();
    private readonly LocalSound localSound=new();
    private readonly Queue<DeathState> preDeath=[];
    private readonly List<ReviewRecord> reviewHistory=[];
    private readonly Dictionary<string,long> commandCounts=[], failureCounts=[];
    private readonly Dictionary<string,(double Ms,long Calls)> costs=[];
    private double nextSupport, supportAt, muteUntil, fullSeconds, lastSupportTime, lowHpSince;
    private double nextPreDeath;
    private bool previousFull, previousOpportunity, previousDead, largeContent;
    private int previousOwn, previousNear, previousFocus, opportunities, peakCoverage;
    private readonly HashSet<ulong> previousMarked=[];
    private readonly Dictionary<int,float> snapshotKuzushi=[];
    private ulong trackedAlly;
    private int nearbyEnemies,nearbyAllies,focusEnemies,sharedTarget;
    private float nearestAlly=float.PositiveInfinity, chiten,guardTime,resilience,selfHpRate;
    private bool fullLb,guardReady,purifyReady,healingCast;
    private List<(uint Id,float Seconds,bool Purify)> selfControls=[];
    private Vector3 allyCenter,retreatDirection;
    private Observation? focusedEnemy, currentObservation;
    private Actor? recommended;
    private int requestPhase;
    private string requestState=>requestPhase switch {1=>L("要求済み","Requested"),2=>L("LB消費確認","LB consumption observed"),_=>L("待機","Idle")};
    private DateTimeOffset? reviewStarted;
    private Task reviewWrite=Task.CompletedTask;
    private int reviewPage;
    private readonly List<ReviewRecord> unsavedReviews=[];
    private readonly object reviewSync=new();
    private int reviewFailures;
    private bool reviewExportPending;
    private readonly List<DeathRecord> deathRecords=[];
    private string reviewStatus="";
    private long supportScans, supportReads, supportDraws;
    private bool coveragePartial;
    private bool sharedSnapshot;
    private SupportOptions S=>config.Support;
    private bool On(int id)=>S.On(id,largeContent);
    private bool Work(int id)=>S.WorkEnabled(id);
    private readonly HashSet<ulong> observedIds=[];
    private bool NotificationsAllowed=>S.Notifications&&!S.DisabledGroups.Contains(5);
    private string L(string ja,string en)=>config.Language=="ja"?ja:en;
    private sealed record ReviewRecord(DateTimeOffset Started,DateTimeOffset Ended,string Note,Dictionary<string,float>? Settings,double? FullSeconds,int? Opportunities,
        int? Peak,Dictionary<string,long>? Commands,Dictionary<string,long>? Failures,DeathRecord[] Deaths,Guid Id=default);
    private sealed record DeathState(uint Hp,uint Mp,uint[] Controls);
    private sealed record DeathRecord(DateTimeOffset At,int? Enemies,int? Allies,double? Survival,DeathState[] States);

    private unsafe static bool Ready(uint action,ulong target)
    {var manager=ActionManager.Instance();return manager!=null&&manager->GetActionStatus(ActionType.Action,action,target)==0;}

    private void SupportUpdate(double now)
    {
        if(!supportMonitorRequested){if(supportAt!=0||sharedSnapshot)ClearSupport(false);return;}
        if(now<nextSupport)return;
        var watch=supportWatch;
        watch.Restart();
        var player=objects.LocalPlayer;
        if(player is null || !player.IsValid()){ClearSupport();nextSupport=now+S.UpdateMs/1000d;return;}
        if(reviewStarted==null&&reviewFailures<3&&Work(86)&&duty.IsDutyStarted&&!reviewCompleted)reviewStarted=DateTimeOffset.UtcNow;
        var elapsed=lastSupportTime==0?0:Math.Clamp(now-lastSupportTime,0,1);
        lastSupportTime=now;
        var job = player.ClassJob.RowId;
        var samurai=job==Rules.SamuraiJob;
        var needLegacyLb=samurai&&(CountHighlightEnabled||OwnHighlightsEnabled&&S.KuzushiFullLbOnly);
        fullLb=(S.NeedsLb(samurai)||needLegacyLb||S.KuzushiFullLbOnly&&(samurai&&Work(31)||Work(36)))&&readFullLb();
        var legacy=samurai&&LegacyScanRequired(fullLb);
        nextSupport=now+S.SnapshotInterval(legacy,config.ScanIntervalMs)/1000d;
        var anyStatus=S.NeedsSelfStatuses;
        healingCast=Work(59)&&player.IsCasting&&player.CastActionId==29055;
        var completeKuzushi=fullLb&&samurai&&(CountHighlightEnabled||Work(41)||Work(89));
        var currentTarget = completeKuzushi || S.NeedsCurrentTarget ? targets.Target?.GameObjectId ?? 0 : 0;
        var needOthers=S.NeedsOtherActors(legacy,fullLb,samurai,trackedAlly!=0,healingCast,currentTarget!=0);
        var notifyAcquisition = samurai && Work(33);
        var needMarked=notifyAcquisition||completeKuzushi||samurai&&(Work(35)||Work(38)||fullLb&&(Work(40)||Work(88)));
        var showCandidates = Work(29);
        var attackRange = SupportOptions.JobRange(job,S.MeleeRange,S.RangedRange);
        var trackFocus = Work(74);
        var checkSeparation = trackedAlly!=0 && Work(68);
        bool separated = false, acquired = false;
        var needRates=Work(27)||Work(28);
        var needSelfRate=Work(47);
        observations.Clear();snapshotKuzushi.Clear();areaCandidates.Clear(); selfControls.Clear();
        attackCandidates.Clear();
        marked.Clear();
        allyVotes.Clear();
        observedIds.Clear();
        currentObservation=null;
        chiten=guardTime=resilience=0;
        var playerId = needOthers || needSelfRate || hpHistory.Count > 0 ? player.GameObjectId : 0;
        var wasHp=needSelfRate ? hpHistory.GetValueOrDefault(playerId) : default;
        selfHpRate=needSelfRate&&wasHp.At>0&&now>wasHp.At?(float)((player.CurrentHp-(double)wasHp.Hp)/(now-wasHp.At)/(Math.Max(1,player.MaxHp))*100):0;
        if(needSelfRate)hpHistory[playerId]=(player.CurrentHp,now);
        if(anyStatus)
            foreach(var status in player.StatusList)
            {
                if(status.RemainingTime<=0)continue;
                if(status.StatusId==1240)chiten=status.RemainingTime;
                if(StatusRules.Guard(status.StatusId))guardTime=status.RemainingTime;
                if(status.StatusId==3248)resilience=status.RemainingTime;
                if(StatusRules.Control(status.StatusId))selfControls.Add((status.StatusId,status.RemainingTime,StatusRules.Purifiable(status.StatusId)));
            }
        var readinessStart=watch.Elapsed.TotalMilliseconds;
        guardReady=Work(50)&&Ready(29054,player.GameObjectId);
        purifyReady=Work(52)&&Ready(29056,player.GameObjectId);
        RecordCost("39/50/52 LB + readiness",watch.Elapsed.TotalMilliseconds-readinessStart);
        int visited=0; bool approachingEnemy=false; nearbyEnemies=nearbyAllies=focusEnemies=sharedTarget=0;nearestAlly=float.PositiveInfinity;allyCenter=Vector3.Zero;
        var needsEnemyStatus=needOthers && S.NeedsEnemyStatuses(legacy,fullLb,samurai);
        var limit = !completeKuzushi && Work(97) ? S.MaxActors : Tracker.MaxCandidates;
        var scanRange = Math.Max(35,Math.Max(config.MaxDistance,S.NearbyRange));
        var origin = needOthers ? player.Position : default;
        var radius = needOthers ? player.HitboxRadius : 0;
        var owner = needOthers ? player.EntityId : 0;
        sharedSnapshot=legacy;
        if(needOthers)
        foreach(var entry in objects.PlayerObjects)
        {
            if(visited++ >= limit)break;
            if(entry is not IPlayerCharacter p || !p.IsValid() || p.EntityId==owner||p.IsDead||p.CurrentHp==0||!p.IsTargetable)continue;
            var id = p.GameObjectId;
            var position = p.Position;
            var hitbox = p.HitboxRadius;
            if(id!=trackedAlly&&!LowHpTarget.InRange(origin,radius,position,hitbox,scanRange))continue;
            var category = GameLowHpTarget.Category(p);
            var enemy = category == ActionManager.TargetCategory.Enemy;
            var ally = category is ActionManager.TargetCategory.Party or ActionManager.TargetCategory.Alliance;
            if(!enemy&&!ally)continue;
            float own=0,other=0;bool guard=false,invulnerable=false;
            if(enemy&&needsEnemyStatus)
                foreach(var st in p.StatusList)
                {
                    if(st.RemainingTime<=0||!float.IsFinite(st.RemainingTime))continue;
                    if(st.StatusId==Rules.KuzushiStatus){if(st.SourceId==owner)own=Math.Max(own,st.RemainingTime);else if(Rules.ValidId(st.SourceId))other=Math.Max(other,st.RemainingTime);}
                    guard|=StatusRules.Guard(st.StatusId);invulnerable|=StatusRules.Invulnerable(st.StatusId);
                }
            var hp = p.CurrentHp;
            var old=needRates ? hpHistory.GetValueOrDefault(id) : default;
            var rate=needRates&&old.At>0&&now>old.At?(float)((hp-(double)old.Hp)/(now-old.At)):0;
            if(needRates)hpHistory[id]=(hp,now);
            if(needRates||healingCast)observedIds.Add(id);
            var item=new Observation(new(p.ObjectIndex,p.EntityId,id,position,true,true),hp,p.MaxHp,hitbox,enemy,ally,
                p.TargetObjectId,own,other,guard,invulnerable,rate,rate>0);
            observations.Add(item);
            if(id==currentTarget)currentObservation??=item;
            if(legacy&&own>0)snapshotKuzushi[item.Actor.Index]=own;
            if(needMarked&&own>0&&item.Eligible(S.ZantetsukenExcludeGuard,S.ZantetsukenExcludeInvulnerable))
            {
                marked.Add(item.Actor);
                if(notifyAcquisition && !acquired)acquired = !previousMarked.Contains(id);
            }
            var distance=item.Distance(origin,radius);
            if(healingCast&&enemy)
            {
                approachingEnemy |= SupportMath.ObserveApproach(approachDistances,id,distance);
            }
            if(enemy)
            {
                if(distance<=S.NearbyRange)nearbyEnemies++;
                if(item.Target==playerId)focusEnemies++;
                if(showCandidates&&distance<=attackRange&&item.Eligible(S.ExcludeGuard,S.ExcludeInvulnerable))
                    SupportMath.AddAttackCandidate(attackCandidates,item);
            }
            if(ally)
            {
                nearestAlly=Math.Min(nearestAlly,distance);
                if(distance<=S.NearbyRange){nearbyAllies++;allyCenter+=position;}
                if(item.Target!=0&&item.Target==currentTarget)sharedTarget++;
                if(trackFocus)allyVotes[item.Target]=allyVotes.GetValueOrDefault(item.Target)+1;
                if(checkSeparation&&id==trackedAlly)separated=distance>S.Separation;
            }
        }
        if(nearbyAllies>0)allyCenter/=nearbyAllies;
        // Bounded history: remove actors not observed this tick. No names/IDs persist to disk.
        foreach(var key in hpHistory.Keys)
            if(key==playerId ? !needSelfRate : !needRates||!observedIds.Contains(key))hpHistory.Remove(key);
        foreach(var key in approachDistances.Keys)
            if(!healingCast||!observedIds.Contains(key))approachDistances.Remove(key);
        currentCoverage=currentObservation is {} current&&(Work(20)||Work(21)||Work(23))?SupportMath.Count(current,observations,S.AreaRadius,S.LowHpPercent,S.ExcludeGuard,S.ExcludeInvulnerable):default;
        var focusStart=watch.Elapsed.TotalMilliseconds;
        focusedEnemy=trackFocus ? SupportMath.MostFocused(observations,allyVotes) : null;
        RecordCost("74 ally focus",watch.Elapsed.TotalMilliseconds-focusStart);
        var retreatStart=watch.Elapsed.TotalMilliseconds;
        retreatDirection=Work(75)&&nearbyEnemies>0?SupportMath.Retreat(origin,observations,S.NearbyRange):Vector3.Zero;
        RecordCost("75 retreat direction",watch.Elapsed.TotalMilliseconds-retreatStart);
        RecordCost("snapshot",watch.Elapsed.TotalMilliseconds);
        var geometryStart=watch.Elapsed.TotalMilliseconds;coveragePartial=false;
        if(S.NeedsAreaComparison)
        {
            foreach(var center in observations)
            {
                if(!center.Enemy||!center.Eligible(S.ExcludeGuard,S.ExcludeInvulnerable)||center.Distance(origin,radius)>attackRange)continue;
                areaCandidates.Add(SupportMath.Count(center,observations,S.AreaRadius,S.LowHpPercent,S.ExcludeGuard,S.ExcludeInvulnerable));
                if(Work(97)&&watch.Elapsed.TotalMilliseconds-geometryStart>=S.BudgetMs){coveragePartial=true;break;}
            }
            areaCandidates.Sort((a,b)=>b.Count!=a.Count?b.Count.CompareTo(a.Count):a.Center.Actor.EntityId.CompareTo(b.Center.Actor.EntityId));
        }
        RecordCost("area",watch.Elapsed.TotalMilliseconds-geometryStart);
        var opportunity=fullLb&&marked.Count>0;
        recommended=null;supportLbCount=0;
        var lbStart=watch.Elapsed.TotalMilliseconds;
        if(opportunity&&completeKuzushi)
        {
            var best=Zantetsuken.FindBest(marked,origin,currentTarget,zantetsukenAction.CanReach);
            recommended=best.Target;supportLbCount=best.Count;if(Work(89))peakCoverage=Math.Max(peakCoverage,best.Count);
        }
        RecordCost("41/89 LB coverage",watch.Elapsed.TotalMilliseconds-lbStart);
        if(Work(87)&&previousFull&&fullLb)fullSeconds+=elapsed;
        if(Work(88)&&opportunity&&!previousOpportunity)opportunities++;
        var dead=player.IsDead;
        var low=false;
        if(!dead&&Work(46))
        {
            var maxHp=player.MaxHp;
            low=(maxHp==0?100:100f*player.CurrentHp/maxHp)<=S.LowHpPercent;
        }
        if(Work(93)&&!low&&!dead)lowHpSince=0;
        Alert(24,areaCandidates.Count>0&&areaCandidates[0].Count>=S.AlertCount,now,2);
        Alert(33,acquired,now,2,false);
        Alert(35,previousOwn>0&&marked.Count==0,now,1,false);
        Alert(39,fullLb,now,2);Alert(40,opportunity,now,3);
        Alert(46,low,now,10);Alert(47,!dead&&selfHpRate<=-S.RapidLossPercent,now,9);
        if(Work(93)&&Work(46)&&NotificationsAllowed&&low&&alerts.ContainsKey(46)&&lowHpSince==0)lowHpSince=now;
        if(!Work(93))lowHpSince=0;
        Alert(48,!dead&&Work(48)&&player.CurrentMp<S.LowMp,now,5);
        Alert(57,focusEnemies>=S.FocusCount,now,8);
        Alert(58,nearbyEnemies-previousNear>=S.NearbyIncrease,now,7,false);
        Alert(59,healingCast&&approachingEnemy,now,8,false);
        Alert(63,nearbyEnemies-nearbyAllies-1>=S.Disadvantage,now,6);
        Alert(65,nearbyEnemies>0&&nearbyAllies==0,now,7);
        Alert(68,separated,now,4);
        if(Work(60)&&!dead&&now>=nextPreDeath)
        {nextPreDeath=now+.5;preDeath.Enqueue(new(player.CurrentHp,player.CurrentMp,selfControls.Select(c=>c.Id).ToArray()));while(preDeath.Count>10)preDeath.Dequeue();}
        if(dead&&!previousDead&&(Work(60)||Work(92)||Work(93)))
        {
            deathRecords.Add(new(DateTimeOffset.UtcNow,Work(92)?nearbyEnemies:null,Work(92)?nearbyAllies:null,
                Work(93)&&lowHpSince>0?now-lowHpSince:null,Work(60)?preDeath.ToArray():[]));
            if(deathRecords.Count>50)deathRecords.RemoveAt(0);preDeath.Clear();lowHpSince=0;
        }
        previousDead=dead;previousFull=fullLb;previousOpportunity=opportunity;previousOwn=marked.Count;
        previousMarked.Clear();
        if(notifyAcquisition)foreach(var target in marked)previousMarked.Add(target.ObjectId);
        previousNear=nearbyEnemies;previousFocus=focusEnemies;

        supportAt=now;supportScans++;supportReads+=visited;RecordCost("total",watch.Elapsed.TotalMilliseconds);
    }
    private void RecordCost(string name,double ms)
    {if(!Work(100))return;var prev=costs.GetValueOrDefault(name);costs[name]=(ms,prev.Calls+1);}
    private void Alert(int id,bool condition,double now,int priority,bool stable=true)
    {
        if(!Work(id)||!NotificationsAllowed){alertLatch.Observe(id,false,now,0);alerts.Remove(id);return;}
        if(!condition&&stable&&Work(26))alerts.Remove(id);
        if(!stable)alertLatch.Observe(id,false,now,0);
        if(!alertLatch.Observe(id,condition,now,stable&&Work(25)?S.StableSeconds:0))return;
        alerts[id]=new(id,"! "+FeatureCatalog.Name(id,config.Language),now+3,priority);
        // Select the audible notification after every condition has been evaluated.
    }
    private double lastSoundAlert;
    private void CollectAlerts(double now)
    {
        visibleAlerts.Clear();
        if(alerts.Count==0||!NotificationsAllowed)return;
        var prioritize=Work(79);
        var latest=lastSoundAlert;
        foreach(var alert in alerts.Values)
        {
            if(alert.Until<=now||!Work(alert.Id))continue;
            latest=Math.Max(latest,alert.Until);
            // Stable order for ties. A new sound may belong to an alert below the first three rows.
            var index=visibleAlerts.Count;
            while(index>0 && (prioritize ? visibleAlerts[index-1].Priority<alert.Priority : visibleAlerts[index-1].Id>alert.Id))
                index--;
            visibleAlerts.Insert(index,alert);
        }
        if(!S.Sound||now<muteUntil||latest<=lastSoundAlert)return;
        foreach(var alert in visibleAlerts)
        {
            if(alert.Until<=lastSoundAlert)continue;
            lastSoundAlert=latest;
            var tone=Work(80)?alert.Id is >=33 and <=35?S.KuzushiTone:alert.Id is 39 or 40?S.LbTone:S.DangerTone:0;
            localSound.Play(now,S.Volume,tone);
            break;
        }
    }
    private void ClearSupport(bool clearTracking=true)
    {
        observations.Clear();snapshotKuzushi.Clear();areaCandidates.Clear();hpHistory.Clear();approachDistances.Clear();alerts.Clear();alertLatch.Clear();previousMarked.Clear();
        previousFull=previousOpportunity=previousDead=false;previousOwn=previousNear=previousFocus=0;
        supportAt=nextSupport=lastSupportTime=lowHpSince=0;recommended=null;if(clearTracking)trackedAlly=0;sharedSnapshot=false;supportLbCount=0;
        attackCandidates.Clear();marked.Clear();allyVotes.Clear();observedIds.Clear();focusedEnemy=null;
        labelSnapshotAt=0;labelTargets.Clear();hudRows.Clear();visibleAlerts.Clear();
        localSound.Stop();lastSoundAlert=0;currentObservation=null;currentCoverage=default;coveragePartial=false;selfControls.Clear();
    }
    private bool reviewCompleted;
    private void SupportDutyStarted(Dalamud.Game.DutyState.IDutyStateEventArgs _)
    { FinishReview(); reviewCompleted=false; Reconcile(); if(config.Enabled&&client.IsPvPExcludingDen&&On(86)&&reviewFailures<3)reviewStarted=DateTimeOffset.UtcNow; }
    private void SupportDutyEnded(Dalamud.Game.DutyState.IDutyStateEventArgs _)
    { FinishReview(); reviewCompleted=true; }
    private void FinishReview()
    {
        // A started segment was authorized while recording was enabled. Finish it once on disable.
        if(reviewStarted is {} started)
        {
            var record=new ReviewRecord(started,DateTimeOffset.UtcNow,On(94)?S.MatchNote:"",On(94)?new Dictionary<string,float>{{"MeleeRange",S.MeleeRange},{"RangedRange",S.RangedRange},{"AreaRadius",S.AreaRadius},{"LowHpPercent",S.LowHpPercent},{"AlertCount",S.AlertCount}}:null,On(87)?fullSeconds:null,
                On(88)?opportunities:null,On(89)?peakCoverage:null,On(90)?new(commandCounts):null,On(91)?new(failureCounts):null,deathRecords.ToArray(),Guid.NewGuid());
            reviewHistory.Add(record);if(reviewHistory.Count>100)reviewHistory.RemoveAt(0);
            lock(reviewSync) unsavedReviews.Add(record);
            QueueReviewWrite(false);
        }
        reviewStarted=null;fullSeconds=0;opportunities=peakCoverage=0;commandCounts.Clear();failureCounts.Clear();deathRecords.Clear();preDeath.Clear();
    }
    private void QueueReviewWrite(bool export)
    {
        if(export && (disposed||reviewExportPending))return;
        // At most one disk job. Match boundaries apply backpressure instead of dropping records.
        if(!export)reviewWrite.GetAwaiter().GetResult();
        var exported=export?reviewHistory.TakeLast(20).ToArray():[];
        if(export)reviewExportPending=true;
        reviewWrite=reviewWrite.ContinueWith(_=>
        {
            try
            {
                ReviewRecord[] pending;
                lock(reviewSync)pending=unsavedReviews.ToArray();
                if(reviewFailures<3)
                    foreach(var row in pending)
                    { reviewStore.Save(row,row.Started);lock(reviewSync)unsavedReviews.Remove(row);reviewFailures=0; }
                if(export)reviewStore.Export(exported);
            }
            catch(Exception ex)
            {
                reviewFailures++;
                if(reviewFailures==1||reviewFailures==3)log.Error(ex,"Review save failed; retained for manual retry. Automatic writes stop after three failures.");
                reviewStatus=HistoryFilesView.Text(config.Language,14);
            }
            finally {if(export)reviewExportPending=false;}
        },TaskScheduler.Default);
        if(export)reviewStatus=L("匿名集計の保存を予約しました","Anonymous export queued");
    }
    private void RetryReview()
    {reviewWrite.GetAwaiter().GetResult();reviewFailures=0;QueueReviewWrite(false);}
    private void CountCommand(string name,bool success,string reason)
    {
        if(On(90))commandCounts[name]=commandCounts.GetValueOrDefault(name)+1;
        if(!success&&On(91))failureCounts[reason]=failureCounts.GetValueOrDefault(reason)+1;
    }
}
