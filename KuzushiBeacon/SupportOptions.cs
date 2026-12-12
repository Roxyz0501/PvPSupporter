using System.Numerics;

namespace KuzushiBeacon;

public sealed record Feature(int Id, int Group, string Japanese, string English);

public static class FeatureCatalog
{
    public static readonly Feature[] All = [
        new(4,0,"画面内の敵だけを選択","Select on-screen enemies only"),
        new(16,1,"現在のターゲットまでの距離を表示","Target distance"), new(17,1,"射程内・射程外で表示色を変える","Range colors"),
        new(18,1,"自分の攻撃範囲を円で表示","Player range ring"),new(19,1,"ターゲット中心の範囲を円で表示","Target area preview"),
        new(20,1,"範囲内の敵人数","Enemies in area"),new(21,1,"範囲内の低HP人数","Low-HP enemies in area"),
        new(22,1,"巻き込み上位3候補","Top three area candidates"),new(23,1,"現在対象と最適対象の比較","Current versus best coverage"),
        new(24,1,"人数条件の通知","Coverage threshold alert"),new(25,1,"通知前の条件安定を確認","Require stable alert conditions"),
        new(26,1,"条件解除で通知を消す","Clear alerts when conditions end"),new(27,1,"対象のHP減少速度","Target HP loss rate"),
        new(28,1,"回復した対象を表示","Highlight healed targets"),new(29,1,"攻撃候補一覧","Attack candidate list"),new(30,1,"候補を選んだ理由","Selection reasons"),
        new(31,2,"敵の頭上に崩しの残り秒数を表示","Kuzushi remaining time"),new(32,2,"崩しが切れる直前に色を変える","Expiring Kuzushi color"),
        new(33,2,"新しく崩しが付いたら音で通知","New Kuzushi sound"),
        new(35,2,"崩しがすべて消えたら通知","All Kuzushi ended"),new(36,2,"他の侍の崩しを区別","Distinguish other samurai Kuzushi"),
        new(37,2,"地天の残り時間","Chiten timer"),new(38,2,"地天終了後の崩し残存","Kuzushi remaining after Chiten"),
        new(39,8,"LBが満タンになったら通知","LB ready alert"),new(40,2,"LB満タンで崩しが付いたら通知","LB and Kuzushi opportunity"),
        new(41,2,"最も多く巻き込める敵にマーカーを表示","Recommended Zantetsuken target"),
        new(43,2,"指定人数以上を巻き込めるときだけ斬鉄剣を要求","Minimum Zantetsuken coverage"),new(44,2,"斬鉄剣の待機・要求済み状態を表示","Zantetsuken request state"),
        new(45,2,"斬鉄剣の人数予測に関する注意を表示","Estimated hit conditions"),
        new(46,3,"低HP警告","Low HP alert"),new(47,3,"HP急減警告","Rapid HP loss"),new(48,3,"低MP警告","Low MP alert"),
        new(49,3,"快気の残り回数目安","Estimated Recuperate uses"),new(50,3,"防御の使用可能表示","Guard readiness"),
        new(51,3,"防御終了カウントダウン","Guard countdown"),new(52,3,"浄化の使用可能表示","Purify readiness"),
        new(53,3,"浄化対象の状態を強調","Highlight purifiable effects"),new(54,3,"状態異常の残り時間","Crowd-control timers"),
        new(55,3,"耐性の残り時間","Resilience timer"),new(56,3,"自分を狙う敵の観測数","Observed enemies targeting you"),
        new(57,3,"集中攻撃の可能性","Possible focus fire"),new(58,3,"近距離の敵増加警告","Nearby enemy increase"),
        new(59,3,"回復詠唱中の接近警告","Enemies approaching during Elixir"),new(60,3,"死亡直前の状態メモ","Pre-death state history"),
        new(61,4,"周囲の味方人数","Nearby allies"),new(62,4,"周囲の敵味方人数","Local team counts"),
        new(63,4,"人数不利警告","Local disadvantage alert"),new(64,4,"最寄りの味方までの距離","Nearest ally distance"),
        new(65,4,"孤立警告","Isolation alert"),new(66,4,"味方集団の中心方向","Direction to ally centroid"),
        new(67,4,"指定した味方のマーカー","Tracked ally marker"),new(68,4,"追跡する味方との距離警告","Tracked ally separation"),
        new(69,4,"低HPの味方を強調","Highlight low-HP allies"),
        new(71,4,"味方への支援射程","Friendly target support range"),
        new(73,4,"味方との対象一致人数","Allies sharing your target"),new(74,4,"味方に狙われている敵","Most focused enemy"),
        new(75,4,"退避方向の目安","Approximate retreat direction"),
        new(77,5,"コンテンツ別設定","Content-specific profiles"),new(78,5,"戦闘中だけ詳細表示","Detailed display only in combat"),
        new(79,5,"重要通知を優先","Prioritize critical alerts"),new(80,5,"通知の種類別SE","Per-category sounds"),
        new(82,5,"色と記号を併用","Colorblind symbols"),
        new(83,5,"画面外の追跡対象の方向","Offscreen tracked ally direction"),new(84,5,"重なる表示をずらす","Separate overlapping labels"),
        new(85,5,"遠い対象の表示を縮小","Scale distant labels"),
        new(86,6,"試合ごとのローカル記録","Local match summaries"),new(87,6,"LB満タンの保持時間","Time holding full LB"),
        new(88,6,"崩しとLBが揃った回数","Kuzushi and LB opportunities"),new(89,6,"最大巻き込み人数","Maximum observed coverage"),
        new(90,6,"対象選択コマンドを使った回数を記録","Target command counts"),new(91,6,"対象なしの理由集計","Unavailable target reasons"),
        new(92,6,"死亡時の近隣人数","Nearby counts at death"),new(93,6,"低HP警告後の生存時間","Survival after low-HP warning"),
        new(94,6,"設定比較用の試合メモ","Match settings note"),new(95,6,"匿名集計の書き出し","Anonymous summary export"),
        new(96,7,"使っていない機能の計算を省く","Scan only required features"),new(97,7,"混雑時の処理予算","Processing budgets"),
        new(98,7,"更新が止まった古い情報を表示から消す","Expire stale display data"),new(99,7,"検証モード：候補を調べるだけで操作しない","Dry run without targeting or actions"),
        new(100,7,"処理別の負荷表示","Processing-stage performance metrics")
    ];
    public static readonly IReadOnlyDictionary<int,Feature> ById=All.ToDictionary(f=>f.Id);
    public static string Name(int id, string? language) => ById.TryGetValue(id, out var feature)
        ? language == "ja" ? feature.Japanese : feature.English
        : id.ToString();
    public static string Group(int id, string? language) => (language == "ja"
        ? new[] { "対象選択", "攻撃機会", "崩し・侍", "生存支援", "味方・位置取り", "通知・表示", "振り返り", "軽量化・検証" }
        : new[] { "Targeting", "Opportunities", "Samurai", "Survival", "Allies", "Alerts / display", "Review", "Performance" })[id];
    public static string FontText => string.Join("", All.Select(f => f.Japanese + f.English));
}

public sealed class SupportOptions
{
    public HashSet<int> Features = [25,26,79,84,96,97,98];
    public HashSet<int> DisabledGroups = [];
    public bool Notifications = true, Sound;
    public float Volume = .25f;
    public int KuzushiTone = 1, LbTone = 2, DangerTone;
    public bool ExcludeGuard, ExcludeInvulnerable = true, ZantetsukenExcludeGuard, ZantetsukenExcludeInvulnerable = true;
    public float MeleeRange = 3, RangedRange = 20, AllyRange = 20, AreaRadius = 5, NearbyRange = 20;
    public float LowHpPercent = 30, LowMp = 2000, RapidLossPercent = 25, ExpiringSeconds = 1, StableSeconds = .5f;
    public int MuteSeconds = 60;
    public int MinimumZantetsuken = 1, AlertCount = 3, FocusCount = 3, NearbyIncrease = 3, Disadvantage = 2;
    public int UpdateMs = 200, MaxActors = 200, MaxDraw = 30;
    public float BudgetMs = 2, StaleSeconds = .8f, Separation = 20, TextSize = 18;
    public Vector4 GoodColor = new(.2f,1,.6f,1), BadColor = new(1,.25f,.2f,1), OtherColor = new(.5f,.7f,1,1);
    public string MatchNote = "";
    public bool LedgerEnabled;
    public bool KuzushiDisplay=true, OwnKuzushiDisplay=true, KuzushiFullLbOnly;
    public bool ZantetsukenSupport=true, SamuraiNotifications=true;
    public bool PurifyBeforeZantetsuken = false;
    public bool CommandMarker=true, ConfirmedRing=true;
    public bool ShowZantetsukenRange = true;
    public Vector4 ZantetsukenRangeColor = new(1f,.76f,.2f,.9f);
    public float ZantetsukenRangeWidth = 2f;
    public float ZantetsukenRangeHeight = .5f;
    public float CommandMarkerSize=18, CommandMarkerHeight=4.5f, CommandMarkerSeconds=3;
    public Vector4 CommandMarkerColor=new(1,.25f,.8f,1);
    public float ConfirmedRingWidth=2, ConfirmedRingHeight=0, ConfirmedRingSeconds=2;
    public Vector4 ConfirmedRingColor=new(.2f,1,.8f,.9f);
    public bool FocusOverhead = true, FocusHud = true;
    public float FocusSize = 24, FocusHeight = 3.5f;
    public Vector4 FocusColor = new(1,.3f,.2f,1);
    public bool BestMarker=true, BestLine;
    public Vector4 TimerColor=new(1,.9f,.2f,1), ExpiringColor=new(1,.25f,.2f,1);
    public float TimerSize=18, TimerHeight=3;
    public Vector4 BestMarkerColor=new(.2f,1,.6f,1), BestLineColor=new(.2f,1,.6f,.85f);
    public float BestMarkerSize=14, BestMarkerHeight=4, BestLineWidth=1.5f, BestLineHeight=.8f;
    public bool KuzushiVisible(bool fullLb) => KuzushiDisplay&&(!KuzushiFullLbOnly||fullLb);

    // Profiles override the new-feature set only; common language/support and legacy controls stay global.
    public HashSet<int>? SmallFeatures, LargeFeatures;
    [Newtonsoft.Json.JsonIgnore, System.Text.Json.Serialization.JsonIgnore]
    public bool CurrentLarge;
    public HashSet<int> ActiveFeatures(bool? large = null) => Features.Contains(77) && !DisabledGroups.Contains(5)
        ? ((large ?? CurrentLarge) ? LargeFeatures : SmallFeatures) ?? Features : Features;
    public bool Selected(int id) => (id == 77 ? Features : ActiveFeatures()).Contains(id);
    public void SetFeature(int id,bool enabled)
    {
        var set=id==77?Features:ActiveFeatures();
        if(enabled)set.Add(id);else set.Remove(id);
    }
    public void SetCategoryFeatures(int group,bool enabled)
    {
        // Capture before toggling profile selection (77), which changes ActiveFeatures.
        var active=ActiveFeatures();
        foreach(var feature in FeatureCatalog.All.Where(f=>f.Group==group&&(!enabled||f.Id!=99)))
        {
            var set=feature.Id==77?Features:active;
            if(enabled)set.Add(feature.Id);else set.Remove(feature.Id);
        }
    }
    public void SetAllFeatures(bool enabled)
    {
        foreach(var set in new[]{Features,SmallFeatures,LargeFeatures}.Where(s=>s!=null))
        {set!.Clear();if(enabled)set.UnionWith(FeatureCatalog.All.Where(f=>f.Id!=99).Select(f=>f.Id));}
        if(enabled)DisabledGroups.Clear();
    }
    private static readonly HashSet<int> NotificationFeatures = [24,33,35,39,40,46,47,48,57,58,59,63,65,68];
    // Saved switches remain intact when a parent or all output styles are off.
    public bool WorkEnabled(int id) => On(id)
        && (!NotificationFeatures.Contains(id) || Notifications && !DisabledGroups.Contains(5))
        && (id != 41 || BestMarker || BestLine)
        && (id != 56 || FocusHud || FocusOverhead)
        && (id != 93 || WorkEnabled(46));
    private bool AnyWork(params ReadOnlySpan<int> ids) { foreach(var id in ids)if(WorkEnabled(id))return true;return false; }
    public bool NeedsSelfStatuses => AnyWork(37,38,51,53,54,55,60);
    private bool NeedsKuzushiActors(bool full,bool samurai) =>
        KuzushiVisible(full)&&WorkEnabled(36) || samurai && (AnyWork(33,35,38)
        || KuzushiVisible(full)&&WorkEnabled(31) || full&&AnyWork(40,41,88,89));
    public bool NeedsEnemyStatuses(bool legacy,bool full=true,bool samurai=true) => legacy || !On(96) || NeedsKuzushiActors(full,samurai)
        || (ExcludeGuard||ExcludeInvulnerable) && (NeedsAreaComparison||AnyWork(20,21,29));
    public bool NeedsCurrentTarget => AnyWork(16,17,19,20,21,23,27,28,71,73);
    public bool NeedsOtherActors(bool legacy,bool full=true,bool samurai=true,bool tracking=true,bool healing=true,bool hasTarget=true) => legacy || NeedsKuzushiActors(full,samurai)
        || tracking&&AnyWork(67,68,83) || healing&&WorkEnabled(59)
        || hasTarget&&AnyWork(16,17,19,20,21,71,73)
        || AnyWork(22,23,24,27,28,29,56,57,58,61,62,63,64,65,66,69,74,75,92);
    public bool NeedsAreaComparison => AnyWork(22,23,24);
    public bool NeedsLb(bool samurai) => AnyWork(39,87) || samurai && AnyWork(40,41,88,89);
    public bool HasVisualFeatures(bool full) => FeatureCatalog.All.Any(f => f.Id is >=16 and <=75
        && f.Id is not (25 or 26 or 30 or 32 or 43 or 60) && !NotificationFeatures.Contains(f.Id)
        && (f.Id != 41 || full) && (f.Id is not (31 or 36) || KuzushiVisible(full)) && WorkEnabled(f.Id)) || WorkEnabled(83);
    public bool HasNotifications => NotificationFeatures.Any(WorkEnabled);
    public bool NeedsOverlay => HasVisualFeatures(true) || HasNotifications;
    public int SnapshotInterval(bool legacy,int legacyInterval) => legacy?Math.Min(UpdateMs,legacyInterval):UpdateMs;
    public bool On(int id, bool? large = null)
    {
        var set = id == 77 ? Features : ActiveFeatures(large);
        if (!set.Contains(id)) return false;
        if(id==32&&!ActiveFeatures(large).Contains(31))return false;
        if(id is 31 or 32 && (!KuzushiDisplay||!OwnKuzushiDisplay))return false;
        if(id==36&&!KuzushiDisplay)return false;
        if(id is 41 or 43 or 44 or 45 && !ZantetsukenSupport)return false;
        if(id is 33 or 35 or 40 && !SamuraiNotifications)return false;
        return FeatureCatalog.ById.TryGetValue(id, out var feature) && !DisabledGroups.Contains(feature.Group);
    }
    public bool NeedsMonitor => NeedsOverlay || AnyWork(60,87,88,89,92,93);
    public static float JobRange(uint job, float melee, float ranged)
        => job is 1 or 2 or 3 or 4 or 19 or 20 or 21 or 22 or 29 or 30 or 32 or 34 or 37 or 39 or 41 ? melee : ranged;
    public static float CommandRange(uint job,float requested,bool ally=false) => Math.Min(requested,ally?20:JobRange(job,3,20));
    public void Sanitize()
    {
        PurifyBeforeZantetsuken = false; // Retained only to clear legacy saved configuration.
        Features ??= []; DisabledGroups ??= [];
        foreach(var set in new[]{Features,SmallFeatures,LargeFeatures}.Where(s=>s!=null))
            if(set!.Remove(34))set.Add(33); // Merge duplicate acquisition alerts, including saved profiles.

        Features.RemoveWhere(id => !FeatureCatalog.All.Any(f=>f.Id==id)); DisabledGroups.RemoveWhere(g=>g<0||g>7);
        float F(float v,float lo,float hi,float def) => float.IsFinite(v)?Math.Clamp(v,lo,hi):def;
        MeleeRange=F(MeleeRange,1,3,3); RangedRange=F(RangedRange,1,20,20); AllyRange=F(AllyRange,1,20,20);
        MuteSeconds=Math.Clamp(MuteSeconds,1,3600);
        AreaRadius=F(AreaRadius,1,30,5); NearbyRange=F(NearbyRange,3,100,20); Separation=F(Separation,3,100,20);
        Volume=F(Volume,0,1,.25f); LowHpPercent=F(LowHpPercent,1,99,30); LowMp=F(LowMp,0,10000,2000);
        RapidLossPercent=F(RapidLossPercent,1,100,25); ExpiringSeconds=F(ExpiringSeconds,.1f,5,1);
        StableSeconds=F(StableSeconds,0,5,.5f); BudgetMs=F(BudgetMs,.25f,10,2); StaleSeconds=F(StaleSeconds,.1f,2,.8f); TextSize=F(TextSize,12,40,18);
        UpdateMs=Math.Clamp(UpdateMs,50,1000); MaxActors=Math.Clamp(MaxActors,10,200); MaxDraw=Math.Clamp(MaxDraw,1,100);
        MinimumZantetsuken=Math.Clamp(MinimumZantetsuken,1,200);AlertCount=Math.Clamp(AlertCount,1,200);
        FocusCount=Math.Clamp(FocusCount,1,50);NearbyIncrease=Math.Clamp(NearbyIncrease,1,50);Disadvantage=Math.Clamp(Disadvantage,1,50);
        KuzushiTone=Math.Clamp(KuzushiTone,0,2);LbTone=Math.Clamp(LbTone,0,2);DangerTone=Math.Clamp(DangerTone,0,2);
        Vector4 Color(Vector4 c)=>new(F(c.X,0,1,1),F(c.Y,0,1,1),F(c.Z,0,1,1),F(c.W,0,1,1));
        CommandMarkerSize=F(CommandMarkerSize,5,40,18);CommandMarkerHeight=F(CommandMarkerHeight,0,6,4.5f);
        ZantetsukenRangeColor = Color(ZantetsukenRangeColor);
        ZantetsukenRangeWidth = F(ZantetsukenRangeWidth,.5f,8,2);
        ZantetsukenRangeHeight = F(ZantetsukenRangeHeight,0,3,.5f);
        CommandMarkerSeconds=F(CommandMarkerSeconds,.25f,10,3);CommandMarkerColor=Color(CommandMarkerColor);
        ConfirmedRingWidth=F(ConfirmedRingWidth,.5f,8,2);ConfirmedRingHeight=F(ConfirmedRingHeight,0,3,0);
        ConfirmedRingSeconds=F(ConfirmedRingSeconds,.25f,10,2);ConfirmedRingColor=Color(ConfirmedRingColor);
        FocusSize=F(FocusSize,12,96,24);FocusHeight=F(FocusHeight,0,6,3.5f);FocusColor=Color(FocusColor);
        TimerSize=F(TimerSize,12,96,18);TimerHeight=F(TimerHeight,0,6,3);
        BestMarkerSize=F(BestMarkerSize,5,30,14);BestMarkerHeight=F(BestMarkerHeight,0,6,4);
        BestLineWidth=F(BestLineWidth,.5f,5,1.5f);BestLineHeight=F(BestLineHeight,0,6,.8f);
        TimerColor=Color(TimerColor);ExpiringColor=Color(ExpiringColor);BestMarkerColor=Color(BestMarkerColor);BestLineColor=Color(BestLineColor);
        GoodColor=Color(GoodColor);BadColor=Color(BadColor);OtherColor=Color(OtherColor);
        MatchNote=(MatchNote??"")[..Math.Min(MatchNote?.Length??0,200)];
    }
}
