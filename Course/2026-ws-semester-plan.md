# WS 2026/27 plan: Spatial Computing, location-based block (4–5 hours)

Status: draft for discussion, updated 2026-12-04. Written by Claude (Opus 5.5) from the Sonnet research in `research/`. Framework details and ratings are in [2026-framework-comparison.md](2026-framework-comparison.md).

Course angle: **spatial computing**, not web maps. Geospatial tech, location-based services for games, and AR that scans a place and plays content in it.

## 1. Branches

| Branch | What it is |
|---|---|
| `ws2025` | Frozen snapshot of last year: NianticExample (ARDK 3 + SharedAR, VPS Workshop, Studentenheim location), CesiumExample (Cesium 1.19), empty GeospatialARCoreExample. All on Unity 6000.2.10f1. |
| `ws2026` | This year. Course material in `Course/`. The Unity projects get replaced or upgraded here. |
| `main` | Unchanged. Merge `ws2026` into it when the setup works. |

## 2. Last year's projects, today

| Project | Status Dec 2026 | Plan |
|---|---|---|
| NianticExample (ARDK 3) | ARDK 3.17 gets critical fixes only until 28 Feb 2027. SharedAR has been dead since 1 May 2026. Replaced by NSDK 4.5, which is pinned to Unity 6000.3.14f1. | **Retire from hands-on.** Keep on `ws2025`. Optional lecturer demo on NSDK. |
| CesiumExample (1.19) | Cesium 1.27.0 is out. Google 3D Tiles return 403 for new Austrian-billed projects. | Upgrade to 1.27 and use World Terrain + OSM Buildings. **Lecturer demo only.** |
| GeospatialARCoreExample (empty) | ARCore Extensions 1.57 works with AR Foundation 6. | **Rebuild as the student starter project.** |

## 3. Stack

- **Unity 6000.5.4f1** (decided 2026-12-04: the installed version, used by the Geo Monsters demo in `GeospatialDemo/`). 6.3 LTS (6000.3.30f1, supported to Dec 2027) is the conservative alternative. If the NSDK demo stays, the lecturer needs a second install of 6000.3.14f1.
- **AR Foundation 6.7.1** with the ARCore and ARKit XR Plugins at 6.7.1. Build to **Android**; iOS is a bonus.
- **ARCore Extensions 1.57.0** (Geospatial), wrapped in `IGeoProvider` with three implementations: Mock (editor), GPS + compass, Geospatial.
- **Scaniverse** (scan) → **SuperSplat** (crop) → **aras-p UnityGaussianSplatting 2.0** (desktop viewer).

## 4. The 4–5 hours

| Block | Time | Content |
|---|---|---|
| **Pre-work** (homework, before class) | – | Install Unity 6000.5.4f1 with the Android module. Clone the `ws2026` starter. Install Scaniverse on the phone. Enable developer mode and USB debugging. |
| **1. Lecture** | 75 min | Deck "Putting it on the map 2026", shortened: past (10), the great split + graveyard (10), how positioning works: GPS, VPS, geospatial (20), Unity workflow today (15), splats + future (15), plus 5 min to introduce the hands-on. |
| **2. Hands-on: Geospatial** | 90 min | Pairs on pre-tested phones with the Geo Monsters app: editor mock, EARTH inside and out, one PLACE Terrain anchor restored after a restart, one code change, short reports. Details below. |
| **3. Hands-on: Scan and splat** | 45 min | Scan a corner with Scaniverse, export SPZ, drop it into the desktop splat scene, place one game object in it. |
| **4. Wrap-up** | 15–30 min | Show-and-tell, demos of what we didn't build (Niantic meshing/VPS, Cesium globe + splat tileset, Mapbox map screen), and the "who dies next" slide. |

Total 3:45–4:00 plus breaks, which fits 4–5 hours with room for build problems. Builds are the biggest time sink, so they are front-loaded in the pre-work.

**The 90-minute Geospatial hands-on in detail** (from Sol's review, `research/2026-12-04-sol-teaching-review.md`). Students use the showcase app and the [student guide](2026-geospatial-student-guide.md). Core tabs: EARTH and PLACE. Show only: MONSTERS, STREETSCAPE, SEMANTICS. Lecturer backup: RECORD. Skip in class: CLOUD.

| Minutes | Activity |
|---|---|
| 0–10 | Pairs around tested phones. Run the editor mock and name the position source. |
| 10–20 | EARTH indoors: permissions, GPS, Earth state, tracking. |
| 20–40 | Outside at a pre-tested façade: CHECK VPS, point at buildings, note the errors before and after. |
| 40–60 | PLACE: one Terrain anchor on a ground landmark, restart, RESTORE, compare. |
| 60–80 | Back inside: one code exercise (one coordinate in `MonstersMode.SpawnAround`, Terrain offset 0 → 1 m in `PlaceMode`, or the 20 m gate in `GeoLocationService`). |
| 80–90 | Each pair reports: source, one accuracy reading, what happened to their anchor. |

Fallback: bad weather or no tracking after 5 minutes → RECORD → REPLAY LAST on the lecturer's phone (recorded beforehand; Geospatial on replay still to be tested), plus a screen capture of a good run.

**If there's more time** (a follow-up project): **Relic Hunt**. Place 3 relics at real locations, show them on proximity, collect them in AR, optionally with a Mapbox minimap. Not part of the core 4–5 hours.

**Cut compared with last year:** Niantic samples, SharedAR, NavMesh and the VPS Workshop as hands-on.

## 5. Repo work on `ws2026`

1. ~~Build the starter~~ **Done 2026-12-04:** `GeospatialDemo/` (Geo Monsters, see `Course/2026-geospatial-setup-guide.md`). Original plan: Unity 6000.3.30f1, AR Foundation 6.7.1, ARCore Extensions 1.57 `#arf6`, `IGeoProvider` + three providers, one scene with a "place at lat/long" script and a debug overlay (accuracy, heading).
2. Add a `SplatExample` desktop project: aras-p 2.0 + one campus scan (SPZ).
3. Upgrade CesiumExample to 1.27, replace the Google tiles with World Terrain + OSM Buildings, and add a splat tileset scene.
4. NianticExample: leave it on `ws2025`. If you want the live demo, make a small NSDK 4.5 scene on 6000.3.14f1. Otherwise show a video.
5. Add a root `.gitignore` (Library/, Temp/, Logs/, Builds/, *.apk). `.git` is already 414 MB.

## 6. Checklist for the lecturer

- [ ] Starter builds to an Android phone and an anchor lands outside on campus.
- [ ] Google Cloud: ARCore API enabled. Check whether students need billing turned on.
- [ ] Scaniverse: confirm a free account can export SPZ.
- [ ] One campus scan opens in the aras-p viewer on the lab PCs (D3D12 or Vulkan GPU).
- [ ] Lab PCs: Unity 6000.5.4f1 + Android module installed, or students bring laptops.
- [ ] Decide: live NSDK demo (needs Unity 6000.3.14f1 + Scaniverse Site) or video.
- [ ] Fill the Ocean Maps placeholder slide and trim the deck to 75 minutes.

## 7. Still unverified

- Geospatial API pricing and whether a billing account is required.
- Scaniverse free-tier export.
- lightship.dev shutdown date (Niantic's own pages say 28 Feb 2026 or 20 Feb 2027).
- Whether NSDK 4.5 kept navmesh, object detection, semantics and depth.
- Mobile splat performance in a Unity AR app (no benchmark exists).
- The cause of the iOS Geospatial crash with Unity 6 + Xcode 26.
