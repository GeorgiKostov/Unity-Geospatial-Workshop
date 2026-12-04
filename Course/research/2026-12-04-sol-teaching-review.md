# Teaching review of the Geospatial showcase

Model: **GPT-6.2 Sol** (Codex CLI 0.167, read-only sandbox). Date: 2026-12-04. Brief: how to teach the 7-tab demo in the 90-minute hands-on; core vs. optional features; key concepts; exercises.
Reviewed by Claude afterwards; adopted points are marked in the student guide and code.

---

## 1. What to teach live

- **Core — EARTH and PLACE.** In EARTH, compare phone GPS with ARCore’s pose and watch the uncertainty change. In PLACE, tap one recognizable ground point, place a Terrain pin, then restart and restore it. Use a WGS84 pin for comparison if time allows. Skip the live Rooftop test unless you have a known good building.
- **Show only — MONSTERS, STREETSCAPE, SEMANTICS.** Catch one monster as a hook. Show a Streetscape mesh and raycast to explain what PLACE can hit. Use a short clip for occlusion and semantic labels. Depth and Semantics add device requirements, and long-range Geospatial Depth also depends on local coverage. [Geospatial Depth](https://developers.google.com/ar/develop/unity-arf/depth/geospatial-depth), [Scene Semantics](https://developers.google.com/ar/develop/scene-semantics)
- **Keep RECORD as the instructor’s fallback. Cut CLOUD from this lab.** Hosting and resolving teaches a separate workflow with its own network, visual mapping, and expiry issues. Save it for wrap-up if students ask how to share an indoor anchor.

## 2. Six concepts to remember

1. **GPS versus VPS.** GPS gives a global position estimate. ARCore Geospatial combines GPS, device sensors, and visual matching against Google’s map where available. It can still produce a pose outdoors without VPS. [VPS availability](https://developers.google.com/ar/develop/unity-arf/geospatial/check-vps-availability)
2. **Coverage, tracking, and quality answer different questions.** `Available` describes coverage at the queried coordinate. `Tracking` means Earth has a usable pose to report. Read the error estimates before deciding whether that pose is good enough for your task.
3. **Accuracy is an estimate.** Horizontal and vertical uncertainty are in metres, yaw uncertainty is in degrees. ARCore reports roughly 68% confidence bounds. The distance between the GPS and ARCore readings shows disagreement between two estimates. [Pose reference](https://developers.google.com/ar/reference/unity-arf/struct/Google/XR/ARCoreExtensions/GeospatialPose)
4. **A tap starts in Unity space.** A raycast hits a Streetscape mesh or detected AR plane. `AREarthManager.Convert` turns that local pose into latitude, longitude, altitude, and rotation.
5. **Zero depends on anchor type.** WGS84 altitude is measured above the ellipsoid. Terrain `0` means Google’s modeled ground. Rooftop `0` means the modeled roof, with terrain as the fallback. Terrain and Rooftop resolve asynchronously and can fail. [Anchor guide](https://developers.google.com/ar/develop/unity-arf/geospatial/anchors)
6. **Restore creates a new anchor.** PLACE saves the pin’s geographic data locally and recreates the anchor after Earth tracks again. Ask students to compare the restored pin with the same physical landmark.

## 3. The 90 minutes

| Minutes | Activity |
|---|---|
| 0–10 | Pair up around tested phones. Run the editor mock and identify the position source. |
| 10–20 | Open EARTH indoors. Check permissions and note GPS, Earth state, and tracking. |
| 20–40 | Go outside together to a pretested façade. Check VPS, point at buildings, and log horizontal, vertical, and yaw uncertainty before and after scanning. |
| 40–60 | In PLACE, tap a ground landmark, place one Terrain pin, walk a few metres, restart, and restore. Record the result or the failure state. |
| 60–80 | Return indoors and do one code exercise. Verify in the editor or on a prepared phone. |
| 80–90 | Each pair reports its position source, one accuracy reading, and what happened to its pin. |

**Fallback.** If the site yields poor tracking after five minutes, or weather keeps you inside, run **RECORD → REPLAY LAST** on the lecturer’s preloaded phone and switch to EARTH or PLACE. The tab only opens the last locally registered recording, so rehearse on that handset. Replay can yield different tracking results, and the app’s separate GPS comparison still reads the live phone. Keep a screen capture of a successful run and use the editor exercise if replay fails. [Playback guide](https://developers.google.com/ar/develop/unity-arf/recording-and-playback/developer-guide)

## 4. Prevent the common failures

- **Before class, verify a fresh clone and APK.** `Showcase/` is currently untracked in the reviewed checkout. Have pairs build and install beforehand. Bring a known-good APK and a spare compatible phone. The demo requires Android 10+ and ARM64, and Geospatial support should be checked separately from basic ARCore support. Update Google Play Services for AR. [Android setup](https://developers.google.com/ar/develop/unity-arf/geospatial/enable-android)
- **Auth and permissions.** For `ErrorNotAuthorized`, check the enabled ARCore API, the key and its restrictions. With the current scripts, rerun **Configure project settings** before each **Build APK** because the build clears the injected key. Grant camera and precise location, then relaunch after correcting a denial. [Authorization troubleshooting](https://developers.google.com/ar/develop/authorization/troubleshooting?platform=unity-arf)
- **Indoors and altitude.** A working camera or a monster three metres ahead can happen without Earth tracking. Start with Terrain for ground placement. If a pin floats, check its height reference and surface hit before changing coordinates.

## 5. Small code exercises

1. **`MonstersMode.cs` → `SpawnAround`.** Replace the random spawn loop with one `AddMonster` call at a supplied campus coordinate. Verify the marker in the editor mock.
2. **`PlaceMode.cs` → `CreateAnchor`.** Change the Terrain offset from `0` to `1.0`. Place a fresh pin at the same spot and compare its height with the original.
3. **`GeoLocationService.cs` → `geospatialMaxHorizontalError`.** Change the scene field from 20 m to 5 m. Predict when the app will select GPS, then compare the reported source on a phone.

## 6. Simplify the teaching code and guide

- **Make readiness explicit.** PLACE accepts any Earth tracking pose. MONSTERS uses the app’s 20 m horizontal gate. Show both states clearly and replace EARTH’s “localized with VPS” label with “low estimated error.”
- **Update the handout for the current scene.** It still points students to `GameController` and `GameUI`. Trace one path through `GeoLocationService`, `EarthMode`, and `PlaceMode`. In PLACE, report successful restores after anchor resolution. The current text counts requests as restored pins.

This was a read-only review. Campus tracking, APK builds, and replay still need a device rehearsal.