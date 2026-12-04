# WS 2026/27 semester plan: Spatial Computing, location-based track

Status: draft for discussion, 2026-12-04. Written by Claude (Opus 5.5) from the Sonnet research in `research/`.
Course angle: **spatial computing**, not web maps. That means geospatial tech, location-based services for games, and AR that scans a place and plays content in it.

## 1. Branches

| Branch | What it is |
|---|---|
| `ws2025` | Frozen snapshot of last year: NianticExample (ARDK 3 + SharedAR, VPS Workshop, Studentenheim location), CesiumExample (Cesium 1.19), empty GeospatialARCoreExample. All on Unity 6000.2.10f1. |
| `ws2026` | This year. Course material lives in `Course/`. The Unity projects get upgraded or replaced here once we decide on the stack (section 3). |
| `main` | Unchanged for now. Merge `ws2026` into it when the semester's setup works. |

## 2. What we had last year (ws2025) and its state today

| Project | Last year | Today (Dec 2026) |
|---|---|---|
| NianticExample | Lightship ARDK 3.x and SharedAR, samples (Depth, Meshing, NavMesh, ObjectDetection, Persistent AR), VPS Workshop scene | ARDK is replaced by **Niantic Spatial SDK (NSDK) 4.5** (12 Nov 2026), pinned to **Unity 6000.3.14f1**. There are no API keys any more; you log in with a Scaniverse account or use developer tokens. **SharedAR is gone**, and NavMesh and ObjectDetection are probably gone too. Custom VPS locations are now Scaniverse Sites. lightship.dev closes **20 Feb 2027**. Migration is roughly 2–4 days. |
| CesiumExample | Cesium for Unity 1.19, Google 3D Tiles | Cesium for Unity **1.27.0** (GitHub release 1 Dec 2026, which adds splat tilesets). My own search only indexed up to 1.24, so check the package manager. **Google Photorealistic 3D Tiles return 403 for EEA-billed projects created or changed after 8 Jul 2025**, which includes Austria. We need Cesium ion or our own tiles instead. |
| GeospatialARCoreExample | Empty. The 2024 project is in `../archive/Geospatial ARCore` (Unity 6000.2.10f1). | ARCore Extensions **1.57** works with AR Foundation 6 (git URL `#arf6`). On iOS, Geospatial with Unity 6 + Xcode 26 has build and crash reports. |
| Mapbox (not used) | Treated as dead last year | **Alive:** Mapbox Unity SDK **3.2.0** (20 Oct 2026) with a Landmarks 3D preview. Unity 6 support is "best effort" and URP is required. It has no AR features. |

## 3. The decision: which stack

| Option | Good for | Problems | Verdict |
|---|---|---|---|
| **ARCore Geospatial + AR Foundation 6** | Anchoring content at real lat/long with VPS accuracy, Street View coverage in Vienna, free tier, one Google Cloud key | iOS is fragile on Unity 6 / Xcode 26. A billing account may be required (unverified). | **Main path.** It's the most stable "play content at a real place" tech. |
| **Niantic NSDK 4.5** | Best-in-class depth, meshing, semantics, VPS2 on Scaniverse Sites, splat capture | Company just split, SDK changed again (third rename in 3 years), pinned Unity version, removes Vulkan on Android, Free-tier access for students unverified | **Demo / optional track.** Show it, don't build the course on it. |
| **Cesium for Unity** | Whole-globe 3D context, georeferenced 3D Tiles, now splat tilesets | Google tiles blocked in EEA. Desktop-oriented. | **Lecture + desktop exercise** (Cesium ion tiles, splat tileset). |
| **Mapbox Unity SDK 3.2** | Styled 2D/3D basemap for the "map screen" of a Pokémon-GO-style game | Not AR, Unity 6 best-effort | **Optional** for teams that want a styled map view. |
| GPS + compass only (AR Foundation) | Works everywhere, including iOS, with no keys | Accuracy of about 5–20 m | **Fallback** behind the same interface. |
| 8th Wall / web AR | Was the WebAR answer | Hosted platform closed 28 Feb 2026, engine open source | History slide only. |

**Recommendation:** use Unity **6.3 LTS** with **AR Foundation 6** and **ARCore Geospatial**, wrapped in a small `IGeoProvider` interface with three implementations: Mock (editor), GPS+compass, and Geospatial. Students write their game against the interface, so a dying SDK only breaks one class. That is the lesson of this whole lecture, built into the code.

Exact Unity patch: if we keep NSDK as the demo, use **6000.3.14f1**, which NSDK is pinned to. Otherwise use the latest 6000.3.x LTS patch. Unity 6.6 exists (manual pages), but don't teach on a non-LTS release.

## 4. New unit: Gaussian splatting

It fits the "scan a place, play in it" angle.

- **Capture:** Scaniverse (free, on-device, exports SPZ/PLY). Alternatives: Brush (open source, all platforms), nerfstudio or OpenSplat for those with a GPU.
- **Clean:** SuperSplat in the browser (crop, delete floaters, export SPZ).
- **View in Unity (desktop):** aras-p UnityGaussianSplatting **v2.0.0** (2 Nov 2026; reads PLY + SPZ v4; frozen, "no further development"), or **gsplat-unity v1.4** (also tested on Android).
- **Geo-placed splats:** Cesium for Unity 1.27 splat tilesets, or ArcGIS Maps SDK 2.4 (desktop only).
- **Mobile/AR:** experimental. No package combines splats with the AR Foundation camera, and the NSDK Android setup removes Vulkan, which every Unity splat renderer needs. Keep phone AR on meshes and present splats on desktop or Quest.
- **Exercise (1 session):** scan a corner of campus, clean it, load it in Unity, and place a game object in the splat scene. Stretch goal: put the same spot in the AR app as a mesh.

## 5. Schedule sketch

The number of sessions depends on the slot. Adjust to the real dates.

| # | Session | Content |
|---|---|---|
| 1 | Lecture | Deck "Putting it on the map 2026": past, the great split, who's still standing, how it works |
| 2 | Lecture + setup | Unity workflow today, best practices, pre-flight (Unity 6.3, Android build to own phone, Google Cloud key) |
| 3 | Lab | Starter project: `IGeoProvider`, Mock in the editor, GPS on the phone, place a cube at a coordinate |
| 4 | Lab | Geospatial anchors, Streetscape geometry, outdoor test on campus |
| 5 | Lab | Gaussian splat unit (section 4) |
| 6 | Demo | Niantic NSDK: meshing, semantics, VPS on a Scaniverse Site (lecturer demo) + Cesium globe |
| 7–8 | Project | **Relic Hunt** mini-game: 3–5 relics at real locations, proximity reveal, AR collect, simple map screen (optional Mapbox) |
| 9 | Showcase | Play-test outside, short presentations |

## 6. Repo work on `ws2026` once the stack is decided

1. Open NianticExample and CesiumExample in 6000.2.10f1 first (the lecturer checks what still runs), then upgrade to 6.3 LTS.
2. Rebuild `GeospatialARCoreExample` as the **starter project**: Unity 6.3, AR Foundation 6, ARCore Extensions 1.57 `#arf6`, `IGeoProvider` + three providers, one sample scene. Use the archive project or Google's official sample as the base.
3. Either migrate NianticExample to NSDK 4.5 (2–4 days, loses SharedAR/NavMesh/ObjectDetection) or keep it on ARDK 3 for one last demo before 20 Feb 2027.
4. Update CesiumExample to 1.27 and swap Google 3D Tiles for Cesium ion assets. Add a splat tileset scene.
5. Add a `SplatExample` desktop project (aras-p v2 or gsplat-unity) with one campus scan.
6. Add a root `.gitignore` (Library/, Temp/, Builds/, *.apk). The `.git` folder is already 414 MB.

## 7. Checklist for the lecturer before class

- [ ] Open each project in Unity and note what compiles and what doesn't.
- [ ] Android build of the Geospatial starter to a real phone outside, and check that the anchor lands.
- [ ] Google Cloud: ARCore API enabled, check whether billing is required for students.
- [ ] Niantic: does a free Scaniverse account get NSDK access (Free tier)?
- [ ] Cesium package version in the package manager (1.27?).
- [ ] Scan one campus spot with Scaniverse and load it with aras-p v2.
- [ ] Fill the Ocean Maps placeholder slide in the deck.

## 8. Unverified claims (check before saying them in class)

- Cesium for Unity 1.27.0: only seen on its GitHub release page via a research agent. My web search indexed up to 1.24.
- Latest Unity versions beyond 6.3 LTS (6.6, 6.7 beta): only manual pages seen.
- ARCore API billing / card requirement.
- Whether NSDK runs on the Scaniverse Free tier.
- Cause of the iOS Geospatial crash with Unity 6 + Xcode 26.
- Mobile splat performance inside a Unity AR Foundation app (no benchmark exists).
