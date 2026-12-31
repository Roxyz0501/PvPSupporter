using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Dalamud.Bindings.ImGui;
using KuzushiBeacon;

internal static unsafe class CommandTabTests
{
    private static readonly string[] Inputs =
    [
        "/pvpsupporter", "/kuzushibeacon",
        "/pvplowhp", "/pvplowhp auto", "/pvplowhp 5", "/pvplowhp3", "/pvplowhp5", "/pvplowhp20",
        "/pvpnearest", "/pvpnearest auto", "/pvpnearest 20", "/pvpally", "/pvpally auto", "/pvpally 20",
        "/pvptrack", "/pvptrack clear", "/pvpassist", "/pvpztarget", "/kuzushizantetsuken",
        "/pvpmute", "/pvpmute 60", "/pvpmute 0"
    ];

    // Capture the native ImGui clipboard callback in memory. Never read or replace the OS clipboard.
    private static readonly List<string> Copies = [];

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void Capture(void* user, byte* value) => Copies.Add(Marshal.PtrToStringUTF8((nint)value)!);

    public static void Run(Action draw, Action<string> save)
    {
        if (!UiStub.Commands.SetEquals(Inputs.Select(s => s.Split(' ')[0])))
            throw new Exception("Command rows do not match registered handlers");
        var io = ImGui.GetIO();
        ImGuiIO* raw = io;
        var clipboard = raw->SetClipboardTextFn;
        var oldSize = io.DisplaySize;
        var calls = UiStub.FrameworkCalls;
        const uint buttonColor = 0xFF0351A9;
        void Frame(bool log = false, bool markButtons = false)
        {
            ImGui.NewFrame();
            ImGui.SetNextWindowPos(new(20, 20));
            ImGui.SetWindowSize("PvP Supporter###KuzushiBeacon", io.DisplaySize - new Vector2(60, 60), ImGuiCond.Always);
            if (markButtons) ImGui.PushStyleColor(ImGuiCol.Button, buttonColor);
            if (log) ImGui.LogToClipboard();
            draw();
            if (log) ImGui.LogFinish();
            if (markButtons) ImGui.PopStyleColor();
            ImGui.Render();
        }
        void Click(Vector2 point)
        {
            io.AddMousePosEvent(point.X, point.Y);
            Frame();
            io.AddMouseButtonEvent(0, true);
            Frame();
            io.AddMouseButtonEvent(0, false);
            Frame();
        }
        try
        {
            raw->SetClipboardTextFn = (delegate* unmanaged[Cdecl]<void*, byte*, void>)&Capture;
            foreach (var (code, title, sub, phrase) in new[]
            {
                ("ja","コマンド","サブコマンド","味方の追跡を解除します。"),
                ("en","Commands","Subcommand","Stop tracking your ally."),
                ("de","Befehle","Unterbefehl","Beendet die Verfolgung des Verbündeten."),
                ("fr","Commandes","Sous-commande","Arrête de suivre l’allié."),
                ("ko","명령어","하위 명령어","아군 추적을 해제합니다."),
                ("zh-Hans","命令","子命令","停止追踪友方成员。"),
                ("zh-Hant","指令","子指令","停止追蹤友方成員。")
            })
            {
                UiStub.Config.Language = code;
                io.AddMousePosEvent(-100, -100);
                io.DisplaySize = oldSize;
                Frame();
                Frame();
                var bar = MainTabs();
                var names = new List<string>();
                for (var i = 0; i < bar.Tabs.Size; i++)
                    names.Add(Marshal.PtrToStringUTF8((nint)(bar.TabsNames.Buf.Data + bar.Tabs[i].NameOffset))!);
                if (names.Count != 6 || names[0] != "PvP Supporter###Supporter" || !names[1].EndsWith("###HistoryFiles")
                    || names[2] != Loc.Get(code, "Settings") + "###Settings" || names[3] != title + "###PluginCommandReference"
                    || names[4] != Loc.Get(code, "LanguageSettings") + "###LanguageSettings" || names[5] != Loc.Get(code, "Support") + "###Support")
                    throw new Exception($"Unexpected tab order {code}: {string.Join(", ", names)}");
                if (bar.SelectedTabId != bar.Tabs[3].ID)
                    Click(bar.BarRect.Min + new Vector2(bar.Tabs[3].Offset + bar.Tabs[3].Width / 2, 8));
                io.AddMousePosEvent(-100, -100);
                Frame();
                Frame();
                save(code);

                // A tall window keeps even the longest translated rows fully visible for input.
                io.DisplaySize = new(1600, 1500);
                Frame();
                Frame();
                Copies.Clear();
                Frame(true);
                var rendered = Copies.Single();
                if (!rendered.Contains(phrase) || !rendered.Contains(sub + " 1") || rendered.Contains(sub + " 2"))
                    throw new Exception($"Incorrect command table text {code}: {rendered}");
                Copies.Clear();
                Frame(markButtons: true);
                var buttons = ButtonCentres(buttonColor);
                if (buttons.Count != Inputs.Length) throw new Exception($"Found {buttons.Count} copy buttons for {code}");
                foreach (var point in buttons) Click(point);
                if (!Copies.SequenceEqual(Inputs) || calls != UiStub.FrameworkCalls)
                    throw new Exception($"Command copy mismatch or command dispatch {code}: {string.Join(", ", Copies)}");
            }
            Console.WriteLine($"PASS {UiStub.Commands.Count} registered roots, 7 translated command tabs, one subcommand column, {7*Inputs.Length} clipboard clicks.");
        }
        finally
        {
            raw->SetClipboardTextFn = clipboard;
            io.DisplaySize = oldSize;
            io.AddMousePosEvent(-100, -100);
        }
    }

    private static ImGuiTabBar MainTabs()
    {
        var bars = ImGui.GetCurrentContext().TabBars.Buf;
        for (int i = 0; i < bars.Size; i++)
            if (bars[i].Tabs.Size >= 5) return bars[i];
        throw new Exception("Main tab bar missing");
    }

    private static List<Vector2> ButtonCentres(uint color)
    {
        var points = new List<Vector2>();
        var data = ImGui.GetDrawData();
        for (int i = 0; i < data.CmdListsCount; i++)
        {
            var vertices = new ImDrawListPtr(data.CmdLists[i]).VtxBuffer;
            for (int j = 0; j + 3 < vertices.Size; j++)
            {
                if (vertices[j].Col != color) continue;
                points.Add((vertices[j].Pos + vertices[j + 2].Pos) * .5f);
                j += 3;
            }
        }
        return points.OrderBy(p => p.Y).ToList();
    }
}
