## 2027-01-01 - PvP Supporter 1.1.0.20

- [Source](https://github.com/Roxyz0501/PvPSupporter/commit/d473462e70be3b34633a2e5b58903bc9a554e191), [Release](https://github.com/Roxyz0501/PvPSupporter/releases/tag/v1.1.0.20), [ZIP](https://github.com/Roxyz0501/PvPSupporter/releases/download/v1.1.0.20/KuzushiBeacon-1.1.0.20.zip). Anonymous repository, icon and ZIP returned HTTP 200. The public ZIP matched all 235332 bytes and all eight entries, including the tested DLL. ZIP SHA-256 `6233CC10FCCF6D0D093C73F6C83BD0113CC800B0FA385AD26294FB6939BB9EB7`.
- Replaced the sidebar copy page with the canonical Commands tab immediately after Settings. All three common UI files match the templates. No external plugin dependencies, so Information stays hidden. The public DLL contains 13 command roots, 22 inputs, one subcommand level and 154 localized descriptions.
- Clean Release build, zero warnings and errors. Passed 1,204 managed checks, 162 host checks, 2,791 Ledger checks, 503 standard UI frames and all 154 headless ImGui copy clicks across seven languages. Live game installation and PvP were not tested.
- [Shared index](https://github.com/Roxyz0501/DalamudPluginRepo/commit/6ce564117f9d9c3e3b56c83f9d3517c483682028) updated eight fields of KuzushiBeacon only, preserving all 24 other entries from parent `e74b4fcef00b62bc95eb0ef6e664862fe1de6457`. Source, ZIP, committed index and the regular public main index agree on version, bilingual Punchline and Description. Verified the install, update and testing URLs.

## 2026-12-12 - PvP Supporter 1.1.0.19

- Release https://github.com/Roxyz0501/PvPSupporter/releases/tag/v1.1.0.19 at 719126fdbdbf1f34331133907e76f77b2cb6a1d2. Anonymous ZIP, DLL, manifest, eight entries, repository and PNG verified. ZIP 229153 bytes, SHA256 75EF96025F8B1483D9E2A327B9E4D71ED50C2117A88FF0170AEE21F8C7AEDE6C.
- Shared index 1008c83981b3f5421c24e84f06770539d56dc851 verified on the commit and main. Updated the PvP Supporter entry and preserved all 18 other entries.
- Reduced allocation in the simulated 72-actor HUD from 13,409 to 3,344 B/frame. Empty LB sampler over 12,000 ticks went from 3,056,000 to 184,000 B with the same 1,000 gauge reads and zero player enumerations. See VALIDATION.md for conditions. All 77 rendered images matched. Shared template and copy hashes unchanged.
- Release build zero warnings/errors. 1,204 managed checks, 162 host checks, 2,791 Ledger checks, 507 standard UI frames and additional HUD regressions passed. Live PvP CPU and FPS unmeasured.

## 2026-11-23 - PvP Supporter 1.1.0.18

- Incorporated the canonical StandardPluginInfo.cs and StandardPluginTabs.cs unchanged. No external Dalamud plugin dependencies. The settings window passes a null info callback with zero definitions. Existing settings views matched the prior release in five pixel comparisons. 802 managed checks and 507 headless UI frames passed. Release build zero warnings/errors.
- Release https://github.com/Roxyz0501/PvPSupporter/releases/tag/v1.1.0.18 at f65deb6e81f43ee7000c2db8412a506649c98c64. Public package, manifest, DLL, repository and icon verified. ZIP 227265 bytes, SHA256 ADBE34C880C9DDD1E2C6C7CDAABEAE442CB9889CA91B9849D58281C3AF6079E5.
- Shared index ebded410ad6ee61e00747962af98e5eb46286231 verified. Only the PvP Supporter entry was updated.

## 2026-11-22 - PvP Supporter 1.1.0.17

- Renamed the existing GitHub repository to Roxyz0501/PvPSupporter. Repository ID 1423674147 was preserved. Verified the old repository redirects to the new name and the old 1.1.0.16 package remains accessible. The internal plugin ID remains KuzushiBeacon.
- Release https://github.com/Roxyz0501/PvPSupporter/releases/tag/v1.1.0.17 at 107f56834956611af5bc66b416fb7f33d90f98e9. Verified anonymous ZIP, DLL, manifest, eight entries and icon. ZIP 221535 bytes, SHA256 C54C8A761D58F9B64CCF9310448DE73EE3EA93D39090778E4F034D38FF6813B0. Release build zero warnings/errors.
- Shared index 2f298cc9bc57b54a926c78dc32d8961509b0b3fc uses the new repository, icon and install/update/testing URLs. All other entries preserved.

## 2026-11-18 - PvP Supporter 1.1.0.16

- Release https://github.com/Roxyz0501/KuzushiBeacon/releases/tag/v1.1.0.16 at b7d423ba7f7a1910a9a965a38ebf2b6bc487396a. Anonymous ZIP, DLL, manifest, eight entries, repository and icon verified. ZIP 221595 bytes, SHA256 BEFA5F49C31857DEF330D49F836A528080EB623BD9B14364CE9E570BEBB13D2A.
- Shared index 453019599844f0fc4881d26cd87c5cb5ea0922cb. Committed index verified with all 16 other entries preserved. Initial ordinary raw URL version 1.1.0.15.
- Audited actor scans, LB gates, drawing and Ledger subscriptions. 802 managed checks, 155 host checks, 2791 Ledger checks and 507 headless UI frames passed. Release build zero warnings/errors. Live PvP performance unmeasured.

## 2026-11-18 - PvP Supporter 1.1.0.15

- Release https://github.com/Roxyz0501/KuzushiBeacon/releases/tag/v1.1.0.15 at 278064133491d763b13f08ffe932fbb13e2ea0f8. Anonymous ZIP, DLL, manifest, eight entries, repository and icon verified. ZIP 221166 bytes, SHA256 40DCD4DFE7EE16BF01C96D8C62E7C8E9A459CE752B20C36ABA46DC48E17F83AE.
- Shared index c9b38caaf8ddd2ecfcfa3830cbdfad969acf2648, committed entry verified, 16 other entries preserved. Initial ordinary raw URL version 1.1.0.14.
- Fixed command cooldown interference, Samurai category gates, stale LB feedback and false Elixir approach alerts. 798 managed, 150 host, 2791 Ledger checks and 507 UI frames passed. Release build zero warnings/errors. Live PvP unverified.

## 2026-11-17 - PvP Supporter 1.1.0.14

- Release https://github.com/Roxyz0501/KuzushiBeacon/releases/tag/v1.1.0.14 at a9aee3199343b2eb1ecbdaf24214f65955bef9eb. Public ZIP 221050 bytes, SHA256 5C0EB329710E3769389F22D5CDD064CF81F66A17CF3F73F8ACE24A4CA7FFEDE4. Anonymous ZIP, DLL, manifest, eight entries, repository and icon verified.
- Shared index 7abea545288a7ea4a8fc9564fef2e15fa527d062. Committed index verified with 16 other entries preserved. Initial ordinary raw URL version 1.1.0.13.
- 20m ring height defaults to 0.5m above the player's feet and is adjustable from 0 to 3m. 507 headless UI frames passed, including projections at default and custom heights after moving. Release build zero warnings/errors. In-game terrain visibility unverified.

## 2026-11-17 - PvP Supporter 1.1.0.13

- Release https://github.com/Roxyz0501/KuzushiBeacon/releases/tag/v1.1.0.13 at fd1622e5f18d73d9e90655b456953a364e5df488. Public ZIP 221006 bytes, SHA256 5DCC4F6E98C49D3001EE0D7EE96E48F7C678E436BCC431B89ADD0327DD6DD120. Anonymous ZIP, DLL, manifest, eight entries, repository and icon verified.
- Shared index d9685de8acd1169832c4c2f5afbf362a8a2864cc. Committed index verified with 16 other entries preserved. Initial ordinary raw URL version 1.1.0.12.
- Full-LB 20m targeting ring follows the local Samurai. Defaults on, with independent color/width. 794 managed checks, 149 host checks, 507 headless UI frames. Release build zero warnings/errors. Native live match rendering unverified.

## 2026-11-07 - PvP Supporter 1.1.0.12

- Release https://github.com/Roxyz0501/KuzushiBeacon/releases/tag/v1.1.0.12 at c0317b822f21b2ee751051d2118898e3f110c05d. Anonymous public ZIP 219902 bytes, SHA256 00650B935E1FC8AFD4E8CEA6BE249C7724069949ED7D12D7C6E8C3D215AE5601. Eight entries, DLL, manifest, repo and icon checked.
- Shared index 256540607b88200c361cde33eb179d8111aec54f. Committed index verified, 15 other entries preserved. Ordinary raw URL initially returned 1.1.0.12.
- Fixed viewport clipping, receipt handling through delayed frames/overlapping presses and feedback lifecycle. 794 managed checks, 144 host checks, 504 headless UI frames. Release build zero warnings/errors. Live post-fix game rendering and native receipt-time sampling unverified.

## 2026-11-04 - PvP Supporter 1.1.0.11 command feedback

- Release: https://github.com/Roxyz0501/KuzushiBeacon/releases/tag/v1.1.0.11
- Source/tag: ad9b82e6a4570c05db37d9e60d6b755f605b9339.
- ZIP: 217,866 bytes; SHA256 A47BD57FD3CCF2940C5769A33C31AFF433771F1DA0BBDDE2C15ADD77356DB86F. Anonymous public redownload equals the local package/current Release DLL; eight entries, version and internal identity verified. Repository HTTP 200 and icon image/png.
- Shared index commit: 1db4c7900a557ed223ccbc2547c37ab9a54232e7. Commit-pinned connector verified at 1.1.0.11; fourteen other entries unchanged (fifteen total). Initial anonymous main URL still served cached 1.1.0.10; CDN propagation tracked separately.
- Selected command target gets a configurable local marker. Confirmed own action-effect receipt produces a configurable fixed 5m ring; mere request/queue acceptance or gauge consumption is insufficient. Default marker 3 seconds / ring 2 seconds. Bounded short-lived observer and callbacks, no idle actor scans. No custom packet sends or automatic Purify added.
- Final checks: 793 managed, 142 real-host, 2,791 Ledger and 502 headless UI frames; Release build zero warnings/errors. Japanese settings and feedback geometry visually checked. Native receive hook/live server timing and actual in-game rendering remain unverified. See VALIDATION.md.
- Corrected previous v1.1.0.10 release-body encoding; its tag/ZIP unchanged. Installed DLL and production histories/configuration untouched.

## 2026-11-04 ? PvP Supporter 1.1.0.10 workload / selection audit

- Release: https://github.com/Roxyz0501/KuzushiBeacon/releases/tag/v1.1.0.10
- Source/tag: 559c2fdb74e565eecc4d0b57d74afb92eac3d343.
- ZIP: 208,564 bytes; SHA256 BC5CF04214854B57548AFD67A7481DA69F80206813D357C6EF1C42DD8A50DE89. Anonymous redownload equals the local package/current Release DLL; eight allowed entries and manifest version/internal identity verified. Repository and icon HTTP 200, icon image/png.
- Shared index commit: 6bd79d9a15e8dc7c411700ae78c859f6c1520465. Commit-pinned connector and ordinary anonymous main URL both verified at 1.1.0.10; fourteen other entries unchanged (fifteen total).
- Stopped ineffective notification/style-only monitoring, unnecessary self-only actor scans/all-center comparison, between-sample object reads, record-only drawing and idle Ledger callbacks. LB-gated snapshots avoid actors below full gauge. Ledger fonts are lazy and existing result hooks active-session-only. Required settings scheduling and final saves remain.
- Zantetsuken uses horizontal-circle/independent-height coverage and ranks before native center checks; complete 200-player bounded LB snapshots avoid general-budget truncation. Slope model reproduces old two-vs-three selection; 300 exhaustive/randomized comparisons pass. Exact live incident and PvP server geometry remain unconfirmed; see VALIDATION.md for the source/inference distinction.
- Final checks: 705 managed, 130 real-host, 2,791 Ledger, 487 UI frames. Release build zero warnings/errors. Synthetic 72-actor reachable-best selection makes one center-eligibility check versus 72 previously; no physical native CPU claim. Outside-PvP/disabled object reads remain zero in tested loops; unchanged persistence writes zero.
- Automatic Purify remains disabled; no custom packets or automatic actions added. Installed plugin DLL/production histories untouched. Release body follows the current user-facing changes-only policy.

## 2026-10-26 — PvP Supporter 1.1.0.9 whole-plugin audit

- Release: https://github.com/Roxyz0501/KuzushiBeacon/releases/tag/v1.1.0.9
- Source/tag: 66cb270bfd8164f68fb14e483ad08a431a2441e3.
- ZIP: 206,481 bytes; SHA256 0630FAB28C273FA94E59FA47A9175F43BEF179499388CFEEBE900772DCD06003. Anonymous redownload equals local ZIP and current Release DLL; eight allowed entries, version and internal identity verified. Repository HTTP 200, icon image/png.
- Shared index commit: d6a53de62651f76bbb5c6d719883c9733e227036. Commit-pinned connector and ordinary anonymous main URL both verified at 1.1.0.9; thirteen other entries unchanged (fourteen total).
- Fixed loss of an already collected review segment when recording or the plugin is disabled; finalize once and stop. Invalid required history fields are skipped, and malformed detail data produces a controlled read error. Stop/job changes/PvP exit now remove the LB request observer and clear its diagnostic state.
- Regression failures reproduced before fixes. Final checks: 394 managed, 90 host, 2,791 Ledger and 487 headless production UI frames; Release build zero warnings/errors. See VALIDATION.md for exact scope and limits.
- Automatic Purify remains disabled. No custom packets or automatic game actions added. In-game native/server behavior, live rendering and performance remain unverified; installed DLL and production histories untouched.

## 2026-10-25 — PvP Supporter 1.1.0.8

- Release: https://github.com/Roxyz0501/KuzushiBeacon/releases/tag/v1.1.0.8
- Source/tag: a5fc156f817422aa1b900ef35d69048bb17b2fbf.
- ZIP: 206,050 bytes; SHA256 4C801D32D144EEC63E3D1DB6F0DE10A8623F12787D54BCE32A61268841FAED8A. Anonymous redownload equals local ZIP and current Release DLL; eight allowed entries, version and internal identity verified. Repository HTTP 200, icon image/png.
- Shared index commit: 3a573411c84831817c8c939ae6df3d9c6f466215. Pinned connector verifies 1.1.0.8; thirteen other entries unchanged. First ordinary anonymous main URL response cached 1.1.0.7; CDN propagation is separate from committed registration.
- Explicit LB commands now report specific prerequisite/selection reasons and observed control effects/casting/animation lock/native status codes on rejected execution. Unknown outcomes are not labeled confirmed failures; observation expires after three seconds without any retry. MESSAGE and exception log throttling preserved independently from inputs.
- User requested automatic debuff removal off: removed Purify execution/continuation/UI and sanitize legacy enabled flag false. No custom packets/native-field writes or automatic game actions added.
- Whole-plugin recheck additionally fixed ordinary AoE victim counts ignoring Guard/invulnerability exclusion flags. 394 managed, 78 host, 2,789 Ledger checks and 487 headless UI frames; zero-warning/error Release. See VALIDATION.md for scope and limits. In-game native/server behavior remains unverified; installed DLL untouched.

## 2026-10-23 — PvP Supporter 1.1.0.7

- Release: https://github.com/Roxyz0501/KuzushiBeacon/releases/tag/v1.1.0.7
- Source/tag: 53ca3b22d478c9e90d5d7916f1a470d594606da7.
- ZIP: 201,773 bytes; SHA256 B27BB5EB1BA52125D805C795D1E425802775AC91C5D42DCE3D82EE7DC12D0F9E. Anonymous public download equals local package and current Release DLL; eight allowed entries and version/identity verified. Repository HTTP 200; icon image/png.
- Shared index commit: 8af34d5b9608dd3a246a46998d58bb675c085ded. Connector commit-pinned content and ordinary anonymous main URL verified at 1.1.0.7; all twelve other entries unchanged.
- Purify-before-LB option: explicit command only, native availability checks and UseAction(None), bounded two-second removal/animation wait, fresh candidate validation and one LB continuation. Repeated presses share the wait without resetting its deadline. No Purify retry loop/custom packets. Current official removability includes Miracle of Nature; bind blocks Zantetsuken.
- Existing observed enemy target count gains independently configurable overhead/HUD display, color, text size and height. No extra actor scan.
- 487 managed checks, 68 host lifecycle checks, 487 headless UI frames and zero-warning/error Release build. Seven new-string locales/font coverage verified. No installed DLL replacement; native in-match actions remain unverified.
- Enemy LB-ready highlight remains unimplemented: no validated enemy-ID/gauge data source found. No guessed status or inert toggle published. Scope and remaining investigation disclosed in README/release notes.

## 2026-10-22 — PvP Supporter 1.1.0.6 persistence audit

- Release: https://github.com/Roxyz0501/KuzushiBeacon/releases/tag/v1.1.0.6
- Source/tag: e726536d418989e2dc292fbab77fbb2e4c822722.
- ZIP: 198,108 bytes; SHA256 E10B5081715AB47B8514E945A6E3D9C3CEF231E0BF362165C790776F9E5DFF45. Anonymous redownload equals local package and current Release DLL; eight entries, version and identity verified. Repository HTTP 200, icon image/png.
- Shared index commit: bee76088d2f66e6408458dc65aae6343707e0886. Commit-pinned connector verifies 1.1.0.6; twelve other entries unchanged. Ordinary anonymous main URL initially cached 1.1.0.5 (CDN propagation).
- 367 managed checks, 68 host checks, 2,789 Ledger checks and 487 headless production UI frames. Zero-warning/error Release build. Canonical HistoryFiles template byte-identical (SHA256 5BD56A3F0CD79F58CD673282C353E44782F4B4522AD93D46910CEE81A4DCDC8E).
- Settings 60-second changed-only saves, three valid backups/recovery, logout/dispose flush. UTC date-partitioned per-match histories with old-format reads/idempotent review migration, paged all-date access, cached storage tab, bounded failure retries and background-task shutdown join.
- Synthetic probes only: settings five successful commits / 65 payload bytes; two review records / 112 bytes; idle/reverted writes zero. Physical SSD/OS I/O and live-game behavior unverified. No production-data migration or installed DLL replacement.
- Details: PERSISTENCE_AUDIT_2026-10-22.md. Parent shared specs/templates unchanged.

## 2026-10-21 — PvP Supporter 1.1.0.5 explicit presses

- Release: https://github.com/Roxyz0501/KuzushiBeacon/releases/tag/v1.1.0.5
- Source/tag: 86c52d7f6ee39992d4b37d6f08c91c37ec0ff687.
- ZIP: 183,277 bytes; SHA256 A24FBE927A089F64AF1DC54379372D0B018F640A57290206C26E7E290791169C. Anonymous download matches; eight entries/version/internal identity verified; repository HTTP 200.
- Shared index commit: 3b44cb5af1da34a7269cd777e6a758d5e054369a. Connector and ordinary anonymous main URL both verified at 1.1.0.5; other entries unchanged.
- Explicit user instruction supersedes former request-lock policy: every eligible explicit press selects afresh and invokes normal UseAction(None) once. Removed time/staleness throttles, pending filter and readiness pre-rejection. Candidate conditions and error-text throttle remain. No automatic retries or custom packets.
- 343 managed checks, 62 real-host checks and zero-warning/error Release build. Real command burst dispatch verified; native in-game execution unverified. Installed files untouched.

## 2026-10-19 — PvP Supporter 1.1.0.4 request recovery

- Release: https://github.com/Roxyz0501/KuzushiBeacon/releases/tag/v1.1.0.4
- Source/tag: 88249fa08789de3a6a5a524fa8466f1345b19f53.
- ZIP: 183,446 bytes; SHA256 D99EB94D1F128583D02810E9490D28F00047E7DEE2DB6AFBBA601BED0AEC0604. Anonymous redownload matches; eight entries/version/internal identity verified; repository HTTP 200.
- Shared index commit: d37f8f59030bd01f3652e36182512e264af0389f. Connector and ordinary anonymous main URL return 1.1.0.4; ten other entries unchanged.
- Fixed indefinite pending latch after cancelled/failed LB. Only own LB queue counts. Unsent queue cancellation uses one-second backoff; unknown result recovery requires a new explicit press after at least three seconds, full gauge and idle client, followed by normal eligibility validation. Timeout is not proof of server rejection.
- 320 managed regression checks and 59 real-host lifecycle checks pass; Release build zero warnings/errors. Hotbar mode retained; no automatic retries, custom packets or installed-file overwrite. Live PvP execution remains unverified.

## 2026-10-19 — PvP Supporter 1.1.0.3 hierarchy and styles

- Release: https://github.com/Roxyz0501/KuzushiBeacon/releases/tag/v1.1.0.3
- Source/tag: fd1a5e76bcdad238e1b4919ba8dd22862f93cbf6.
- ZIP: 182,879 bytes; SHA256 BE007CBC0BF2E873988459EDEDB46A7C76D72B3EEC40BBF4B46A6D2C14DAC333. Anonymous redownload matches, eight entries/version/internal identity verified. Public repository HTTP 200.
- Shared index commit: d3d0d7894d1fab226920047622a6ed25b290453d. Connector, anonymous pinned URL AND ordinary main URL return 1.1.0.3; ten other entries unchanged.
- Feature hierarchy in Samurai and other sidebar categories; timer/best-target styles; cached common exclusions; duplicate acquisition alerts merged across profiles; shared-job full LB alert; picker-only color editing with read-only RGB. Standard common top tabs unchanged.
- 307 managed checks, 59 real-host checks and 473 headless UI frames pass. Live PvP drawing/actions/audio unverified; no unpublished installed-file overwrite.

## 2026-10-19 — PvP Supporter 1.1.0.2 settings audit

- Release: https://github.com/Roxyz0501/KuzushiBeacon/releases/tag/v1.1.0.2
- Source/tag: 9072555298b787db4050e444d3f90c53ef4749ef.
- ZIP: 177,821 bytes; SHA256 B1C3B1F14BD22C913548ABC90A45459E83AFD9BB44F117DD6CF36B4DC8E8E4D4. Anonymous redownload matches, eight allowed entries and version/internal identity verified; repository HTTP 200 and icon image/png.
- Shared index commit: 0ef6cc7e021ab481c408f709721a3dd23e3838af. Connector and anonymous commit-pinned index return 1.1.0.2; ten other entries unchanged. Ordinary main URL initially caches 1.1.0.1.
- SETTING_AUDIT.md records all 81 support switches, shared values, legacy displays and integrated Ledger consumers. Fixed active-profile edits, independent tracking/status collection, review visibility/export, request state, HUD text size and shared sampling. Conditional details and bilingual tooltips added; standard common top tabs unchanged.
- 300 managed checks, 56 real-host checks, 2,781 Ledger checks and 477 headless UI frames pass. Actual ImGui input verifies active-profile changes and conditional details. No live-game validation or unpublished installed-file overwrite.

## 2026-10-19 — PvP Supporter 1.1.0.1

- Release: https://github.com/Roxyz0501/KuzushiBeacon/releases/tag/v1.1.0.1
- Source/tag: 45cdcc539bbf58af1402ec8083e474576048a43b.
- ZIP: 164,898 bytes; SHA256 446AA2B51E9448579E4E84227C848C22B6F63242C591D1E99DA6877AEE8BE025. Anonymous redownload matches; eight allowed entries and 1.1.0.1/InternalName verified. Public repository HTTP 200.
- Shared index commit: a1c45325a40baa090ba2efff1393f1aae27eac85. Connector verifies 1.1.0.1; all ten other entries unchanged. Ordinary raw URL initially cached 1.1.0.0.
- Top common tabs preserved unchanged; sidebar only inside PvP Supporter, Job settings → Samurai, command copy page, command behavior settings, clearer labels without feature numbering. Enemy target range capped at melee/tank 3m or ranged/healer 20m; ally cap 20m, including saved options and fixed/explicit commands.
- 205 managed checks, 48 real-host lifecycle checks, 84 headless production UI frames pass. No live-game or OS clipboard validation; no unpublished installed-file overwrite.

## 2026-10-19 — PvP Supporter 1.1.0.0 expansion + Ledger integration

- Release: https://github.com/Roxyz0501/KuzushiBeacon/releases/tag/v1.1.0.0
- Source/tag commit: 5ae977749d45366f0274427363dc1f5ff3a2425f.
- Public ZIP: https://github.com/Roxyz0501/KuzushiBeacon/releases/download/v1.1.0.0/KuzushiBeacon-1.1.0.0.zip
- ZIP: 163,106 bytes; SHA-256 8BB00FB70FBF77534011D24D9E0E66A49E97C4CE06282C8F4529EF99E1874BA6. Anonymous redownload matched. Eight-entry allowlist and version/internal identity verified; repository HTTP 200, icon image/png.
- Shared index commit: 50ff9f6eb24a3427ee21e4c0d59f29375af6223e. Connector, anonymous pinned index and ordinary main/repo.json all returned 1.1.0.0; other ten entries unchanged.
- Added fixed/job-based targeting, nearest/ally/assist commands, Guard/known-immunity filters, individually configurable assistance, category tabs, audio controls, bounded anonymous review and integrated optional PvP Ledger. Standard common tabs unchanged. InternalName and old aliases/settings preserved.
- Validation: 206 managed checks, 48 real-host lifecycle checks, 2,781 integrated Ledger checks, 44 headless production UI frames, four regional font glyph checks; build zero warnings/errors. No live-game validation, real webhook test or unpublished installed-file overwrite.
- New assistance UI: Japanese/English, English fallback for other selections. Existing/ledger UI remains seven-language. Spatial predictions and observed statuses are bounded estimates. Native game behavior/performance remains unverified.

# Publication state

## 2026-10-19 — PvP Supporter 1.0.0.7 (formerly Kuzushi Beacon)

- Release: https://github.com/Roxyz0501/KuzushiBeacon/releases/tag/v1.0.0.7
- ZIP: https://github.com/Roxyz0501/KuzushiBeacon/releases/download/v1.0.0.7/KuzushiBeacon-1.0.0.7.zip
- Source/tag: affd2bf019d00af01a542e2ef0e0ee8a57bd8e6f. ZIP: 68,469 bytes; SHA-256 92DDA1416B5FBDA1C7896E331D7A65F4DA637A3B846506136F6E09617B6F7518. Anonymous hash and six-entry manifest verified, display name PvP Supporter and InternalName KuzushiBeacon retained. Repository HTTP 200; icon image/png.
- Shared index: 85ada506c9c942c9ef45e95598a6f4573a71f20f. Connector and anonymous commit-pinned URL verified; other ten entries unchanged. Normal main URL initially cached old name/1.0.0.6.
- Added /pvpsupporter settings alias and /pvplowhp enemy-player targeting by minimum absolute current HP, user-selected default 3m (configurable 1-50m). Explicit bounded scan, no attacks or extra idle polling. Old commands/config/repository/package identity preserved.
- Added request latch until observed LB consumption (including accepted/queued/sequence-change/ambiguous requests), 1s confirmed-rejection backoff and shared 3s chat/log limiter. Pending observer reads gauge only; does not resend requests. Canceled accepted request with no depletion remains latched until territory/logout/reload.
- Count foreground rendering with backing, independent color/size/height/Y-offset and settings-only overhead preview. PvP fullness compares one personal bar. Exact cause of the user's invisible number remains unconfirmed in game.
- 102 managed + 38 host checks pass, Release zero warnings/errors; 711 source-string characters verified in four regional host font faces. Native targeting/requests/gauge and game rendering remain unverified. No unpublished installed files were overwritten.


## 2026-10-19 — Kuzushi Beacon 1.0.0.6 normal hotbar execution mode

- Release: https://github.com/Roxyz0501/KuzushiBeacon/releases/tag/v1.0.0.6
- ZIP: https://github.com/Roxyz0501/KuzushiBeacon/releases/download/v1.0.0.6/KuzushiBeacon-1.0.0.6.zip
- Source/tag: be162fc275ac55a70ac681bc6970f0ebded3fe9c. ZIP: 62,712 bytes; SHA-256 3B77ACE9E8E601D6421F97E208F507D78F0BDA4F1929B5803D8C5EF021B2185F. Anonymous hash and six-entry manifest verified; repository HTTP 200 and icon image/png.
- Shared index: 4b201a1d50671dbdd10d6c6a074252861b9f7a13. Connector and anonymous commit-pinned URL verified; other ten entries unchanged.
- Uses UseActionMode.None, documented upstream as normal hotbar execution, instead of Macro. Existing preflight and target selection remain. No custom retries/packets; client standard queue handling permitted.
- 85 managed + 34 host checks pass. Native hotbar parity remains unverified in game. Installed files not overwritten locally.


## 2026-10-19 — Kuzushi Beacon 1.0.0.5 overhead maximum count

- Release: https://github.com/Roxyz0501/KuzushiBeacon/releases/tag/v1.0.0.5
- ZIP: https://github.com/Roxyz0501/KuzushiBeacon/releases/download/v1.0.0.5/KuzushiBeacon-1.0.0.5.zip
- Source/tag: 8dc34b2ccde9537439459e0b7d8bf36a6fd331dc. ZIP: 62,712 bytes; SHA-256 3D668FEB509A2BB7620E2847B78399EE82583B2DC739C87ED413BB231E186980. Anonymous download matches; six entries and manifest verified; repository HTTP 200 and icon image/png.
- Shared index: ee77a8e672ada2a803638e2a3aed6a0989c1a2a6. Connector and anonymous commit-pinned URL verified; other ten entries unchanged. Normal main URL initially cached 1.0.0.4.
- Display own maximum Kuzushi coverage above player only with full PvP LB and reachable own-marked targets. Count includes center; individual visibility toggle defaults on; marker color/height shared. No action execution on display path. Reuses bounded tracker scan; calculation only at scan interval, gauge/expiry rechecked at draw.
- 85 managed + 34 host tests pass; Release zero warnings/errors. Native gauge behavior, live head placement and actual hit count remain unverified. Installed files not overwritten locally.


## 2026-10-19 — Kuzushi Beacon 1.0.0.4 explicit Zantetsuken command

- Release: https://github.com/Roxyz0501/KuzushiBeacon/releases/tag/v1.0.0.4
- ZIP: https://github.com/Roxyz0501/KuzushiBeacon/releases/download/v1.0.0.4/KuzushiBeacon-1.0.0.4.zip
- Source/tag: 478d1b417e8dc30894fa5eccb65a0f64b488bb3f. ZIP: 61,301 bytes; SHA-256 41882F742B1D69CE6BB44F1CA94D710A3621411939E68F950658E51BA2C58807. Anonymous download matches; six entries/manifest verified. Repository HTTP 200; icon image/png.
- Shared index: 585e4eba2caa6e810deaa0e28073d83919ce5874; connector and anonymous commit-pinned index verified; other ten entries unchanged. Normal raw main URL initially cached 1.0.0.3.
- /kuzushizantetsuken freshly ranks own-Kuzushi targets by target-centered 5m coverage, chooses a usable target, sets target and invokes normal client UseAction once in Macro mode. Explicit commands only, PvP/live SAM gate, 250ms duplicate suppression, no retries or queued action. Coverage is a center-distance estimate, not guaranteed server hits.
- 74 managed + 34 host checks pass; Release zero warnings/errors. 667 source-string characters covered in four regional host font faces. Native action execution and live macro acceptance remain unverified.
- Corrected project and workspace instructions at user request: do not send improper packets, not a blanket prohibition on targeting/actions. No custom packet generation/transmission, hooks or cooldown/resource writes were added. Installed plugin files were not replaced locally.


## 2026-10-18 — Kuzushi Beacon 1.0.0.3 monitoring recovery fix

- Release: https://github.com/Roxyz0501/KuzushiBeacon/releases/tag/v1.0.0.3
- ZIP: https://github.com/Roxyz0501/KuzushiBeacon/releases/download/v1.0.0.3/KuzushiBeacon-1.0.0.3.zip
- Source/tag: 7634ddd9f972642daa8c0018c574b8c44f6950a1. ZIP: 57,295 bytes; SHA-256 2F8331C19C18B5F96628B17A3D3C62B5F2B379008E637E08A8C085374924A323. Anonymous download hash matches; six entries and manifest 1.0.0.3 verified. Public repository HTTP 200 and icon image/png.
- Shared index: a01264b1201e2b001a923ca1825b7a8567a20d29. Connector and anonymous commit-pinned index verified; other ten entries unchanged. Normal raw main URL initially cached 1.0.0.2.
- Confirmed/reproduced defect: temporary LocalPlayer absence prevented subscription or permanently stopped it. PvP lifecycle and player/job scan eligibility are now separate, allowing recovery without another event. No enemy/status reads while unavailable or on another job; no update/draw subscriptions outside PvP.
- 64 managed + 31 real-Plugin host checks pass; Release build zero warnings/errors. Old implementation failed the new entry-with-missing-player test. Live detection and attribution of the exact reported in-game failure remain unverified.
- No packet generation/transmission/modification, network hooks or game writes/actions. Installed files were not changed locally; public release and shared index are updated.


## 2026-10-18 — 1.0.0.2 diagnostic release published

- Version 1.0.0.2 adds detection/source/duration/render diagnostics. No confirmed detection fix is claimed.
- Original target matching retained; no unverified Hostile gate.
- Installed plugin files have not been changed. Publish the release ZIP and shared repository index before considering distribution complete.
- Public release: https://github.com/Roxyz0501/KuzushiBeacon/releases/tag/v1.0.0.2
- Public ZIP: https://github.com/Roxyz0501/KuzushiBeacon/releases/download/v1.0.0.2/KuzushiBeacon-1.0.0.2.zip
- Source/tag commit: a9154483e6c3bf29eaa8a724bd9f9860a9171eaf.
- ZIP: 57,301 bytes; SHA-256 5F5425577230453A76E4308DF16B314025CB99EF34834DC865A2721DB7D3CC9A. Anonymous download hash matches; public repository and PNG icon return HTTP 200.
- Shared index commit: 3033056a370038f7c85e5503092fa6101fc2695e. Connector confirms version/URLs and all other ten entries unchanged. Main raw URL initially returned stale CDN content.
- Validation: Release build zero warnings/errors; existing 64 managed and 25 host checks pass. Live detection remains unverified.
- GitHub CLI authentication succeeds with network access; earlier sandbox-only authentication failure did not mean the credential had expired.



## 2026-10-18 — Kuzushi Beacon 1.0.0.1 installation fix

- Release: https://github.com/Roxyz0501/KuzushiBeacon/releases/tag/v1.0.0.1
- ZIP: https://github.com/Roxyz0501/KuzushiBeacon/releases/download/v1.0.0.1/KuzushiBeacon-1.0.0.1.zip
- Source/tag commit: `04c8f20a54ebbde45a98159d08e3ebc59adfe773`.
- ZIP: 56,332 bytes; SHA-256 `F91995785FA1B9F05489EF60784A53A74DF0688924F32955E526A6559C2FA43B`.
- User log confirmed 1.0.0.0 constructor failure: ObjectTable.LocalPlayer was accessed from the installer worker, producing Not on main thread. Now dispatches reconciliation through IFramework.RunOnFrameworkThread; inactive gates skip ObjectTable entirely. Queued work respects disposal and observes failures. No packet/game-action behavior was added.
- Clean Release: zero warnings/errors. 25 new host lifecycle checks invoke the actual Plugin constructor on a worker with thread-enforcing service doubles; 64 prior checks also pass.
- Anonymous repository, PNG icon and release ZIP HTTP 200; downloaded hash matches. Six allowlisted package entries and manifest version/URLs verified. Game installation/overlay acceptance is still unverified; restart clears failed 1.0.0.0 callbacks before update/reinstall.
- Shared index commit: `92319fdad0225f03098d10660decc3ec1470724d`. Connector and anonymous commit-pinned URL verified version 1.0.0.1, preserving all other entries. Normal main URL may lag due to CDN caching.


## 2026-10-18 — Kuzushi Beacon 1.0.0.0 public preview

- Published at the user's explicit request. Initial classification: new standalone plugin; author Roxyz0501; Apache-2.0; Dalamud API 15.
- Repository: https://github.com/Roxyz0501/KuzushiBeacon
- Release: https://github.com/Roxyz0501/KuzushiBeacon/releases/tag/v1.0.0.0
- ZIP: https://github.com/Roxyz0501/KuzushiBeacon/releases/download/v1.0.0.0/KuzushiBeacon-1.0.0.0.zip
- Source/tag commit: `d2300e54bfaa06c5209ebcd669b7218000a3b5d5`.
- ZIP: 55,209 bytes; SHA-256 `13E8F6647A70CE23E3CA56FAD0DF8C795DC733866575C55B9EDD1D59A7914A7B`.
- Local line and overhead marker for the player's own Kuzushi. Independent visibility/colors/alpha, line width, marker size/height, distance and scan interval. No packet/network hooks, game writes or action/target/marker execution. Event-driven suspension outside PvP/on other jobs; default 100 ms scan interval.
- Clean Release zero warnings/errors; 64 managed checks; seven languages, 196 strings, 580 required font codepoints verified. Original 512x512 icon and byte-identical shared tabs. Six allowlisted release entries; author/version/RepoUrl/IconUrl retained.
- Anonymous repository, PNG icon and ZIP HTTP 200; public ZIP hash matched. Native game overlay placement, real status-source behavior and game performance remain unverified and are disclosed in the public preview.
- Shared index registration: `a553a904e21e0fb1475df8f0c2e0754d9cbd0bb8`. Connector and anonymous commit-pinned index verified 10 entries, preserving all 9 existing entries. Normal main URL initially returned a cached 9-entry index.
- Source/icon/index/ledger writes used the connected GitHub integration. CLI used for unsupported repository creation, Release/asset publishing and local Git-object synchronization.
