using System.Reflection;
using System.Runtime.InteropServices;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.ManagedFontAtlas;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using KuzushiBeacon;

public unsafe class UiStub : DispatchProxy
{
    public static Configuration Config = new() { Language = "ja" };
    public static string Directory = "";
    public static int Saves, Removes;
    public static readonly HashSet<string> Commands = [];
    public static int FrameworkCalls;
    public static bool Pvp;
    public static bool NearTopEdge;
    public static bool RingAcrossViewport;
    public static System.Numerics.Vector3 PlayerPosition;
    public static int PositionReads, RadiusReads;
    public static List<System.Numerics.Vector3>? ProjectedRange;
    public static List<ImFontPtr> Fonts = [];
    public static List<GCHandle> Pins = [];
    public ImFontPtr Font;
    protected override object? Invoke(MethodInfo? method, object?[]? args)
    {
        switch (method!.Name)
        {
            case "RunOnFrameworkThread": FrameworkCalls++; return Task.CompletedTask;
            case "get_IsLoggedIn": case "get_IsPvPExcludingDen": return Pvp;
            case "get_Item": return Pvp?Create<Dalamud.Game.ClientState.Objects.Types.IGameObject,UiStub>():null;
            case "get_LocalPlayer": return Pvp?Create<Dalamud.Game.ClientState.Objects.SubKinds.IPlayerCharacter,UiStub>():null;
            case "IsValid": return true;
            case "get_Position": PositionReads++; return PlayerPosition;
            case "get_ClassJob": return new Lumina.Excel.RowRef<Lumina.Excel.Sheets.ClassJob>(null!,Rules.SamuraiJob,null);
            case "get_GameObjectId": return 1UL;
            case "get_EntityId": return 1U;
            case "get_CurrentHp": return 10000U;
            case "get_MaxHp": return 50000U;
            case "get_CurrentMp": return 4000U;
            case "get_HitboxRadius": RadiusReads++; return .5f;
            case "WorldToScreen":
                var pos=(System.Numerics.Vector3)args![0]!;
                ProjectedRange?.Add(pos);
                var projected=new System.Numerics.Vector2(750+pos.X*20,(NearTopEdge?10:500)-pos.Y*20+pos.Z*10);
                if (RingAcrossViewport) projected.X = 750 + (pos.X - .32f) * 6000;
                args[1]=projected;
                var inside=projected.X>0 && projected.X<1440 && projected.Y>0 && projected.Y<900;
                if(args.Length==2)return inside;
                args[2]=inside;
                return true;
            case "GetPluginConfig": return Config;
            case "GetPluginConfigDirectory": return Directory;
            case "SavePluginConfig": Saves++; return null;
            case "AddHandler": return Commands.Add((string)args![0]!);
            case "RemoveHandler": Removes++; return true;
            case "get_UiBuilder": case "get_FontAtlas": return Create(method.ReturnType, typeof(UiStub));
            case "get_BuildStep": return FontAtlasBuildStep.PreBuild;
            case "NewDelegateFontHandle":
                var tk = Create<IFontAtlasBuildToolkitPreBuild, UiStub>(); ((FontAtlasBuildStepDelegate)args![0]!)(tk);
                var handle = Create<IFontHandle, UiStub>(); ((UiStub)(object)handle).Font = Fonts.Last(); return handle;
            case "AddDalamudAssetFont":
                var safe = (SafeFontConfig)args![1]!;
                var pin = GCHandle.Alloc(safe.GlyphRanges, GCHandleType.Pinned); Pins.Add(pin);
                var native = ImGui.ImFontConfig(); native.FontDataOwnedByAtlas = true; native.OversampleH = 2; native.OversampleV = 1;
                native.RasterizerMultiply = 1; native.GlyphMaxAdvanceX = float.MaxValue; native.FontNo = safe.FontNo;
                var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "XIVLauncher/dalamudAssets/dev/UIRes/NotoSansCJK-Regular.ttc");
                var font = ImGui.GetIO().Fonts.AddFontFromFileTTF(path, safe.SizePx, native, (ushort*)pin.AddrOfPinnedObject()); native.Destroy(); Fonts.Add(font); return font;
            case "Push": ImGui.PushFont(Font); return new Pop();
        }
        return method.ReturnType == typeof(void) ? null : method.ReturnType.IsValueType ? Activator.CreateInstance(method.ReturnType) : null;
    }
    private sealed class Pop : IDisposable { public void Dispose() => ImGui.PopFont(); }
}
