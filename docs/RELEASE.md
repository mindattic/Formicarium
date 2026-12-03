---
layer: release
status: living
---
# Formicarium — Release charter

> The one finish line this repo is working toward. Every open ticket in this repo sits under one of the epics
> below, and every epic is part of the milestone. Work that does not fit is out of scope until this milestone is
> reached (owner, 2026-11-27, MAT-T319).

## 1. What this is
A self-regulating ant habitat for one *Tetramorium immigrans* colony: an acrylic column with a heated,
self-watering nest, ESP32 firmware in C# on .NET nanoFramework, and a local Blazor dashboard.

## 2. The milestone: Formicarium 1.0, first column running {#milestone}
- **Milestone:** MS-51, "first column built and ready for a colony"
- **Published means:** one physical column on the owner's desk; the dashboard runs locally from
  `<Release folder>\Formicarium` (one flat Release copy, `/release`) against local SQL Server; the build guide is this repo's README,
  `docs/` and the dashboard's Build page (GitHub Pages docs site).
- **The natural stopping point:** the design is already complete on paper (firmware compiles, 58 control tests,
  simulator, 44-step build manual). What is missing is one real unit. When the column is built, the firmware runs
  on its ESP32, every subsystem has passed bring-up, and the column has run empty for two weeks with the dashboard
  logging clean telemetry, the habitat is done and ready for a colony. Introducing the colony and running the
  colour experiment is the next milestone, not this one.

## 3. Done when (acceptance checks)
1. build — `Formicarium.slnx` builds clean on main, and `firmware/build-firmware.ps1` produces the `.pe` image.
2. exists — `<Release folder>\Formicarium` holds the dashboard, which opens on local SQL Server (no Azure).
3. signoff — the owner's built column completes the Build page bring-up order and a two-week empty run with no
   unexplained fault bits in the dashboard history.
4. signoff — README, `formicarium-project.md` and `docs/bom.md` describe the column as built, not as planned.

## 4. Epics, in priority order
| Priority | Epic (ticket) | What it delivers | Features |
|---|---|---|---|
| 900 | FOR-T42 Dashboard ready for hardware | Dashboard on R: and local SQL, fault labels in lockstep with firmware | FOR-T43 Local deploy and database (990), FOR-T45 Firmware fault contract (980) |
| 800 | FOR-T46 A working column | Parts ordered, firmware proven on the ESP32, column assembled | FOR-T47 Parts sourced (890), FOR-T50 Breadboard bring-up (880), FOR-T53 Column assembly (870) |
| 700 | FOR-T56 A proven, documented column | Two-week empty run and docs that describe the real column | FOR-T57 Two-week empty run (790), FOR-T60 As-built documentation (780) |

## 5. Out of scope (not before this milestone)
The complete product and its release sequence are in `docs/SPEC.md`. Permanent rejections (a powered gate, automated
protein feeding, public hosting, dashboard test backfill and bughunt sweeps) are on its Never list. Deferred to the
next milestones, not dropped:
- Introducing the colony and running the colour/traffic experiment — MS-122, needs a proven, burned-in column first.
- The expansion chamber through the capped nest-wall port — MS-123.

## 6. Current verified state
- Firmware compiles to a deployable nanoFramework image (`firmware/build-firmware.ps1`; five link-time defects
  fixed, README "Building the firmware").
- Control core is shared by firmware, NUnit tests and the dashboard simulator; safety rules in README are tested.
- Dashboard: Home, History, Traffic, Camera and Build pages; settings live in MindAttic Vault (FOR-T23).
- Lighting state published thread-safely (de60bee, FOR-T39); bughunt fixes c370eef (FOR-T26).
- Shared run menu adopted (37af947, MAT-T306); the R: deploy was verified (FOR-T40); it is now one flat Release copy
  under `<Release folder>\Formicarium` (MAT-T550).
- Nothing has been ordered or built; the firmware has never run on an ESP32.

## 7. Decision record
- 2026-11-27 — charter drafted from README, design record, BOM and tickets (FOR-T41); Legion vote: Approve, plurality quorum reached, 9/9 voters approve, no dissent.
- Triage: 16 open → done 0, duplicate 0, wont-do 13 (seven dashboard test backfills FOR-T4..T11, sweeps FOR-T16/T17/T35, Hetzner move FOR-T36..T38), kept 3 (FOR-T7, FOR-T18, FOR-T40), new tasks 10. FOR-T40 also stays part-of MAT-T290 (Agency R: deploy rollout).
- 2026-11-30 — MAT-T360 consolidation: 23 open → done 1 (FOR-T18, by FOR-T64), superseded 0, wont-do 0, kept 22
  (three summaries reworded from README to docs/overview.md); spec: built 16, active 12 tasks, next milestones 10
  stories (MS-122, MS-123). See `docs/SPEC.md`.
