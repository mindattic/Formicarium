---
codex: 1
project: Formicarium
code: FOR
layer: stories
status: living
updated: 2026-10-12
---
<!-- GENERATED from MindAttic.Tickets/data/Tickets.db by `tickets db render`. Do not edit: this file is rewritten from the database; change stories and tickets with the tickets CLI. -->

# Formicarium — User Stories
> ✅ done (shipped & tested) · 🟡 partial · ⬜ planned. Every ✅ cites the test.

## Priority backlog
_Nothing recorded yet._

## Tickets
> Permanent log of every change and fix — this repo's ticket system. Rows are append-only: never
> delete or reword one; only move its Status (open → closed / wont-do) and fill in Ref. Status is
> a word, not a glyph, so tickets don't count toward the story index. Keep this section last.

| ID | Date | Type | Status | Summary | Ref |
|---|---|---|---|---|---|
| FOR-T1 | 2026-10-12 | docs | closed | Start the permanent ticket log in USER_STORIES.md | — |
| FOR-T2 | 2026-10-14 | chore | closed | NUnit tests for SafetyWatchdog (firmware/Formicarium.Controller/Core/Control/SafetyWatchdog.cs, add to firmware/Formicarium.Controller.Tests which currently uses xUnit): Evaluate sets each *Unusable bit for a bad, stale (older than MaxReadingAgeSeconds) or out-of-plausible-range reading per sensor; NestOverTemp fires when EITHER usable nest probe exceeds NestOverTempCutoutC but not when the over-limit probe is itself unusable (e.g. DS18B20 85.0 C default above TempPlausibleMaxC); RefillCutoff/WaterSupplyEmpty/SubstrateOverWet/SubstrateDry mirror the HydrationController flags; NoValidReadingSinceBoot only when hasSeenAnyValidReading is false; Has() bit test; AnyReadingValid true if any one of six readings is valid - currently only exercised indirectly through ControlLoop, and it is the cross-sensor heater kill switch | firmware/Formicarium.Controller.Tests/SafetyWatchdogTests.cs |
| FOR-T3 | 2026-10-14 | chore | closed | NUnit tests for firmware sensing primitives Reading and LocalTime (Core/Sensing/Reading.cs, Core/Sensing/IClock.cs): default(Reading) and Reading.Bad are not usable; IsUsable boundaries - age exactly maxAgeSeconds is usable, one tick older is not, value exactly at plausibleMin/plausibleMax is usable, just outside is not; AgeSeconds with a future TakenUtc; LocalTime.FromUtc and DayNumber with the default -300 offset rolling a 03:00 UTC timestamp back to the previous local day, positive offsets, and DayNumber(1970-01-01) = 0 - these gate every controller decision and the daily colour rotation key used for later analysis | 5db42fb |
| FOR-T4 | 2026-10-14 | chore | wont-do | NUnit tests for dashboard TelemetryStore.RecordAsync (dashboard/Formicarium.Dashboard/Services/TelemetryStore.cs; no dashboard test project exists yet, create one using EF Core SQLite in-memory via IDbContextFactory): first sample records 0 crossings; subsequent samples record cumulative deltas per riser; a decreasing cumulative (controller reset) records the new cumulative not a negative delta; Ok=false readings persist as null; re-recording the same TimestampUnixMs replaces Sample and RiserSample rows instead of failing; short RiserRatesPerMinute/RiserChannel/RiserBrightness arrays fall back to 0; a DB exception is logged and swallowed and does not advance the previous-cumulative baseline - these deltas are the experiment's raw data | portfolio reset: audit-generated dashboard test backfill, outside the first-column milestone |
| FOR-T5 | 2026-10-14 | chore | wont-do | NUnit tests for dashboard TelemetryStore queries (Services/TelemetryStore.cs): GetTrendAsync filters to the window, orders by Ts, returns all points when count <= maxPoints and otherwise exactly maxPoints evenly sampled keeping the first and the true last point; GetChannelTotalsAsync sums crossings per channel and counts DISTINCT (day, riser) pairs per channel, ordered by channel; GetRiserTotalsAsync groups by (riser, channel) ordered by riser then channel - these feed the headline colour-vs-position result of the experiment | portfolio reset: audit-generated dashboard test backfill, outside the first-column milestone |
| FOR-T6 | 2026-10-14 | chore | wont-do | NUnit tests for dashboard BuildProgressStore (Services/BuildProgressStore.cs) against an EF Core SQLite in-memory context factory: SetAsync(step, true) adds once and is idempotent (CompletedAt not overwritten on repeat), SetAsync(step, false) removes and is a no-op when absent, CompletedAsync returns the exact set, ClearAsync empties everything, concurrent SetAsync calls do not throw duplicate-key errors - the shared build checklist must stay consistent across devices | portfolio reset: audit-generated dashboard test backfill, outside the first-column milestone |
| FOR-T7 | 2026-10-14 | chore | open | NUnit tests for dashboard Models/DeviceState.cs helpers and firmware contract parity: FaultText.Describe returns nothing for 0, one entry per set bit in the declared priority order with correct Critical flags, ignores unknown high bits; dashboard Faults enum values equal firmware Formicarium.Core.Control.Faults by name and value (link or reflect over the Core source); Channels.Name/Css for 0-2 and the ? fallback; DeviceState.Timestamp converts TimestampUnixMs - a silent fault-bit drift between firmware and dashboard would mislabel safety alarms | — |
| FOR-T8 | 2026-10-14 | chore | wont-do | NUnit tests for dashboard BuildSequence (Models/BuildSequence.cs): step numbers across all phases are 1..StepCount contiguous and unique in phase order, StepCount equals the total step count, no phase is empty and no step has blank Text - the checklist progress count and BuildProgressStore keys depend on stable numbering | portfolio reset: audit-generated dashboard test backfill, outside the first-column milestone |
| FOR-T9 | 2026-10-14 | chore | wont-do | NUnit tests for dashboard HttpFormicariumClient (Services/HttpFormicariumClient.cs) using a stub HttpMessageHandler: GetStateAsync deserialises PascalCase and camelCase JSON from /api/state, returns null on non-success (e.g. 503) and on HttpRequestException/TaskCanceledException; RequestFeedAsync returns true only when the body contains ok:true (case-insensitive) and false on refusal or exception; SetLightingModeAsync, SetServiceModeAsync and AcknowledgeHydrationAsync POST the right paths/query strings (mode int, enabled=1/0) and swallow failures - the dashboard must treat an unreachable controller as no data, never throw | portfolio reset: audit-generated dashboard test backfill, outside the first-column milestone |
| FOR-T10 | 2026-10-14 | chore | wont-do | NUnit tests for dashboard ColonyMonitor (Services/ColonyMonitor.cs) with a fake IFormicariumClient and a TelemetryStore on SQLite in-memory: a successful poll sets Latest, LastContact and clears Unreachable and raises Updated; a null poll or thrown exception sets Unreachable but keeps the previous Latest; RecordAsync is throttled to once per 30 s; the loop exits cleanly on cancellation - this is the single poller protecting the ESP32 from overload and the source of what the UI shows | portfolio reset: audit-generated dashboard test backfill, outside the first-column milestone |
| FOR-T11 | 2026-10-14 | chore | wont-do | NUnit tests for dashboard simulator FakeFormicariumClient and ColonySimulator (Services/FakeFormicariumClient.cs, Services/ColonySimulator.cs): Map copies every firmware Core DeviceState field to the dashboard DeviceState (reflection-based name parity check so a new field cannot be missed); reservoir stays within 0..capacity and soil/humidity clamp to 0-100 over long Steps; SimulateSensorFailure/SimulateStuckDryProbe/SimulateSupplyEmpty/SimulateStuckFloatSwitch produce the intended snapshot effects (bad readings, dry soil, no refill gain, ReservoirFull stuck); traffic counts are monotonic and rates non-negative; the fixed seed makes runs deterministic; RequestFeed/SetServiceMode/SetLightingMode route into the real ControlLoop - the simulator is the only way to exercise the dashboard without hardware | portfolio reset: audit-generated dashboard test backfill, outside the first-column milestone |
| FOR-T12 | 2026-10-15 | chore | closed | Remove duplicate command copies (/quickload, /quicksave) now centralized at the user level (~/.claude/commands) | M.FLOW-T14 |
| FOR-T13 | 2026-10-16 | chore | closed | install.ps1 adds this repo's 9 .prose/commands stubs for the shared global commands, so any LLM client finds them | mindattic-agent-standard/install.ps1 run 2026-10-16 |
| FOR-T14 | 2026-10-16 | chore | closed | Tests run on NUnit (the MindAttic-wide rule) instead of xUnit: same tests, same count, each test class getting a fresh instance per test as before | 0c8bfec (89 tests, NUnit) |
| FOR-T15 | 2026-10-16 | chore | closed | Bug hunt: run an exhaustive /bughunt over the whole repo and fix every real bug found (each fix under its own fix ticket), then hunt again; close this only when a full pass finds nothing | children done |
| FOR-T16 | 2026-10-16 | chore | wont-do | Run the full unit test suite and fix every failure (each under its own fix ticket) until it passes; put the passing run in --ref. No test project: close this wont-do saying so | portfolio reset: generic test-sweep loop; tests run only on owner request |
| FOR-T17 | 2026-10-16 | chore | wont-do | Clean up code and docs: remove dead code, stale comments and outdated or duplicated docs, and simplify where behaviour doesn't change (/simplify); tests stay green | portfolio reset: generic cleanup sweep, not milestone work |
| FOR-T18 | 2026-10-16 | docs | closed | Bring README.md up to date with the code as it is now (what it is, setup, usage, commands, current state), following codex-standard/README-STYLE.md; README.htm regenerated if the repo has one | MAT-T360 done by FOR-T64 (README is a wiki pointer; content in docs/overview.md) |
| FOR-T19 | 2026-10-19 | chore | wont-do | Convert tracked source files to LF line endings via .gitattributes, per HOUSE-LAW-13 (low priority) | — |
| FOR-T20 | 2026-10-20 | docs | closed | Publish Formicarium docs to GitHub Pages via the shared Agency DocFX pipeline: run adopt-docs-site.ps1 (README.md as home page, docs/*.md as articles, API reference only where the code builds in CI), enable Pages with build_type=workflow, set the repo homepage URL, retire tools/build-readme.ps1 and README.htm, confirm the docs Actions run is green and https://mindattic.github.io/Formicarium/ returns 200. Depends on MAT-T8. | — |
| FOR-T21 | 2026-10-22 | docs | closed | Update USER_STORIES.md | — |
| FOR-T22 | 2026-10-24 | docs | closed | Update USER_STORIES.md | — |
| FOR-T23 | 2026-10-31 | feature | closed | LAMP: move Formicarium Dashboard's app-level settings and keys to MindAttic.Vault.Desktop (manifest, LoadOrSeed, shared named keys, cog opens Vault) | 979ab16 LampSettingsTests (8/8) + controller suite 89/89 |
| FOR-T24 | 2026-10-31 | docs | closed | Update USER_STORIES.md | — |
| FOR-T25 | 2026-11-02 | docs | closed | Adopt MindAttic.Agency docs-site pipeline, publish README to GitHub Pages (HOUSE-LAW-14) | — |
| FOR-T26 | 2026-11-02 | fix | closed | Bughunt sweep, two passes: find and fix real bugs across tracked source (user request 2026-11-02) | — |
| FOR-T27 | 2026-11-02 | fix | closed | Fix the open items the 2026-11-02 bughunt left for decision (soil moisture small-overshoot clamp, document feed-without-clock behaviour) | — |
| FOR-T28 | 2026-11-10 | chore | closed | Crash recovery: commit the command-catalog sync (.agent/commands/*.md) and regenerated docs/USER_STORIES.md left uncommitted by the session crash | — |
| FOR-T29 | 2026-11-10 | chore | closed | Adopt the shared docs-site pipeline: turn on GitHub Pages | — |
| FOR-T30 | 2026-11-17 | docs | closed | Update USER_STORIES.md | — |
| FOR-T31 | 2026-11-17 | chore | closed | Azure SQL migration: connection resiliency and Entra auth so the dashboard runs against the Azure SQL free-offer database | — |
| FOR-T32 | 2026-11-18 | chore | closed | Development defaults point at Azure SQL (sql-mindattic-f65744) instead of LocalDB, so no local SQL Server is needed to develop | — |
| FOR-T33 | 2026-11-18 | docs | closed | Update USER_STORIES.md | — |
| FOR-T34 | 2026-11-22 | docs | closed | 2026-11-22 morning | — |
| FOR-T35 | 2026-11-24 | fix | wont-do | Hunt the whole repo for real bugs with no time limit and fix every confirmed one | portfolio reset: generic bughunt sweep; defects found during the hardware build are filed as fix tasks |
| FOR-T36 | 2026-11-25 | feature | wont-do | Move Formicarium (pilot: smallest app, proves the whole path) off Azure to the Hetzner server | portfolio reset: Azure decommissioned 2026-11-26, Hetzner hosting out of scope; dashboard runs locally |
| FOR-T37 | 2026-11-25 | chore | wont-do | Move Formicarium to Hetzner SQL with the DB move script, verify, and repoint Formicarium's connection strings (Vault + server env file) | portfolio reset: Azure decommissioned 2026-11-26, Hetzner hosting out of scope; dashboard runs locally |
| FOR-T38 | 2026-11-25 | feature | wont-do | Add Formicarium to the reusable deploy workflow and a systemd/Caddy entry, deploy on push to main, verify /health and the main pages; if Formicarium only runs locally, record that and close | portfolio reset: Azure decommissioned 2026-11-26, Hetzner hosting out of scope; dashboard runs locally |
| FOR-T39 | 2026-11-26 | fix | closed | ControlLoop.BuildState publishes the lighting controller's live RiserChannel/RiserBrightness arrays, so the HTTP thread can serialise a half-updated mapping; copy them into the state | de60bee |
| FOR-T40 | 2026-11-26 | feature | closed | Install the dashboard through the shared run menu (MindAttic.Agency deploy-lib run.ps1/run.bat) to R:\MindAttic\Apps\Formicarium | aaf884b |
| FOR-T41 | 2026-11-27 | chore | closed | Portfolio reset (MAT-T324): release charter (docs/RELEASE.md, one milestone), bible, and triage of every open ticket into epic>feature>task for: Formicarium, Hardware.ChiMesh, Hardware.Claudia | Formicarium c9b9e8f, Hardware.ChiMesh b7de50d, Hardware.Claudia 011110d |
| FOR-T42 | 2026-11-27 | feature | open | The local dashboard installs on R:, opens on local SQL Server and labels every firmware fault correctly, before any real controller talks to it | — |
| FOR-T43 | 2026-11-27 | feature | open | The dashboard installs and runs through the shared run menu to R:\MindAttic\Apps, with its database settings resolved from Vault and defaulting to local SQL | — |
| FOR-T44 | 2026-11-27 | fix | closed | Default the dashboard database to local SQL Server, with the connection string resolved from Vault settings (no Azure, no connection string in the repo) | 43d26d0 |
| FOR-T45 | 2026-11-27 | feature | open | Dashboard fault labels, channels and state fields stay in lockstep with the firmware Core so safety alarms are never mislabelled | — |
| FOR-T46 | 2026-11-27 | feature | open | One column is built and every subsystem works: parts on hand, subsystems proven on the bench, column assembled | — |
| FOR-T47 | 2026-11-27 | feature | open | The BOM is current and every part, including the AAC nest core, is ordered | — |
| FOR-T48 | 2026-11-27 | docs | open | Re-check every vendor link and price in docs/bom.md (last checked 2026-09-03), mark confirmed vs estimate, and update the planning total in docs/overview.md Cost and parts | — |
| FOR-T49 | 2026-11-27 | chore | open | Owner hands-on: settle the single AAC (Ytong) block source per docs/bom.md, then order the full BOM; record order date and any substitutions in docs/bom.md | — |
| FOR-T50 | 2026-11-27 | feature | open | Firmware is on the ESP32 and every subsystem works on the bench before assembly | — |
| FOR-T51 | 2026-11-27 | chore | open | Owner hands-on with agent help: nanoff flash nanoFramework + the build-firmware.ps1 image, write Wi-Fi with nanoff --updatessid, confirm /api/state answers and the dashboard (simulator off) shows live data | — |
| FOR-T52 | 2026-11-27 | chore | open | Work the Build page breadboard bring-up order (sensors, heater, pumps, fans, break-beams, LED rings) on the bench; file each firmware defect found as its own fix task under this feature | — |
| FOR-T53 | 2026-11-27 | feature | open | The column is built and its electronics and fluids installed | — |
| FOR-T54 | 2026-11-27 | chore | open | Owner hands-on: cut acrylic per the docs/bom.md cut list, carve the Ytong slabs with the expansion port, weld risers and plates (Build page phases 1-2), ticking steps in the Build checklist | — |
| FOR-T55 | 2026-11-27 | chore | open | Owner hands-on: fit the drawer electronics, LED rings, fans, pumps, reservoir and supply jar (Build page phases 3-4), then repeat the subsystem checks in the assembled column | — |
| FOR-T56 | 2026-11-27 | feature | open | The empty column has run two weeks with its telemetry reviewed, and the as-built record matches it | — |
| FOR-T57 | 2026-11-27 | feature | open | The assembled column runs empty for 14 days with the dashboard logging, and the history is reviewed for faults | — |
| FOR-T58 | 2026-11-27 | chore | open | Owner hands-on: run the empty column 14 days on the R: Release dashboard; note heater duty, humidity, reservoir refills and any fault bits | — |
| FOR-T59 | 2026-11-27 | chore | open | Review the 14-day History/Traffic data for unexplained faults, setpoint drift or refill anomalies; file fix tasks for real defects, record the result in docs/RELEASE.md section 6 | — |
| FOR-T60 | 2026-11-27 | feature | open | docs/overview.md, the design record and the BOM say what was built and what changed from the plan | — |
| FOR-T61 | 2026-11-27 | docs | open | Update formicarium-project.md Where things stand and docs/bom.md to the as-built column: substitutions, real costs, lessons from bring-up and assembly | — |
| FOR-T62 | 2026-11-27 | feature | wont-do | MS-51 check #2 (exists) fails: R:\MindAttic\Apps\Formicarium\Release holds the dashboard, opening on local SQL Server | portfolio reset: covered by the milestone's own tasks; the check passes when they are done (steward does not re-propose a declined check ticket) |
| FOR-T63 | 2026-11-29 | feature | closed | Replace the README-rendered GitHub Page with a marketing brochure (.github/brochure.json, shared Agency generator, MAT-T356) | 9e1822f |
| FOR-T64 | 2026-11-29 | chore | closed | README.md becomes the standard short pointer to the repo's MindAttic docs wiki page; its full content moves to docs/overview.md, the wiki front page (MAT-T355) | — |
| FOR-T65 | 2026-11-30 | feature | closed | The hardware-free Core control loop that keeps the colony warm, humid, ventilated, fed and safe, shared by firmware, tests and simulator | built: firmware/Formicarium.Controller/Core |
| FOR-T66 | 2026-11-30 | feature | closed | Heating, ventilation and passive hydration controllers | built: Core/Control |
| FOR-T67 | 2026-11-30 | feature | closed | The nest-bottom probe drives the heating cable with a deadband and minimum dwell so the nest holds 79-83 F | built: Core/Control/HysteresisController.cs, ControlLoop.cs |
| FOR-T68 | 2026-11-30 | feature | closed | The lid fan follows outworld humidity and the nest exhaust follows nest humidity as a mould guard | built: Core/Control/HysteresisController.cs, Config/Setpoints.cs |
| FOR-T69 | 2026-11-30 | feature | closed | The pump refills the 131 mL wicking reservoir from its float switch; nothing pumps into the nest | built: Core/Control/HydrationController.cs |
| FOR-T70 | 2026-11-30 | feature | closed | Fail-safe behaviour proven by tests | built: Core/Control/SafetyWatchdog.cs, FOR-T2, FOR-T3 |
| FOR-T71 | 2026-11-30 | feature | closed | Any nest probe over the limit cuts the heater, bypassing dwell timers | built: Core/Control/SafetyWatchdog.cs, FOR-T2 |
| FOR-T72 | 2026-11-30 | feature | closed | Every output boots off and stays off until a sensor reads; a failure turns outputs off, not hold | built: Core/Control/ControlLoop.cs, FOR-LAW-2/5 |
| FOR-T73 | 2026-11-30 | feature | closed | A failed sensor read is an invalid Reading, never the last value | built: Core/Sensing/Reading.cs, FOR-T3 |
| FOR-T74 | 2026-11-30 | feature | closed | Daily sugar dose and the traffic-tracking riser lighting experiment | built: Core/Control/FeedScheduler.cs, LightingController.cs |
| FOR-T75 | 2026-11-30 | feature | closed | The feed pump doses the outworld dish once a day, never before the clock is set and never twice after a reboot | built: Core/Control/FeedScheduler.cs, FOR-T27 |
| FOR-T76 | 2026-11-30 | feature | closed | Each riser mouth is lit in its own channel at a brightness tracking its traffic, rotating at local midnight with a 22:00-07:00 curfew | built: Core/Control/LightingController.cs, RiserTrafficCounter.cs, FOR-T39 |
| FOR-T77 | 2026-11-30 | feature | closed | The ESP32 firmware image and the local Blazor dashboard that monitors, simulates and guides the build | built: firmware/, dashboard/ |
| FOR-T78 | 2026-11-30 | feature | closed | Deployable nanoFramework image and HTTP API | built: firmware/build-firmware.ps1, Net/ |
| FOR-T79 | 2026-11-30 | feature | closed | build-firmware.ps1 produces the .pe image with no machine-wide install | built: firmware/build-firmware.ps1 |
| FOR-T80 | 2026-11-30 | feature | closed | The controller serves its state, feed, lighting and service-mode endpoints plus a fallback page | built: Net/HttpApiServer.cs, Net/FallbackPage.cs |
| FOR-T81 | 2026-11-30 | feature | closed | Monitoring, simulator and build manual | built: dashboard/Formicarium.Dashboard |
| FOR-T82 | 2026-11-30 | feature | closed | Home shows live readings, outputs and fault bits from the controller | built: Components/Pages/Home.razor, Models/DeviceState.cs |
| FOR-T83 | 2026-11-30 | feature | closed | History and Traffic chart logged telemetry and riser traffic with the channel in force | built: Pages/History.razor, Pages/Traffic.razor |
| FOR-T84 | 2026-11-30 | feature | closed | The Camera page shows the IR ONVIF/RTSP feed | built: Pages/Camera.razor |
| FOR-T85 | 2026-11-30 | feature | closed | The Build page carries the 3D blueprint, drawings, parts and pin tables and a 44-step sequence with stored progress | built: Pages/Build.razor, Shared/Blueprint.razor, BuildChecklist.razor |
| FOR-T86 | 2026-11-30 | feature | closed | Without hardware the dashboard drives the real ControlLoop against a thermal, hydration and foraging model | built: Services/ColonySimulator.cs |
| FOR-T87 | 2026-11-30 | feature | closed | Settings live in MindAttic Vault, and service mode forces outputs off while the column is serviced | built: FOR-T23, Home service-mode switch |
| FOR-T88 | 2026-11-30 | feature | open | The burned-in column receives its colony and keeps it without daily care | — |
| FOR-T89 | 2026-11-30 | feature | open | A colony lives in the column and thrives for thirty days without daily care | — |
| FOR-T90 | 2026-11-30 | feature | open | Owner hands-on: order the Tetramorium immigrans colony, connect its test tube to the outworld per the design record and confirm the queen moves into the nest | — |
| FOR-T91 | 2026-11-30 | feature | open | The colony runs 30 days with heat, humidity, ventilation and sugar feeding automatic and only manual protein and supply-jar refills; the History shows no unexplained fault bits | — |
| FOR-T92 | 2026-11-30 | feature | open | The traffic-tracking lighting experiment runs and its result is written up | — |
| FOR-T93 | 2026-11-30 | feature | open | The three-phase colour experiment is run on the established colony | — |
| FOR-T94 | 2026-11-30 | feature | open | The column runs a dark baseline (Off), a Fixed phase and a ClosedLoop phase, each over full three-day rotations, with every traffic row carrying its channel and brightness | — |
| FOR-T95 | 2026-11-30 | feature | open | Traffic by channel colour versus position is analysed and written up | — |
| FOR-T96 | 2026-11-30 | feature | open | The Traffic page compares traffic per channel against traffic per riser across rotations and exports the rows as CSV, so the red-channel prediction can be tested | — |
| FOR-T97 | 2026-11-30 | feature | open | docs/experiment.md states the method, data and result, with charts | — |
| FOR-T98 | 2026-11-30 | feature | open | Fit and finish, docs current, owner sign-off for the populated column | — |
| FOR-T99 | 2026-11-30 | feature | open | docs/overview.md, the design record and the Build page describe the populated column and the experiment as run; the dashboard is redeployed to R: Release; the owner signs off | — |
| FOR-T100 | 2026-11-30 | feature | open | The growing colony gets a second chamber through the capped port without disturbing the nest | — |
| FOR-T101 | 2026-11-30 | feature | open | The chamber is designed on paper first | — |
| FOR-T102 | 2026-11-30 | feature | open | The design record, BOM, cut list and Build page gain an expansion chamber that connects through the capped nest-wall port, with its own hydration and a temperature probe | — |
| FOR-T103 | 2026-11-30 | feature | open | The chamber is built and connected | — |
| FOR-T104 | 2026-11-30 | feature | open | Owner hands-on: build the chamber and open the capped port without opening the nest; the colony reaches it and the climate holds | — |
| FOR-T105 | 2026-11-30 | feature | open | Firmware and dashboard read the chamber probe and show it on Home and History | — |
| FOR-T106 | 2026-11-30 | feature | open | The finished product: docs as built, owner sign-off | — |
| FOR-T107 | 2026-11-30 | feature | open | Every doc describes the two-chamber column as built, the dashboard is redeployed, and the owner signs off on the finished habitat | — |
| FOR-T108 | 2026-12-03 | chore | closed | Commit the regenerated docs/USER_STORIES.md before the workspace reset (MAT-T541) | 9f7b99c |
| FOR-T109 | 2026-12-03 | chore | open | Where a non-epic ticket filed without a parent is seated and flagged, so none enters the plan unseated; move its children to where they really belong | — |
| FOR-T110 | 2026-12-03 | chore | closed | Where a non-epic ticket filed without a parent is seated and flagged, so none enters the plan unseated; move its children to where they really belong | children done |
