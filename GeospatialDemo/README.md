# Geo Monsters: ARCore Geospatial showcase (WS 2026/27)

An all-in-one demo app for ARCore Geospatial and the other ARCore Extensions features. One scene, seven tabs.

| Tab | Shows | Main API |
|---|---|---|
| **MONSTERS** | The game: monsters at real lat/lng, OSM map, AR view, tap to catch | `ResolveAnchorOnTerrainAsync` / `ResolveAnchorOnRooftopAsync` / `AddAnchor` |
| **EARTH** | Your Geospatial pose: lat, lng, altitude, heading, accuracies, GPS vs VPS distance, VPS coverage | `AREarthManager.CameraGeospatialPose`, `CheckVpsAvailabilityAsync` |
| **PLACE** | Tap to drop an anchor at a real spot (WGS84 / Terrain / Rooftop). Saved; RESTORE after a restart | `RaycastStreetscapeGeometry`, `AREarthManager.Convert`, anchors |
| **STREETSCAPE** | Google's building and terrain meshes, tap-to-paint raycasts, Geospatial Depth occlusion | `ARStreetscapeGeometryManager`, `AROcclusionManager` |
| **SEMANTICS** | Per-pixel labels: sky, building, tree, road, person... as overlay and percentages | `ARSemanticManager` |
| **CLOUD** | Host an anchor, resolve it on another phone (or later) by id | `HostCloudAnchorAsync`, `ResolveCloudAnchorAsync` |
| **RECORD** | Record camera + sensors to MP4, replay it instead of the live camera | `ARRecordingManager`, `ARPlaybackManager` |

The **i** button (top right) shows a debug panel with the session, Earth and config state.

## Setup in short

- Unity **6000.5.4f1** with the Android module. AR Foundation / ARCore XR Plugin **6.7.1**, ARCore Extensions **1.57.0** (embedded in `Packages/` with a patch so it compiles without the iOS module).
- Set the API key as a user environment variable, then restart Unity Hub:
  `[Environment]::SetEnvironmentVariable("GEOMONSTERS_ARCORE_API_KEY", "<key>", "User")`
- Menu **Geo Monsters → 1. Configure / 2. Rebuild scene / 3. Build APK**. The APK goes to `Builds/GeoMonsters.apk`. The build blanks the key in `ProjectSettings` again afterwards. Never commit a key: this repo is public.
- Code: `Assets/GeoMonsters/Scripts/Showcase/` (one file per tab in `Modes/`), location fallback in `Scripts/Geo/`.

Full step-by-step guide: [../Course/2026-geospatial-setup-guide.md](../Course/2026-geospatial-setup-guide.md)

## Status (2026-12-04)

| What | Status |
|---|---|
| Compiles, APK builds with the key | **Yes** (2026-12-04, batch build, ~26 MB; key verified in the APK manifest) |
| Tested on a phone | **Not yet.** No device was connected. |
| Scene Semantics overlay orientation | Unverified. If the colours look rotated or upside down, press FLIP. |
| Geospatial during RECORD replay | Unverified. Google documents Recording & Playback, but not whether Earth tracks on a replay. |
| Cloud Anchors | API key auth: hosted ids live 1 day. Longer needs keyless (OAuth) auth. |
| Semantics, Depth | Only on supported phones (developers.google.com/ar/devices). |
