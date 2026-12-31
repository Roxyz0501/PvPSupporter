# 1.1.0.20 - Command reference and installer text

- Verified all 13 registered command names against the command table. The 22 inputs include three explicit `auto` forms, `clear`, range examples and mute duration examples. No new command handler or change to the target and action logic.
- UiTests switched the production ImGui window across all seven languages with a Noto Sans CJK atlas. Checked glyphs, localized titles, tab order, a translated description and one subcommand column. No external dependencies are defined, so the Information tab was absent. The test clicked all 22 copy icons per language. All 154 captured inputs matched, including spaces, with no framework dispatch. The clipboard callback used test memory only.
- 1,204 managed checks, 162 host checks, 2,791 Ledger checks and 503 standard UI frames passed alongside the command tab tests. Release build with 0 warnings and 0 errors. The three common UI sources match the templates byte for byte. All eight ZIP entries checked. The packaged manifest matches the source for identity, version, API level, links, Punchline and Description.
- No live game installation, PvP actions or operating system clipboard access were part of this test.

# 1.1.0.19 - PvP observation and HUD cost (2026-12-12)

Compared 1.1.0.18 and 1.1.0.19 in Release with tiered compilation disabled. Measurements include the managed Dalamud service doubles, so byte counts include proxy calls. Elapsed times are sample runs on this host. Live game CPU, FPS and latency were not measured.

- UiTests with `--measure-hud` used a 1440 × 900 ImGui surface, 72 observed actors, 6 marks, 4 low-HP allies, a tracked ally, a focused enemy, a recommendation, and HUD counts. Snapshot time advanced every 12 frames. After 240 warm-up frames, the draw callback averaged 13,409 → 3,344 allocated bytes and 31.80 → 14.04 microseconds over 1,200 frames. Player position reads fell from 75 to 1 and hitbox reads from 73 to 1 per frame. Each frame retained 16 projections. All 77 images matched by SHA-256 using the same test path with fresh synthetic settings. The test explicitly enables the overlay gates skipped by the UI host's framework stub.
- HostTests with `--measure-support` called the production support sampler at 60 simulated ticks/s with a 200 ms interval, Samurai recommendation enabled and LB empty. After 12,000 warm-up ticks, 12,000 measured ticks allocated 3,056,000 → 184,000 bytes and took 7.55 → 3.94 ms. Both runs sampled the gauge 1,000 times and enumerated players zero times. Separate 600-tick PvP-exit and disabled tests recorded zero gameplay object reads. Target-only monitoring stopped with no selection, resumed at the next sample and retained HP history when enabled.
- 1,204 managed checks, 162 host checks, 2,791 Ledger checks and 507 standard UI frames passed. Additional UI checks cover tracking between samples, expiration, projection count, priority ties and alert limits. Selection comparisons include 0–200 actors. Unchanged/reverted settings writes were zero, with at most one writer. Reopening cached Ledger pages added zero reads, writes or bytes. The clean Release build had zero warnings and errors.
- The three shared C# files and their canonical templates matched the initial SHA-256 hashes. No shared tab, language, persistence or history implementation was modified.

# 1.1.0.16 - idle work audit (2026-11-18)

802 managed checks, 155 host lifecycle checks, 2791 Ledger checks and 507 headless UI frames passed. The host checks count object reads, actor enumerations and callback subscriptions. They cover PvP exit, disabled outputs, both settings of selective scanning, LB readiness transitions, tracking without an ally, and 600 updates between scheduled samples. Synthetic tests cover Elixir casting, Samurai vs shared gauge consumers and lookup of expiring marks in a shared snapshot. General AoE features still use their own enable conditions. No live client CPU, FPS or frame-time measurement was made.

# 1.1.0.15 plugin audit (2026-11-18)

Reviewed command dispatch and targeting, configuration gates, actor sampling, alerts, LB feedback, overlays, match recording, persistence and export paths. Fixed shared throttling of mute/tracking/target-only commands, stale recommendations after Kuzushi expiration, stale request state, disabled Samurai category handling and false approach alerts on first sighting. Regression tests cover independent command dispatch and per-enemy approach history. Excluded the native SQLite library from managed references in the three test harnesses.

798 managed checks, 150 host checks, 2791 Ledger checks and 507 headless UI frames passed. Release build zero warnings/errors. Tests use synthetic game data and a mocked webhook. Live PvP and physical performance were not tested.

# 1.1.0.13 - full-LB Samurai targeting range (2026-11-17)

- Real plugin lifecycle tests cover entering on another job, switching to Samurai, the range feature alone with no ordinary overlay, checking an empty gauge at most once per 100 ms, no enemy scans, toggle off and PvP exit. Active drawing checks the current gauge and follows the current player each frame.
- Headless production rendering tested at two player positions. Every projected vertex is 20m horizontally from the current player, follows changes in elevation, and appears without a target. Spending LB produces zero projections on the next draw. 149 host checks and 507 UI frames passed. Native PvP rendering remains unverified.

# 1.1.0.12 intermittent Zantetsuken feedback - 2026-11-07

- Previous renderer discarded an entire marker when its configured height was above the viewport and dropped crossing ring segments unless both endpoints were inside. Previous confirmation handling discarded receipts before matching if the next tick was over 0.5 seconds late. Replacing a pending identical request also discarded its original start time. The old headless projector always returned true for every position, masking the clipping failure.
- Verified independently with production draw-list vertex deltas for a visible enemy with an off-screen marker and a ring crossing the viewport with every sampled endpoint outside. Clipped endpoints checked against the analytical intersection. Projection contract: https://github.com/goatcorp/Dalamud/blob/master/Dalamud/Game/Gui/GameGui.cs .
- Receipt-time capture reads the current target with matching full ID only on the framework thread, before handing the original event back unchanged. Copies one position into the bounded receipt queue. Otherwise the consumer resolves the already-validated object slot. Late frames within the bounded receipt window are processed; the marker can retain its own confirmed impact location when the actor disappears. Repeated queued presses preserve the original request start. No extra game actions or packet sends.
- Checked bounded expiry, duplicates, retargets, wrong actors/sequences, missing/reused targets, no idle callbacks, idle monitor reconciliation, and an injected 0.8-second-delayed receipt after despawn. Local pre-update logs showed three LB result events but had no information about specific rendered frames. This does not establish which issue occurred in that match. Live rendering/receipt-time position sampling after the fix remain untested.
- 794 managed checks, 144 host checks and 504 headless production UI frames passed.

# 1.1.0.11 command target marker and confirmed ring - 2026-11-04

- Added independent local feedback for explicit Zantetsuken commands: selected-target marker (default 3 seconds) and fixed 5m ring (default 2 seconds). Separate toggles, colors, height, size/width and lifetime; dependent controls hidden when off. Seven-language settings rendered and glyph coverage checked. Fixed new text encoding before publication and corrected the previous release announcement.
- Ring confirmation observes ActionEffectHandler.Receive metadata for the local caster/action 29537/type Action, matching the pending target and source sequence when known. Accepted UseAction, queue acceptance or LB consumption alone cannot produce the ring. Original receive function is called exactly once with unchanged arguments; no custom packets, native field writes, retries or automatic Purify added.
- Primary API reference: https://github.com/aers/FFXIVClientStructs/blob/main/FFXIVClientStructs/FFXIV/Client/Game/Character/ActionEffectHandler.cs and Object/GameObject.cs. Installed SDK signature compiled successfully. Actual native receive hook and PvP server behavior have NOT been exercised in the live game.
- Pending requests bounded to 16 and expire after 3 seconds; copied effect metadata queue bounded to 16; stale receipt over 0.5 seconds ignored. Duplicate results do not restart the ring. Late confirmation for target A after selecting B uses A. Missing/reused object slots suppress the ring; no stale saved-position fallback. Ring represents estimated area, not verified victims.
- Dedicated update/draw callbacks exist only during pending/visible feedback; hook enabled only while awaiting explicit command confirmation. One indexed actor lookup for marker/confirmation, zero actor-table enumerations. Outside PvP, disable, expiry and disposal clear state and detach callbacks. Default-on options add no idle monitoring.
- Final checks: 793 managed, 142 real-host lifecycle, 2,791 Ledger and 502 headless production UI frames passed. Managed tests cover target/caster/action/sequence matching, independent expiry, duplicates, bounded repeated input, queued sequence, invalid positions and serialization. Host tests inject copied metadata without enabling the native hook. Headless images visually inspected for Japanese settings and marker/ring geometry; zero unchanged configuration writes.
- Release build: zero warnings/errors. Production configuration/history and installed DLL untouched. In-game rendering, native detour behavior, actual action confirmation timing and physical performance remain live acceptance items.

# 1.1.0.10 workload and Zantetsuken audit ? 2026-11-04

- Audited framework/draw subscriptions, effective feature dependencies, LB gating, actor/status snapshots, AoE selection, request observation, Ledger worker/result hooks/fonts, and changed-only persistence. No production settings/history edits or installed DLL replacement.
- Reproduced before fixes: real-host range-ring-only feature enumerated other actors; a synthetic command selected a two-person flat cluster instead of a three-person cluster with horizontal offsets +/-4m and vertical offset +4m because old coverage used a 3D sphere.
- Effective notifications honor the global/category switch without erasing saved choices. Disabling all styles stops recommendation/focus monitoring. Self-only ring/pre-death features do not request other actors. Metrics-only does not start a monitor. Current-target counts do not perform all-center ranking; disabled HUD rows do not format their values. Support-only ticks between samples return before object reads; feature requirements cache on reconciliation.
- LB-gated legacy count/highlights and recommendation-only features skip actor scans below full gauge; gauge checks remain necessary to detect readiness. Complete LB recommendations/counts use the bounded 200-player snapshot independently of the optional smaller general actor budget. General geometry remains budgeted. Legacy shared-snapshot eligibility and HP-history pruning avoid nested searches; one target read per support snapshot replaces per-ally reads.
- Review-only monitoring has no draw callback. Ledger idle before duty (including inside PvP) and after leave/save drain has no update or draw callback; hiding overlay detaches rendering while recording survives. Fonts load only when overlay is first used; existing result hooks enable for active sessions and disable on finish. Explicit out-of-PvP preview still works and closes cleanly without per-frame subscription churn.
- Intentional work outside PvP: lightweight settings scheduler callback (60-second changed-only capture, no unchanged writes), event listeners, initial saved-configuration loading and enabled historical-review restoration, explicit settings/history/preview UI, and completion of already-authorized saves. No claim of literally zero instructions or zero startup I/O. Full snapshot collection remains an explicit diagnostic choice when feature 96 is off; normal default has it on.
- Selection: fresh command snapshot retained; count all eligible own-Kuzushi victims, rank all centers by coverage/current target/distance/ID, then stop at the first client-reachable center. Center reach/LoS remains client-authoritative; unknown victim LoS/movement/expiry at impact cannot be guaranteed. No custom packets, automatic actions, input throttles or Purify automation added.
- Geometry basis: official https://jp.finalfantasyxiv.com/jobguide/samurai/ confirms targeted 20m range / 5m AoE (read 2026-11-04). Investigator-authored https://github.com/PunishedPineapple/Distance/wiki/Distances-in-FFXIV documents independent horizontal/vertical AoE tests but explicitly has not tested PvP. Horizontal 5m plus independent +/-5m height is therefore an inferred estimate, NOT verified PvP server geometry. Retained player-center radius rather than importing unverified PvE enemy hitring expansion. The user's exact live incident is not conclusively reproduced or resolved by the synthetic slope case.
- Final automated checks: 705 managed (including 300 seeded exhaustive/randomized maximum-selection and reversed enumeration cases, boundary/range/LoS/ties/filter regressions), 130 real-host lifecycle/workload checks, 2,791 Ledger checks, 487 headless production UI frames. No changed-only persistence regressions.
- Measured synthetic work: 600 inactive frames after notification disable = 0 monitor/draw callbacks and 0 object reads; 600 support-only frames between scheduled samples = 0 additional object/actor reads. 72-actor reachable-best selection = 1 eligibility callback versus 72 previously; this measures calls, not native CPU time. Existing 10-second/6,000-frame tracker probe = 100 scans, 7,200 status-list reads. Storage: initial page 25 reads/8,700 bytes; 500 cached opens +0 reads/writes/bytes; concurrent page +25 reads; detail +1 read.
- One test-launch attempt hit shared DalamudPackager output locking because two referencing projects were built concurrently, and an initial Ledger invocation omitted its source-root argument. Both were rerun sequentially with complete arguments and passed. NuGet sandbox connectivity warning resolved by approved locked restore. Release build and package checks recorded in PUBLICATION_STATE.md. Live-game runtime/native hooks, physical CPU/SSD load and actual server hit results remain unverified.

# 1.1.0.9 full recheck — 2026-10-26

- Reviewed command dispatch/eligibility/native adapter and observation cleanup; actor snapshots, statuses, expiry, geometry, notifications and settings dependencies; lifecycle subscriptions; review persistence, Ledger history/background work and UI paths. No claim of exhaustive bug absence or live-game verification.
- Reproduced before fixes: new real-host recording-disable test failed because FinishReview gated finalization on the new disabled state, losing an already-authorized segment. New Ledger test with valid JSON `{}` and null required fields failed because these summaries reached the history page. Old code had no request reset in the shared Stop path used by job changes, PvP exit and disable.
- Fixes: finalize an existing authorized review segment exactly once on disable, without starting new recording; validate summary identity/required fields/enums/counts and detail event schema before returning records; reset/unsubscribe pending LB observation in Stop.
- 394 managed checks pass: targeting, filtering, feature settings, diagnostics/localization, notification math and persistence fault injection. 90 host checks pass: real start/disable/reconfigure review save, legacy never-enabled no-write behavior, real registered LB observer removal for job/leave/disable, no subsequent object/native access, command burst message suppression and full shutdown.
- 2,791 Ledger checks pass: corrupted-schema row skipped while valid neighbor survives; null detail array raises InvalidDataException, not NullReferenceException; existing inference, storage/delivery dedupe, privacy and mocked-webhook tests. Storage probes unchanged: first page 25 reads/8700 bytes, 500 cached opens zero new reads/writes/bytes, concurrent page 25 reads, detail one read.
- 487 production headless UI frames pass: all categories on/off, dependent controls/tooltips, sidebar and glyph checks. No unchanged configuration writes. Release zero warnings/errors; packaging preserves internal name and eight-entry allowlist. No installed DLL overwrite or production-data mutation.
- Automatic Purify remains removed. No action retry, custom packet, hook or native-field write added. Runtime actor data, server acceptance, actual rendering and physical performance remain unverified.

# 1.1.0.8 recheck — 2026-10-25

- 394 managed checks: target selection/failure paths, source/expiry/range/coverage, feature settings, known status diagnostics and seven message languages, clearing legacy enabled Purify, persistence/recovery and idle work. Deleted 120 obsolete Purify-continuation checks with the removed feature; totals are not directly comparable to 1.1.0.7.
- 78 real-host lifecycle checks: actual command dispatch for disabled/outside-PvP/dead/wrong-job/missing-player states emits specific Japanese text, ten immediate presses produce one MESSAGE, no candidate scans/native calls on these early failures. Existing per-press validation and lifecycle unsubscribe regressions retained.
- 2,789 Ledger checks: inference replay, storage, privacy, mocked webhook, localization. Cached history reads/writes remain zero. 487 headless production UI frames: categories, hidden child controls, tooltips, sidebar and seven-language font coverage including every new diagnostic character.
- Review scope: command entry/target filtering/native adapter/request observation, actor snapshots/expiry, notifications and coverage, settings-to-runtime controls, lifecycle, persistence and Ledger regressions. Found/fixed loss of precise failure reasons, unbounded pending LB observation, and missing Guard/invulnerability filters for AoE victims (centers already filtered). Native action status is read for diagnosis only, never used to suppress explicit LB attempts.
- Purify execution, continuation and UI setting removed. Legacy persisted true is sanitized false; only the LB UseAction call remains. No automatic action/retry or packet construction introduced.
- A request with no observed LB consumption after three seconds ends observation and reports unknown outcome, not confirmed failure. Queue disappearance is reported separately. No native-field writes and no input throttle added. Actor/state observations are not authoritative server rejection reasons; unknown codes remain explicit.
- New tests cover AoE exclusion toggles independently, low-HP counts, and untargetable victims. Release zero warnings/errors. Installed plugin DLL untouched. Real game acceptance, server rejection reasons, latency, rendering and physical performance remain unverified; this recheck does not establish absence of every bug.

# 1.1.0.7 command continuation and focus display — 2026-10-23

- 487 managed checks, 68 host lifecycle checks, 487 headless UI frames; clean Release build (zero warnings/errors).
- Purify continuation: no action without an explicit command, wait for removal/animation lock, exactly one continuation, expiry and invalid context cancellation. A 99-press simulated burst while blocked and during animation lock does not reset or cancel the continuation; repeated blocked presses do not extend its two-second deadline.
- Production wiring: only accepted or natively queued Purify starts continuation. Each framework update observes existing state; no Purify retry loop. Continuation re-runs fresh Zantetsuken selection/minimum/exclusion checks. Target-only/dry-run never execute Purify; pending work clears on logout, territory change, disposal, disable, owner/job/target changes or spent/unknown LB.
- Existing enemy-target counter uses the bounded shared PvP actor snapshot. New overhead drawing and per-feature controls do not introduce a second scan or disk writes. Disabled feature suppresses both new display and children; non-PvP remains suspended. Observed target data can be incomplete/stale and is not proof of enemy attack intent.
- New localization keys cover seven languages and enter the managed font glyph set. UI toggles, color picker, size/height controls rendered headlessly; installed DLL and game state untouched.
- Source of current Purify removability and Zantetsuken bind restriction: https://na.finalfantasyxiv.com/jobguide/samurai/ (read 2026-10-23). Status IDs remain explicit known client IDs; unknown effects do not trigger Purify. Native GetActionStatus determines current availability rather than a hard-coded cooldown/MP value.
- Enemy LB readiness: not implemented; inspected published FFXIVClientStructs Character, LimitBreakController, EnemyListNumberArray, AddonEnemyList and PvPSpectator. No validated enemy-ID-to-gauge mapping found. CC team HUD and large PvP require further native validation; no guessed offsets, extrapolated readiness or nonfunctional toggle shipped.
- Real native action acceptance, server success and in-match overlays remain unverified. No custom packet construction/sending or native state writes added. Runtime checks supplement, but do not replace, the client's/server's checks.

# 1.1.0.6 persistence validation — 2026-10-22

See PERSISTENCE_AUDIT_2026-10-22.md for measured logical write counts, migration, shutdown and fault-injection results. No production migration or installed DLL replacement.

# 1.1.0.5 explicit press semantics — 2026-10-21

- 343 managed checks: 21 consecutive explicit selection/execution calls (initial simulated rejection followed by success) result in 21 attempts, with no automatic attempt; expired Kuzushi prevents the next attempt.
- 62 real-host checks: 20 immediate production command dispatches all revalidate the player despite prior pending observation, while error text remains limited to one message. Existing outside-PvP zero-scan and disposal checks retained.
- Removed command time/staleness throttle, pending gate, and GetActionStatus/queued-action pre-rejection. Production native entry remains exactly one UseAction(None) per eligible non-dry-run execution; request tracking is diagnostic only, reset on each press, never an input filter.
- Candidate eligibility (own Kuzushi, range/LoS, exclusions, minimum count), PvP/SAM/alive/full gauge, and dry run remain intact. No automatic retry, queue override, packet construction or native-field writes.
- No idle scan increase: selection is per explicit press; UI/gauge-triggered calculation is unchanged. Native in-game queueing, server acceptance and impact remain unverified.

# 1.1.0.4 request recovery — 2026-10-19

- 320 managed checks, including rejected request with unrelated queue, local queue cancellation, queue execution/sequence wrap, false return with sequence advancement, duplicate suppression, passive timeout does not recover, manual recovery blocked while busy/queued, delayed explicit recovery, consumption and unrelated later action activity.
- 59 real-Plugin host lifecycle checks pass. Native game action execution is not simulated by these host tests; live PvP validation remains outstanding.
- Normal UseActionMode.None retained. Read-only queue/type/ID, sequence, cast and animation-lock observation; no hooks, custom packets, native-state writes or automatic retries.
- Unknown-result recovery waits at least three seconds and requires a fresh explicit command, full gauge and idle client, then existing eligibility/range/status/minimum-count checks. This timeout is NOT proof of server rejection; extremely delayed outcomes remain unverified.
- Request observation runs only while pending, reads constant-size native fields and adds no actor/status scans or LB geometry when gauge is not full. Ordinary frame observation cannot execute an action.
- Standard common tabs and installed plugin files untouched.
- Native API reference: https://github.com/aers/FFXIVClientStructs/blob/main/FFXIVClientStructs/FFXIV/Client/Game/ActionManager.cs (None = hotbar; Macro = no queue).

# 1.1.0.3 hierarchy validation — 2026-10-19

- 307 managed checks: hierarchy gates, timer-only expiry color, LB-only display condition, shared LB alert independent from Samurai parents, duplicate alert migration in all profiles, migration of disabled legacy Samurai category.
- 59 host checks: parent-off stops monitoring while retaining child selections; re-enabling restores it; disabled Zantetsuken support rejects the command before native/object access.
- 473 production UI frames: on/off groups, all 80 feature tooltips in Japanese/English, sidebar pages, real ImGui profile toggle; zero unchanged config writes, four font faces checked. Hierarchical Samurai screenshot inspected.
- Same status exclusion predicate feeds recommendation/count candidates, timer/other-Samurai labels and cached legacy marker/line eligibility; no per-frame status rescan added. LB geometry remains full-gauge-only.
- Color widgets use NoInputs with read-only RGB. Parent common tabs unchanged. Live-game drawing, audio and action success remain unverified.

# 1.1.0.2 settings audit — 2026-10-19

Full inventory and concrete consumers: SETTING_AUDIT.md. No claim of live-game validation.

- 300 managed checks pass, including active-profile editing, independent tracking/death dependency gates and shared scan intervals; bilingual help for every feature.
- 56 real-host checks pass. Standalone offscreen tracking subscribes/scans, turning it off stops callbacks, configured mute duration is consumed. Export-only mode loads old typed-compatible death summaries; recording-off cannot append pending summaries.
- 2,781 integrated Ledger checks pass. Fake HTTP only; no Discord delivery. Cached reads remain zero additional I/O, first page 25 reads, concurrent page +25, detail +1, 8,700 summary bytes.
- 477 production UI frames pass: all categories on/off, 81 tooltips in both Japanese/English, navigation pages, actual ImGui checkbox input updates active profile and reveals detail without changing legacy switches. Zero unchanged config writes. Glyph coverage checked against four font faces.
- Common tab source unchanged. Native game availability/projection/clipboard/audio behavior remains untested in a live match; no installed plugin overwrite.

# 1.1.0.1 validation — 2026-10-19

- 205 managed checks pass, including job/fixed command caps, oversized saved-range correction, and existing targeting/request gates.
- 48 real-host lifecycle checks pass; no additional idle scans introduced.
- 84 headless production UI frames pass: eight feature groups and ten sidebar pages in Japanese/English. Job settings and command-copy pages rendered; zero unchanged config writes. Common top-tab implementation unchanged.
- Release build succeeds; no live-game or OS clipboard interaction validation. Copy uses ImGui SetClipboardText and does not dispatch a command.
- Command-only feature flags 42/70/72/81 removed from the catalog and execution gates. Global enable, PvP/living-player gates, dry-run and request throttling retained; local mute remains usable outside PvP.
- Enemy selection caps: melee/tank 3m, ranged/healer 20m; allies 20m. General targeting is not a guarantee that a particular action can hit. Zantetsuken retains native availability checks.

# 1.1.0.0 expansion validation — 2026-10-19

## Executed

- Managed feature/regression suite: **206 checks PASS**. Job ranges, migration, active content profiles, individual/group switches, stable alert edges/rearming, hitbox distance, area/low-HP counting, minimum LB coverage and exclusions, plus existing source-ID/gauge/request-gate tests.
- Host lifecycle suite: **48 checks PASS** using the real Plugin constructor and thread-enforcing doubles. All new targeting commands registered; all features enabled outside PvP still produce zero object reads/enumerations and no hidden initialization errors. Leave/unload removes callbacks; missing local player recovery preserved.
- Integrated Ledger suite: **2,781 checks PASS** against this assembly. Result parsing, observed/official KDA separation, inference replay, retention/page caches, character isolation, CSV escaping, DPAPI, durable duplicate delivery prevention. HTTP is a fake handler; no actual Discord messages sent.
- Ledger I/O measured: first page 25 summary reads, cached opens +0 reads/+0 writes/+0 bytes, concurrent new page +25 reads, detail +1 read. Test summary bytes 8,700; 60 saved matches generated 120 file writes. 2,000 inference cases: 16.3 ms in this run (test host, not gameplay).
- Headless production UI: **44 frames PASS**. Eight category panels in Japanese/English, real main settings and a synthetic support HUD. Zero config writes during unchanged rendering. All generated support glyphs present in all four regional host font faces. Local artifacts under artifacts/ui-final-1100 (ignored by Git).
- Release build: zero warnings/errors. Common StandardPluginTabs.cs unchanged. Package has the explicit eight-file allowlist, including both integrated license notices; no host DLLs, player records, webhook data or test artifacts.

## Inspection / operational boundaries

- Every gameplay command checks PvP and alive local player before scanning; 200-candidate cap; final identity/target eligibility/range checks. Target/UseAction calls are only in explicit command handlers. Existing request latch protects ambiguous native requests from resending.
- Zantetsuken geometry is behind full-LB checks. General AoE is a separate opt-in analysis. Draw reads cached coverage; it never invokes area search or UseAction. When support scanning is active, legacy Kuzushi tracking uses the shared value snapshot and LB coverage result.
- Local audio uses bounded PCM and per-sample volume, no game mixer modification. Notification priorities are applied after evaluating the batch; stable conditions and cooldowns prevent repeated notification.
- New feature controls are Japanese/English; other common language selections use English for new controls. Existing and integrated Ledger strings retain seven-language coverage.
- Native action/readiness, status IDs/ownership, incoming result signatures and real scene rendering were **not exercised in the live game**. No assertion of actual kills, accurate hit outcomes, safe routes or live CPU timings is made. Test timing is not gameplay performance evidence.
- Range/invulnerability tables are explicit and limited. Current local sheets checked Guard 3054/3673, Kuzushi 3202, Chiten 1240, Resilience 3248, Undead Redemption 3039; Guard 29054, Purify 29056, Elixir 29055, Recuperate 29711 / 2000 MP. Unknown effects are not inferred.
- Incoming result code is copied from the user's PvP Ledger with its build guard and upstream notices. It observes only; no outbound packet API, packet construction, bypass or resource writes were added.
- Published ZIP/index verification is recorded in PUBLICATION_STATE.md after publication. Installed plugin files are not replaced with unpublished builds.

---

# Validation — 2026-10-19

## 1.0.0.7 PvP Supporter rename, low-HP target, request latch and visible count

- Display name is PvP Supporter; InternalName, existing repository/ZIP, config path and old commands are unchanged. New /pvpsupporter settings alias and /pvplowhp target-only command.
- Low-HP command: user-selected default range 3m, configurable 1–50m; absolute current HP, hitbox-adjusted 3D distance, enemy player classification through native ClassifyTarget. Fresh maximum 200-player scan only on explicit invocation, no status reads or automatic attacks; revalidates identity/life/range before setter. Does not check walls or invulnerability.
- 102 managed + 38 host checks pass. Added minimum HP, range boundary, friend/self/dead exclusion, ties, malformed coordinates, 200 cap, default range, command aliases and zero outside-PvP reads. Native classification/target selection and renamed installer flow remain unverified in game.


- RequestGate is set before targeting/UseAction. Accepted calls, existing queue, changed action sequence or ambiguous exceptions remain latched until valid gauge depletion is observed. Confirmed rejection allows manual retry after 1s. Pending observation reads only gauge fields; no enemy scans or network hooks, stops on consumption/territory/logout/disposal, and also works with overlays disabled.
- Plugin error chat/log messages share a 3s limiter. Existing command ingress debounce (250ms) remains. No global game-error suppression.
- Count moved from background to foreground with dark backing and independent color/size/height/screen-Y settings plus settings-only live preview. Marker alpha and height can no longer hide the count inadvertently. PvP fullness compares CurrentUnits to one BarUnits instead of multiplying by BarCount; corroborated with upstream field declarations and a public PvP readiness implementation, not live memory observation.
- Request-gate regression checks cover: pending latch beyond any timeout, continued full gauge, observed depletion, rejected-request delay, message window, config clamping/roundtrip and real Plugin command spam with zero outside-PvP object reads. Native acceptance, gate values and actual display remain unverified in game; no logged overlay exception explained the reported hidden number.
- Canceled accepted queues with no LB consumption remain latched until territory/logout/reload; conservative handling avoids retransmitting an ambiguous request.

## 1.0.0.6 hotbar execution mode

- Upstream ActionManager.UseActionMode.None (0) explicitly describes usual execution such as a hotbar press; Macro (2) suppresses queueing. Adapter now uses None for the single UseAction request.
- Existing target selection, preflight checks and duplicate suppression remain. No synthetic UI click, custom packet or custom retry. Client's standard queue/check behavior is permitted; preflight checks may reject before reaching UseAction.
- 85 managed and 34 host checks pass; Release zero warnings/errors. Native hotbar parity/queue timing remain unverified in game. Earlier sections describe their historical versions.

## 1.0.0.5 overhead maximum count

- Gauge read uses host LimitBreakController IsPvP, CurrentUnits, BarUnits and BarCount; requires positive units/bars and current >= units * bars. No action execution is used to query readiness. Full gauge is distinct from temporary action lock.
- Shared FindBest selection returns maximum total own-Kuzushi count including center. Display uses native reach/target eligibility without GetActionStatus, so cast locks do not imply an empty gauge. No target setter/UseAction on the display path.
- Existing Tracker scan is reused, with up to 200 player/status candidates independent of highlight distance while count is enabled. Maximum 40,000 distance comparisons per scan; zero additional enemy/status scans during drawing. Numeric drawing rechecks only gauge fields and cached expiry. Full calculation occurs at ScanIntervalMs (default 100ms); if no own targets or LB is not full, no coverage calculation.
- 85 managed + 34 host checks pass, including partial/full/invalid/PvE gauge, consumed LB, empty/expired snapshot, maximum count including center, unreachable centers and zero execution attempts during selection. Outside-PvP tests remain green.
- These are deterministic tests/implementation bounds, not live CPU or game acceptance measurements. Native gauge values, numeric positioning, collision geometry and actual hit count remain unverified in game.

## 1.0.0.4 explicit Zantetsuken command

- Current game Action sheet: 29537 = PvP Zantetsuken, Range 20, EffectRange 5, CastType 2. Official Samurai job guide agrees on target-centered 5m AoE and 20m range.
- Inspected upstream Dalamud ITargetManager and FFXIVClientStructs ActionManager declarations. Uses Target setter, CanUseActionOnTarget, GetActionInRangeOrLoS, GetActionStatus and UseAction with Macro mode (no queue). Builds against installed host bindings. No copied upstream code or shipped host binaries.
- Command runs only on explicit invocation, framework thread, logged-in live SAM in PvP excluding Wolves' Den. It reads a fresh maximum 200-player snapshot, up to 200 status lists, maximum 40,000 pair distances, 200 availability evaluations plus final revalidation. No work is added to idle frames. Repeated calls within 250ms and dispatch delayed over 500ms are dropped.
- 74 managed tests and 34 host tests pass. New checks cover inactive zero reads/actions, maximum coverage, blocked centers, ties, other source exclusion, 5m boundaries, vertical separation, failed action with no retry, empty status snapshot, 200-candidate cap, command registration, PvP gating and handler disposal.
- Coverage uses 3D center distances, not exact server hit geometry. Native calls and actual macro execution cannot be exercised by managed doubles and remain unverified in game. Native API compatibility beyond the installed host is not guaranteed.
- Source review: no packet send/receive APIs, packet serialization, hooks, cooldown/resource/position writes, bypass modes or automatic retries. Native pointers are confined to the action adapter; normal client action calls can produce normal game traffic. This supersedes the previous read-only implementation description below.
- Framework/scan tests verify no outside-PvP monitoring regression. Command feedback/help is localized in all seven languages; 667 current source-string characters verified in all four host Noto Sans CJK regional font faces using cmap tables. Live font rendering remains unverified.

## Earlier validation — 2026-10-18

## 1.0.0.3 monitoring recovery fix

- Confirmed code defect: reconciliation required LocalPlayer to exist and be SAM before subscribing; Update also permanently unsubscribed when LocalPlayer temporarily disappeared. No subsequent event was guaranteed to restart it.
- Reproduced against the previous implementation using the actual Plugin and nullable public-service doubles: failed with `PvP entry with missing player must keep recovery callback`. After the fix, entry without a player, player disappearance/reappearance, and temporarily unavailable job resume enemy enumeration without another client event.
- Monitoring lifecycle now depends only on enabled settings/login/PvP. Player validity and SAM job are per-frame scan/render gates, clearing the cache and skipping enemy reads while unavailable. No new task, timer, network access or outside-PvP polling.
- 31 host lifecycle checks and 64 managed checks pass. After recovery and PvP exit, 600 host ticks cause zero player reads and there are zero update/overlay subscriptions. Other jobs have zero enemy/status enumeration; a local player readiness check remains active only inside PvP.
- Local logs confirm the reported release loaded and a PvP entry occurred, without a logged overlay exception. They do not record LocalPlayer availability; attribution of the user's exact match failure to this defect remains unverified. No claim of live-game acceptance.

## 1.0.0.2 diagnostic release

- Local game data confirms Status 3202 is Kuzushi. This does not establish the cause of the reported detection failure.
- Added cumulative detection, source-match, invalid-duration, draw-request and projection counters. Uses the existing status iteration; no extra scan, network, persistence or game action. Counters include repeat observations.
- Preserved original selection logic. An unverified additional Hostile filter was removed before publication; no detection fix is claimed.
- 64 managed checks and 25 real-Plugin host lifecycle checks pass. Diagnostic counters are not covered by these existing tests; live verification remains pending.
- Package uses six explicit entries and a UTF-8 manifest; Windows PowerShell 5.1 compression assemblies are loaded explicitly.


## 1.0.0.1 installation fix

- User's Dalamud log confirmed `InvalidOperationException: Not on main thread!` from `ObjectTable.LocalPlayer` during the 1.0.0.0 constructor. Download/extraction succeeded; plugin construction failed and the installer subsequently removed the DLL.
- Reconciliation now runs through public `IFramework.RunOnFrameworkThread`. Constructor initialization never reads the object table from the installer worker. Inactive gates short-circuit before any player access. Queued work checks disposal and observes/logs exceptions.
- 25 new host lifecycle regression checks invoke the actual Plugin constructor on a worker with thread-enforcing service doubles. Cover loading inside/outside PvP, one-shot dispatch, no inactive player reads or persistent subscriptions, duplicate events, PvP exit, full unsubscription, disposal before dispatch and deferred errors. All passed, along with 64 existing tests.
- This verifies the logged threading failure offline, not a successful install inside the live game. An FFXIV restart clears callbacks from any failed 1.0.0.0 construction before reinstalling/updating.
- Build source paths are mapped to `/_/KuzushiBeacon` so diagnostic symbols do not embed developer filesystem paths.

## Automated verification

- Release on .NET SDK 10.0.401 / Dalamud.NET.Sdk 15.0.0, installed API 15 host references.
- 64 checks: PvP/job/toggle gates; own-source versus another samurai; status identity and lifetime; invalid IDs/durations; dead/untargetable/out-of-range/nonfinite positions; expiration/dispel; ownership transitions; bounded cache; scan throttle; seven-language completeness, normalization, initial fallback and persistence; independent visibility/color/alpha settings; invalid-config clamping.
- 196 strings across seven languages. All 580 required codepoints are present in the host's Noto Sans CJK Regular collection. Verified font order is JP=0, KR=1, SC=2, TC=3; the plugin uses those regional faces. No font files are shipped.
- Canonical StandardPluginTabs.cs is copied byte-for-byte. The settings, language settings and Support tabs use stable IDs and the original colors, spacing and click-only support behavior.
- Original 512×512 PNG icon visually inspected. No third-party or game artwork.
- Source inspection: no packet/network APIs, native pointers, hooks, signature scanners, memory writes, action/target/marker commands, HTTP requests, telemetry or extra plugin dependencies. Runtime external navigation consists only of the canonical click-triggered Ko-fi link.
- Source package excludes local paths, personal data, credentials, build intermediates and host DLLs. Release ZIP uses six explicit allowlisted entries: own DLL, deps manifest, plugin manifest, LICENSE, NOTICE and icon.

## Access and performance budget

These are deterministic managed simulations, **not measurements inside FFXIV**. Status-list iteration cost and native-wrapper overhead remain unmeasured.

| Scenario | Target | Simulation result / implementation evidence |
| --- | --- | --- |
| Outside PvP, UI closed | 0 scans; 0 status reads; no update/draw subscriptions | 36,000 inactive calls (10 minutes at 60 FPS): 0 reads. Plugin unsubscribes on exit/disable; other jobs inside PvP skip enemy/status reads. |
| 72 players, 100 ms checks | ≤10 scans/s; ≤720 status-list reads/s | 6,000 frames over 10 simulated seconds: 100 scans, 7,200 candidates, 7,200 status-list reads. Managed fake-world total elapsed 0.303 ms on this host; not a game CPU estimate. |
| All candidates | ≤200 candidates/cache entries | 500 supplied candidates: 200 status reads, 200 cached targets. |
| Repeated frame within interval | 0 additional status scans | 99 calls inside the first 100 ms produce no additional scan. |
| Config view/tab navigation | 0 saves without edits | Read-only UI; saves originate only from changed widgets/language or one-time language initialization. |
| Settings drag | Coalesce writes | 600 ms debounce; flush on closing/unload; language persists immediately. |
| Game scan/draw | 0 DB writes; 0 network requests; 0 transferred bytes | No DB/network client exists in the plugin. All reads are local public host API reads. |

The target cache lasts at most the configured interval plus 50 ms, or the remaining debuff lifetime, whichever is shorter. Maximum interval is 500 ms. Refresh replaces only this small in-memory list. Transition, disable, fault or ownership change clears it. No character IDs/names or target data are persisted. Removal detection may lag one check interval. Position reads happen only for selected targets during rendering.

## Required live acceptance (not yet performed)

- In Crystalline Conflict, Frontline and Rival Wings: own Chiten-generated Kuzushi matches the expected enemy; another samurai's debuff never matches. Verify status source behavior, including simultaneous samurai applications.
- Death/respawn, territory changes, job changes, login/logout, dispel and natural expiration correctly start/stop overlays. Wolves' Den and normal/PvE areas stay inactive.
- Line projection, camera movement, all races, configurable height, screen edges, UI scale and hidden UI. The head marker uses configurable height above feet, not a skeleton attachment. No terrain occlusion test is performed.
- Native font atlas rendering, seven-language switching and long German/French labels at supported window sizes. Glyph coverage was checked offline; rendering has not been visually verified inside the game.
- Real scan duration and FPS in crowded PvP. Settings exposes cumulative scans/candidate/status-list reads and last scan time for this purpose.

Published as a public preview with these limitations disclosed. No installed plugin DLL was replaced during development.

