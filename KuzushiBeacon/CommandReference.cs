using Roxyz0501.Dalamud.CommonUi;

namespace KuzushiBeacon;

public sealed partial class Plugin
{
    private static StandardPluginCommands CreateCommandsTab()
    {
        // The explicit auto forms run the same branch as their argument-free parents.
        var lowest = new InfoText(
            "Target the enemy with the lowest current HP in your job’s configured range.",
            "ジョブ別の設定射程内で、現在HPが最も少ない敵を選びます。",
            "Wählt den Gegner mit den wenigsten aktuellen LP in der eingestellten Job-Reichweite.",
            "Cible l’ennemi qui a le moins de PV dans la portée définie pour votre job.",
            "직업별로 설정한 범위 안에서 현재 HP가 가장 낮은 적을 대상으로 지정합니다.",
            "在当前职业的设定范围内，选中当前体力最低的敌人。",
            "在目前職業的設定範圍內，選取目前體力最低的敵人。");
        var nearest = new InfoText(
            "Target the nearest enemy in your job’s configured range.",
            "ジョブ別の設定射程内で、最も近い敵を選びます。",
            "Wählt den nächsten Gegner in der eingestellten Job-Reichweite.",
            "Cible l’ennemi le plus proche dans la portée définie pour votre job.",
            "직업별로 설정한 범위 안에서 가장 가까운 적을 대상으로 지정합니다.",
            "在当前职业的设定范围内，选中最近的敌人。",
            "在目前職業的設定範圍內，選取最近的敵人。");
        var ally = new InfoText(
            "Target the party or alliance member with the lowest current HP in your ally range.",
            "味方用の設定射程内で、現在HPが最も少ないパーティ・アライアンスメンバーを選びます。",
            "Wählt das Gruppen- oder Allianzmitglied mit den wenigsten LP in der eingestellten Reichweite für Verbündete.",
            "Cible le membre du groupe ou de l’alliance qui a le moins de PV dans la portée définie pour les alliés.",
            "아군 선택 범위 안에서 현재 HP가 가장 낮은 파티원 또는 연합 파티원을 대상으로 지정합니다.",
            "在设定的友方范围内，选中当前体力最低的小队或团队成员。",
            "在設定的友方範圍內，選取目前體力最低的小隊或團隊成員。");
        return new(
            new(SettingsAlias, new InfoText(
                "Open PvP Supporter settings.", "PvP Supporter の設定を開きます。",
                "Öffnet die Einstellungen von PvP Supporter.", "Ouvre les paramètres de PvP Supporter.",
                "PvP Supporter 설정을 엽니다.", "打开 PvP Supporter 设置。", "開啟 PvP Supporter 設定。")),
            new(Command, new InfoText(
                "Open settings with the original Kuzushi Beacon command.", "旧 Kuzushi Beacon のコマンドで設定を開きます。",
                "Öffnet die Einstellungen mit dem alten Befehl von Kuzushi Beacon.",
                "Ouvre les paramètres avec l’ancienne commande de Kuzushi Beacon.",
                "기존 Kuzushi Beacon 명령어로 설정을 엽니다.",
                "用原 Kuzushi Beacon 命令打开设置。", "使用原本的 Kuzushi Beacon 指令開啟設定。")),
            new(LowHpCommand, lowest),
            new(LowHpCommand, lowest, [AutoRange]),
            new(LowHpCommand, new InfoText(
                "Target the lowest-HP enemy within 5 m. Enter 1–20 m. Melee and tanks are capped at 3 m.",
                "5m以内で現在HPが最も少ない敵を選びます。1～20mを指定でき、近接・タンクは最大3mです。",
                "Wählt den Gegner mit den wenigsten LP im Umkreis von 5 m. Eingabe 1–20 m, für Nahkämpfer und Tanks maximal 3 m.",
                "Cible l’ennemi ayant le moins de PV à 5 m ou moins. Saisissez de 1 à 20 m, avec une limite de 3 m pour les DPS de mêlée et les tanks.",
                "5m 이내에서 현재 HP가 가장 낮은 적을 선택합니다. 1~20m로 지정하며 근접 직업과 방어 역할은 최대 3m입니다.",
                "选中5米内当前体力最低的敌人。可指定1至20米，近战和防护职业最多3米。",
                "選取5公尺內目前體力最低的敵人。可指定1至20公尺，近戰和防護職業最多3公尺。"), arguments: "5"),
            new(LowHp3Command, new InfoText(
                "Target the lowest-HP enemy within 3 m.", "3m以内で現在HPが最も少ない敵を選びます。",
                "Wählt den Gegner mit den wenigsten LP im Umkreis von 3 m.",
                "Cible l’ennemi ayant le moins de PV à 3 m ou moins.",
                "3m 이내에서 현재 HP가 가장 낮은 적을 선택합니다.",
                "选中3米内当前体力最低的敌人。", "選取3公尺內目前體力最低的敵人。")),
            new(LowHp5Command, FixedEnemyRange(5)),
            new(LowHp20Command, FixedEnemyRange(20)),
            new(NearestCommand, nearest),
            new(NearestCommand, nearest, [AutoRange]),
            new(NearestCommand, new InfoText(
                "Target the nearest enemy within 20 m. Enter 1–20 m. Melee and tanks are capped at 3 m.",
                "20m以内で最も近い敵を選びます。1～20mを指定でき、近接・タンクは最大3mです。",
                "Wählt den nächsten Gegner im Umkreis von 20 m. Eingabe 1–20 m, für Nahkämpfer und Tanks maximal 3 m.",
                "Cible l’ennemi le plus proche à 20 m ou moins. Saisissez de 1 à 20 m, avec une limite de 3 m pour les DPS de mêlée et les tanks.",
                "20m 이내에서 가장 가까운 적을 선택합니다. 1~20m로 지정하며 근접 직업과 방어 역할은 최대 3m입니다.",
                "选中20米内最近的敌人。可指定1至20米，近战和防护职业最多3米。",
                "選取20公尺內最近的敵人。可指定1至20公尺，近戰和防護職業最多3公尺。"), arguments: "20"),
            new(AllyCommand, ally),
            new(AllyCommand, ally, [AutoRange]),
            new(AllyCommand, new InfoText(
                "Target the lowest-HP ally within 20 m. Enter a range from 1 to 20 m.",
                "20m以内で現在HPが最も少ない味方を選びます。1～20mを指定できます。",
                "Wählt den Verbündeten mit den wenigsten LP im Umkreis von 20 m. Eingabe von 1 bis 20 m.",
                "Cible l’allié ayant le moins de PV à 20 m ou moins. Saisissez une portée de 1 à 20 m.",
                "20m 이내에서 현재 HP가 가장 낮은 아군을 선택합니다. 1~20m로 지정할 수 있습니다.",
                "选中20米内当前体力最低的友方成员。可指定1至20米。",
                "選取20公尺內目前體力最低的友方成員。可指定1至20公尺。"), arguments: "20"),
            new(TrackCommand, new InfoText(
                "Track the currently targeted party or alliance member.", "選択中のパーティ・アライアンスメンバーを追跡します。",
                "Verfolgt das anvisierte Gruppen- oder Allianzmitglied.", "Suit le membre du groupe ou de l’alliance actuellement ciblé.",
                "현재 선택한 파티원 또는 연합 파티원을 추적합니다.",
                "追踪当前选中的小队或团队成员。", "追蹤目前選取的小隊或團隊成員。")),
            new(TrackCommand, new InfoText(
                "Stop tracking your ally.", "味方の追跡を解除します。",
                "Beendet die Verfolgung des Verbündeten.", "Arrête de suivre l’allié.",
                "아군 추적을 해제합니다.", "停止追踪友方成员。", "停止追蹤友方成員。"), [ClearTracking]),
            new(AssistCommand, new InfoText(
                "Target the tracked ally’s enemy if it is in range.", "追跡中の味方が狙う敵が射程内にいれば選びます。",
                "Wählt den Gegner des verfolgten Verbündeten, wenn er in Reichweite ist.",
                "Cible l’ennemi visé par l’allié suivi s’il est à portée.",
                "추적 중인 아군이 노리는 적이 사거리 안에 있으면 선택합니다.",
                "若追踪的友方成员瞄准的敌人在射程内，则选中该敌人。",
                "若追蹤的友方成員瞄準的敵人在射程內，則選取該敵人。")),
            new(ZTargetCommand, new InfoText(
                "With full LB, the Samurai selects the recommended target without using Zantetsuken.",
                "侍でLB満タン時に斬鉄剣の推奨対象を選びます。斬鉄剣は発動しません。",
                "Samurai mit vollem LB-Balken wählt das empfohlene Ziel, ohne Zantetsuken einzusetzen.",
                "Si la jauge de LB du samouraï est pleine, sélectionne la cible recommandée sans utiliser Zantetsuken.",
                "사무라이의 LB가 가득 차면 참철검 추천 대상만 선택하고 기술은 사용하지 않습니다.",
                "武士极限技就绪时，仅选中推荐目标，不发动斩铁剑。",
                "武士極限技就緒時，僅選取建議目標，不發動斬鐵劍。")),
            new(ExecuteCommand, new InfoText(
                "With full LB, the Samurai selects the recommended target and tries Zantetsuken once.",
                "侍でLB満タン時に推奨対象を選び、斬鉄剣の発動を1回試みます。",
                "Samurai mit vollem LB-Balken wählt das empfohlene Ziel und versucht einmal, Zantetsuken einzusetzen.",
                "Si la jauge de LB du samouraï est pleine, sélectionne la cible recommandée et tente une fois d’utiliser Zantetsuken.",
                "사무라이의 LB가 가득 차면 추천 대상을 선택하고 참철검 사용을 한 번 시도합니다.",
                "武士极限技就绪时，选中推荐目标并尝试发动一次斩铁剑。",
                "武士極限技就緒時，選取建議目標並嘗試發動一次斬鐵劍。")),
            new(MuteCommand, new InfoText(
                "Mute alert sounds for the configured duration.", "設定した時間だけ通知音を止めます。",
                "Schaltet Hinweistöne für die eingestellte Dauer stumm.", "Coupe les sons des alertes pour la durée définie.",
                "설정한 시간 동안 알림음을 끕니다.", "按设定的时长暂停提示音。", "依設定的時間暫停提示音。")),
            new(MuteCommand, new InfoText(
                "Mute alert sounds for 60 seconds. Specify up to 3,600 seconds.",
                "通知音を60秒間止めます。最大3600秒まで指定できます。",
                "Schaltet Hinweistöne für 60 Sekunden stumm. Bis zu 3600 Sekunden sind möglich.",
                "Coupe les sons des alertes pendant 60 secondes. Durée maximale de 3 600 secondes.",
                "알림음을 60초 동안 끕니다. 최대 3600초까지 지정할 수 있습니다.",
                "暂停提示音60秒。最多可指定3600秒。", "暫停提示音60秒。最多可指定3600秒。"), arguments: "60"),
            new(MuteCommand, new InfoText(
                "End the temporary mute.", "通知音の一時ミュートを解除します。",
                "Beendet die vorübergehende Stummschaltung.", "Met fin à la mise en sourdine temporaire.",
                "알림음 일시 음소거를 해제합니다.", "解除临时静音。", "解除暫時靜音。"), arguments: "0"));
    }

    private static InfoText FixedEnemyRange(int metres) => new(
        $"Target the lowest-HP enemy within {metres} m, or 3 m for melee and tanks.",
        $"{metres}m以内で現在HPが最も少ない敵を選びます。近接・タンクは3mです。",
        $"Wählt den Gegner mit den wenigsten LP im Umkreis von {metres} m, für Nahkämpfer und Tanks 3 m.",
        $"Cible l’ennemi ayant le moins de PV à {metres} m ou moins, ou à 3 m pour les DPS de mêlée et les tanks.",
        $"{metres}m 이내에서 현재 HP가 가장 낮은 적을 선택합니다. 근접 직업과 방어 역할은 3m입니다.",
        $"选中{metres}米内当前体力最低的敌人。近战和防护职业为3米。",
        $"選取{metres}公尺內目前體力最低的敵人。近戰和防護職業為3公尺。");
}
