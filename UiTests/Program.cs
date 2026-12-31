using System.Reflection;
using System.Runtime.InteropServices;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.ManagedFontAtlas;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using KuzushiBeacon;

internal static unsafe class Program
{
 static T Stub<T>() where T:class=>DispatchProxy.Create<T,UiStub>();
 static void Main(string[] args)
 {
  var output=Path.GetFullPath(args[0]);Directory.CreateDirectory(output);UiStub.Directory=Path.Combine(output,"config");
  ImGui.CreateContext();var io=ImGui.GetIO();io.DisplaySize=new(1440,900);io.DeltaTime=1f/60;io.ConfigInputTrickleEventQueue=false;
  using(var plugin=new Plugin(Stub<IDalamudPluginInterface>(),Stub<IClientState>(),Stub<IObjectTable>(),Stub<IFramework>(),Stub<IGameGui>(),Stub<ICommandManager>(),Stub<IPluginLog>(),Stub<ITargetManager>(),Stub<IChatGui>(),Stub<IPlayerState>(),Stub<IDutyState>(),Stub<IDataManager>(),Stub<IGameInteropProvider>()))
  {
   var type=typeof(Plugin);
   object? Call(string name,params object[] values)=>type.GetMethod(name,BindingFlags.NonPublic|BindingFlags.Instance)!.Invoke(plugin,values);
   Call("Open");io.Fonts.Build();
   var glyphs=(string)type.Assembly.GetType("KuzushiBeacon.SupportGlyphs")!.GetField("Text")!.GetRawConstantValue()!;
   glyphs+=(string)type.Assembly.GetType("KuzushiBeacon.HistoryFilesView")!.GetProperty("FontText")!.GetValue(null)!;
   glyphs+=(string)type.Assembly.GetType("KuzushiBeacon.CommandFeedback")!.GetProperty("FontText")!.GetValue(null)!;
   var commands=type.GetField("commandsTab",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(plugin)!;
   foreach(var language in Loc.Languages)
    glyphs+=(string)commands.GetType().GetMethod("GetFontText")!.Invoke(commands,[language.Code])!;
   foreach(var language in Loc.Languages)
    foreach(var key in new[]{"CommandMarker","CommandMarkerHelp","ConfirmedRing","ConfirmedRingHelp","FeedbackColor","FeedbackSize","FeedbackHeight","FeedbackDuration","FeedbackWidth","CommandRingUnavailable"})glyphs+=Loc.Get(language.Code,key);
   foreach(var f in UiStub.Fonts)foreach(var ch in glyphs.Distinct())
    if(f.FindGlyphNoFallback(ch)==null)throw new Exception("Missing support glyph U+"+((int)ch).ToString("X4"));
   var textures=new Dictionary<ulong,(nint,int,int)>();
   for(int i=0;i<io.Fonts.Textures.Size;i++)
   {byte* pixels;int w=0,h=0,bpp=0;io.Fonts.GetTexDataAsRGBA32(i,&pixels,&w,&h,&bpp);io.Fonts.SetTexID(i,new ImTextureID((ulong)i+1));textures[(ulong)i+1]=((nint)pixels,w,h);}
   int frames=0;
   foreach(var language in new[]{"ja","en"})
   {
    UiStub.Config.Language=language;
    for(int g=0;g<8;g++)
    {
     for(int f=0;f<2;f++)
     {
      ImGui.NewFrame();ImGui.SetNextWindowPos(new(30,30));ImGui.SetNextWindowSize(new(1000,840));ImGui.Begin("PvP Supporter - "+FeatureCatalog.Group(g,language));
      ImGui.PushFont(UiStub.Fonts[0]);Call("DrawFeatureGroup",g);ImGui.PopFont();ImGui.End();ImGui.Render();frames++;
     }
     if(ImGui.GetDrawData().TotalVtxCount==0)throw new Exception("Empty category");
     Renderer.Render(ImGui.GetDrawData(),textures,Path.Combine(output,$"category-{g}-{language}.bmp"));
    }
   }
   foreach(var enabled in new[]{false,true})
   foreach(var language in new[]{"ja","en"})
   {
    UiStub.Config.Language=language;UiStub.Config.Support.SetAllFeatures(enabled);UiStub.Config.Support.Sound=enabled;
    UiStub.Config.ShowLine=UiStub.Config.ShowMarker=UiStub.Config.ShowMaxCount=enabled;
    for(int g=0;g<8;g++)
    {
     for(int f=0;f<2;f++)
     {
      ImGui.NewFrame();ImGui.SetNextWindowPos(new(30,30));ImGui.SetNextWindowSize(new(1100,840));ImGui.Begin("Audit category");
      ImGui.PushFont(UiStub.Fonts[0]);Call("DrawFeatureGroup",g);ImGui.PopFont();ImGui.End();ImGui.Render();frames++;
     }
     Renderer.Render(ImGui.GetDrawData(),textures,Path.Combine(output,$"audit-{g}-{enabled}-{language}.bmp"));
    }
   }
   foreach(var language in new[]{"ja","en"})
   foreach(var feature in FeatureCatalog.All)
   {
    for(int f=0;f<2;f++)
    {
     io.AddMousePosEvent(400,200);ImGui.NewFrame();ImGui.PushFont(UiStub.Fonts[0]);
     type.GetMethod("DrawHelpTooltip",BindingFlags.NonPublic|BindingFlags.Static)!.Invoke(null,new object[]{FeatureHelp.Get(feature.Id,language)});
     ImGui.PopFont();ImGui.Render();frames++;
    }
    if(ImGui.GetDrawData().TotalVtxCount==0)throw new Exception("Empty tooltip: "+feature.Id);
   }
   // Exercise real ImGui checkbox input, not only configuration setters.
   UiStub.Config.Support.Features=[77];UiStub.Config.Support.SmallFeatures=[];UiStub.Config.Support.CurrentLarge=false;
   UiStub.Config.ShowLine=UiStub.Config.ShowMarker=UiStub.Config.ShowMaxCount=true;
   System.Numerics.Vector2 toggle=default;float offHeight=0,onHeight=0;
   for(int step=0;step<5;step++)
   {
    if(step>=2)io.AddMousePosEvent(toggle.X+5,toggle.Y+5);
    if(step==2)io.AddMouseButtonEvent(0,true);
    if(step==3)io.AddMouseButtonEvent(0,false);
    ImGui.NewFrame();ImGui.SetNextWindowPos(new(40,40));ImGui.SetNextWindowSize(new(850,250));ImGui.Begin("Toggle audit");
    toggle=ImGui.GetCursorScreenPos();var before=ImGui.GetCursorPosY();
    Call("DrawFeatureToggle",FeatureCatalog.ById[43]);var height=ImGui.GetCursorPosY()-before;
    if(step==1)offHeight=height;if(step==4)onHeight=height;
    ImGui.End();ImGui.Render();frames++;
   }
   if(!UiStub.Config.Support.On(43)||UiStub.Config.Support.Features.Contains(43))throw new Exception("UI checkbox did not update active profile");
   if(onHeight<=offHeight)throw new Exception("Enabled feature details did not become visible");
   if(!UiStub.Config.ShowLine||!UiStub.Config.ShowMarker||!UiStub.Config.ShowMaxCount)throw new Exception("Unrelated legacy features changed");
   UiStub.Config.Support.SmallFeatures=null;UiStub.Config.Support.Features=[];io.AddMousePosEvent(-100,-100);
   for(int i=0;i<10;i++){ImGui.NewFrame();Call("DrawSettingsWindow");ImGui.Render();}
   Renderer.Render(ImGui.GetDrawData(),textures,Path.Combine(output,"settings-en.bmp"));
   foreach(var language in new[]{"ja","en"})
   {
    UiStub.Config.Language=language;
    for(int page=0;page<9;page++)
    {
     type.GetField("selectedSettingsPage",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(plugin,page);
     for(int f=0;f<2;f++){ImGui.NewFrame();Call("DrawSettingsWindow");ImGui.Render();frames++;}
     if(ImGui.GetDrawData().TotalVtxCount==0)throw new Exception("Empty navigation page");
     if(page==2)Renderer.Render(ImGui.GetDrawData(),textures,Path.Combine(output,"page-"+page+"-"+language+".bmp"));
    }
   }
   CommandTabTests.Run(() => Call("DrawSettingsWindow"), code =>
       Renderer.Render(ImGui.GetDrawData(), textures, Path.Combine(output, $"commands-{code}.bmp")));
   var historyView=type.GetField("historyFiles",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(plugin)!;
   foreach(var language in new[]{"ja","en","de","fr","ko","zh-Hans","zh-Hant"})
   {
    for(int frame=0;frame<2;frame++)
    {
     ImGui.NewFrame();ImGui.SetNextWindowPos(new(30,30));ImGui.SetNextWindowSize(new(1200,700));ImGui.Begin("Storage audit");
     ImGui.PushFont(UiStub.Fonts[0]);ImGui.BeginTabBar("Storage");historyView.GetType().GetMethod("Draw")!.Invoke(historyView,new object[]{language,0});ImGui.EndTabBar();ImGui.PopFont();ImGui.End();ImGui.Render();frames++;
    }
    if(ImGui.GetDrawData().TotalVtxCount==0)throw new Exception("Empty history tab "+language);
    Renderer.Render(ImGui.GetDrawData(),textures,Path.Combine(output,"history-"+language+".bmp"));
   }
   UiStub.Pvp=true;UiStub.Config.Language="ja";
   UiStub.Config.Support.Features=FeatureCatalog.All.Where(f=>f.Id!=78&&f.Id!=99).Select(f=>f.Id).ToHashSet();
   void Set(string field,object value)=>type.GetField(field,BindingFlags.NonPublic|BindingFlags.Instance)!.SetValue(plugin,value);
   var actors=(List<Observation>)type.GetField("observations",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(plugin)!;
   actors.Add(new(new(2,2,2,new(5,0,0),true,true),5000,50000,.5f,true,false,1,4,0,false,false,-1000,false));
   actors.Add(new(new(3,3,3,new(9,0,0),true,true),10000,50000,.5f,true,false,1,1,0,false,false,2000,true));
   actors.Add(new(new(4,4,4,new(-4,0,0),true,true),15000,50000,.5f,false,true,2,0,0,false,false,0,false));
   UiStub.Config.Support.BestLine=true;
   // The UI host skips framework dispatch. Enable the same gates as a live PvP snapshot.
   Set("monitorRequested",true);
   Set("supportOverlayRequested",true);
   Set("visualWithLb",true);
   Set("fullLb",true);
   Set("currentObservation",actors[0]);Set("recommended",actors[0].Actor);Set("trackedAlly",4UL);Set("nearbyEnemies",2);Set("nearbyAllies",1);Set("guardReady",true);Set("chiten",3f);
   Set("supportAt",System.Diagnostics.Stopwatch.GetTimestamp()/(double)System.Diagnostics.Stopwatch.Frequency);
   for(int i=0;i<2;i++){ImGui.NewFrame();Call("DrawSupportOverlay");ImGui.Render();}
   if(ImGui.GetDrawData().TotalVtxCount==0)throw new Exception("Empty support overlay");
   Renderer.Render(ImGui.GetDrawData(),textures,Path.Combine(output,"support-hud-ja.bmp"));
   if(args.Contains("--measure-hud"))
   {
    var drawHud=type.GetMethod("DrawSupportOverlay",BindingFlags.NonPublic|BindingFlags.Instance)!.CreateDelegate<Action>(plugin);
    var options=UiStub.Config.Support;
    options.Features=[31,41,56,61,62,67,69,74,84,85,96,97];
    options.Sound=false;
    actors.Clear();
    for(int i=0;i<72;i++)
    {
     var enemy=i<48;
     var id=(uint)(i+2);
     actors.Add(new(new(i+2,id,id,new(i%12-6,0,i/12-3),true,true),i>=68?5000u:50000u,50000,.5f,
         enemy,!enemy,1,i<6?8:0,0,false,false,0,false));
    }
    Set("trackedAlly",actors[50].Actor.ObjectId);
    Set("recommended",actors[0].Actor);
    Set("focusedEnemy",actors[15]);
    Set("currentObservation",actors[0]);
    const int samples=1200;
    long bytes=0,ticks=0;
    UiStub.ProjectedRange=[];
    for(int frame=-240;frame<samples;frame++)
    {
     if(frame%12==0)Set("supportAt",System.Diagnostics.Stopwatch.GetTimestamp()/(double)System.Diagnostics.Stopwatch.Frequency);
     if(frame==0)UiStub.PositionReads=UiStub.RadiusReads=0;
     UiStub.ProjectedRange.Clear();
     ImGui.NewFrame();
     var start=System.Diagnostics.Stopwatch.GetTimestamp();
     var allocated=GC.GetAllocatedBytesForCurrentThread();
     drawHud();
     if(frame>=0)
     {
      bytes+=GC.GetAllocatedBytesForCurrentThread()-allocated;
      ticks+=System.Diagnostics.Stopwatch.GetTimestamp()-start;
     }
     ImGui.Render();
     if(UiStub.ProjectedRange.Count!=16)throw new Exception($"HUD projections: {UiStub.ProjectedRange.Count}");
    }
    Console.WriteLine($"HUD {samples} frames: {bytes/samples} B/frame, {ticks*1e6/System.Diagnostics.Stopwatch.Frequency/samples:F2} us/frame, position/radius reads {UiStub.PositionReads}/{UiStub.RadiusReads}");
    if(UiStub.PositionReads!=samples || UiStub.RadiusReads!=samples)
        throw new Exception("Crowded HUD should read only one origin and hitbox per frame");
    Renderer.Render(ImGui.GetDrawData(),textures,Path.Combine(output,"crowd-hud.bmp"));
    void CheckDraw(int expected)
    {
     UiStub.ProjectedRange!.Clear();
     ImGui.NewFrame();
     drawHud();
     ImGui.Render();
     if(UiStub.ProjectedRange.Count!=expected)throw new Exception($"Expected {expected} projections, got {UiStub.ProjectedRange.Count}");
    }
    Set("trackedAlly",0UL);
    CheckDraw(15);
    Set("trackedAlly",actors[51].Actor.ObjectId);
    CheckDraw(16);
    if(!UiStub.ProjectedRange.Contains(actors[51].Actor.Position+System.Numerics.Vector3.UnitY*3))
        throw new Exception("Tracking changed between samples but label did not move");
    actors[0]=actors[0] with {OwnKuzushi=.1f};
    Set("supportAt",System.Diagnostics.Stopwatch.GetTimestamp()/(double)System.Diagnostics.Stopwatch.Frequency-.2);
    CheckDraw(12);
    options.Features=[33,39,46,48,79];
    var time=System.Diagnostics.Stopwatch.GetTimestamp()/(double)System.Diagnostics.Stopwatch.Frequency;
    Set("supportAt",time);
    Set("visualWithLb",false);
    foreach(var (id,priority) in new[]{(39,2),(33,2),(46,10),(48,5)})Call("Alert",id,true,time,priority,true);
    CheckDraw(0);
    var rows=(List<string>)type.GetField("hudRows",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(plugin)!;
    void CheckRows(params int[] ids)
    {
     if(!rows.SequenceEqual(ids.Select(id=>"! "+FeatureCatalog.Name(id,"ja"))))
        throw new Exception("HUD alert priority, stable ties or row limit changed");
    }
    CheckRows(46,48,39);
    options.Features.Remove(79);
    CheckDraw(0);
    CheckRows(33,39,46);
    UiStub.ProjectedRange=null;
   }
   var visual=(ZantetsukenVisualState)type.GetField("commandVisuals",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(plugin)!;
   var now=System.Diagnostics.Stopwatch.GetTimestamp()/(double)System.Diagnostics.Stopwatch.Frequency;
   UiStub.Config.Support.CommandMarker=UiStub.Config.Support.ConfirmedRing=true;
   visual.Select(new(1,1,1,System.Numerics.Vector3.Zero,true,true),now,10);visual.ShowRing(System.Numerics.Vector3.Zero,now,10);
   ImGui.NewFrame();Call("DrawCommandVisuals");ImGui.Render();frames++;
   if(ImGui.GetDrawData().TotalVtxCount==0)throw new Exception("Command marker/ring drawing is empty");
   Renderer.Render(ImGui.GetDrawData(),textures,Path.Combine(output,"command-feedback.bmp"));
   UiStub.NearTopEdge=true;
   visual.HideRing();
   void CheckCommandGeometry(string failure)
   {
       ImGui.NewFrame();
       var draw = ImGui.GetForegroundDrawList(ImGui.GetMainViewport());
       var before = draw.VtxBuffer.Size;
       Call("DrawCommandVisuals");
       if (draw.VtxBuffer.Size <= before) throw new Exception(failure);
       ImGui.Render();frames++;
   }
   CheckCommandGeometry("Visible enemy lost its marker at the top edge");
   var clip=type.GetMethod("ClipRingSegment",BindingFlags.Static|BindingFlags.NonPublic)!;
   object[] line={new System.Numerics.Vector2(-40,10),new System.Numerics.Vector2(160,50),System.Numerics.Vector2.Zero,new System.Numerics.Vector2(100,100),default(System.Numerics.Vector2),default(System.Numerics.Vector2)};
   if(!(bool)clip.Invoke(null,line)! || (System.Numerics.Vector2)line[4]!=new System.Numerics.Vector2(0,18) || (System.Numerics.Vector2)line[5]!=new System.Numerics.Vector2(100,38))
       throw new Exception("Ring crossing viewport with both endpoints outside must remain visible");
   UiStub.NearTopEdge=false;
   visual.HideMarker();
   visual.ShowRing(System.Numerics.Vector3.Zero,now,10);
   UiStub.RingAcrossViewport=true;
   CheckCommandGeometry("Visible ring arcs were discarded when no sampled endpoint was inside the viewport");
   UiStub.RingAcrossViewport=false;
   visual.Clear();
   UiStub.ProjectedRange=[];
   var gauge=true;
   Set("readFullLb",(Func<bool>)(()=>gauge));
   Call("SetRangeDraw",true);
   var expectedHeight=.5f;
   foreach(var center in new[]{System.Numerics.Vector3.Zero,new System.Numerics.Vector3(3,2,4)})
   {
       UiStub.PlayerPosition=center;
       UiStub.ProjectedRange.Clear();
       ImGui.NewFrame();
       var draw=ImGui.GetForegroundDrawList(ImGui.GetMainViewport());
       var before=draw.VtxBuffer.Size;
       Call("DrawZantetsukenRange");
       if(draw.VtxBuffer.Size<=before || UiStub.ProjectedRange.Count==0 || UiStub.ProjectedRange.Any(p=>
           Math.Abs(new System.Numerics.Vector2(p.X-center.X,p.Z-center.Z).Length()-20)>.001f || Math.Abs(p.Y-center.Y-expectedHeight)>.001f))
           throw new Exception("Range ring must follow the Samurai at the configured height and a horizontal radius of 20m");
       ImGui.Render();frames++;
       expectedHeight=1.25f;
       UiStub.Config.Support.ZantetsukenRangeHeight=expectedHeight;
   }
   gauge=false;UiStub.ProjectedRange.Clear();
   ImGui.NewFrame();Call("DrawZantetsukenRange");ImGui.Render();frames++;
   if(UiStub.ProjectedRange.Count!=0)throw new Exception("Spent LB must stop ring projection immediately");
   Call("SetRangeDraw",false);UiStub.ProjectedRange=null;UiStub.PlayerPosition=default;
   foreach(var language in Loc.Languages)
   {
    UiStub.Config.Language=language.Code;float hiddenHeight=0;
    foreach(var enabled in new[]{false,true})
    {
     UiStub.Config.Support.CommandMarker=UiStub.Config.Support.ConfirmedRing=enabled;
     ImGui.NewFrame();ImGui.SetNextWindowPos(new(30,30));ImGui.SetNextWindowSize(new(1100,700));ImGui.Begin("Command feedback settings");
     ImGui.PushFont(UiStub.Fonts[0]);var before=ImGui.GetCursorPosY();Call("DrawCommandVisualSettings");var height=ImGui.GetCursorPosY()-before;
     if(!enabled)hiddenHeight=height;else if(height<=hiddenHeight)throw new Exception("Command visual styles not conditional");
     ImGui.PopFont();ImGui.End();ImGui.Render();frames++;
     Renderer.Render(ImGui.GetDrawData(),textures,Path.Combine(output,$"command-settings-{language.Code}-{enabled}.bmp"));
    }
   }
   UiStub.Pvp=false;
   if(UiStub.Saves!=0)throw new Exception("Unchanged UI must not save");
   Console.WriteLine($"PASS {frames+12} headless production UI frames; 8 categories on/off, all feature tooltips and 9 sidebar pages in Japanese and English; zero unchanged config writes.");
  }
  ImGui.DestroyContext();foreach(var pin in UiStub.Pins)pin.Free();
 }
}
