# Context for AI coding assistants

Read this before changing anything in this repo.

## What this is

Geo Monsters is a Unity 6 (6000.5.4f1) demo of **Google ARCore Geospatial**, built on AR Foundation 6 and ARCore Extensions 1.57.0. It targets **Android only**. Students use it as a starting point for location-based AR games.

## Project map

All of the code is in `GeospatialDemo/Assets/GeoMonsters/`.

| Folder | What it holds |
|---|---|
| `Scripts/Geo/` | Position sources behind `IGeoProvider` (`GeoProviders.cs`): Geospatial (VPS), plain GPS, and an editor fake. Also `GeoLocationService.cs`, plus `GeoMath.cs` for distances, bearings and lat/long ↔ local metres. |
| `Scripts/Showcase/` | `ShowcaseApp.cs` switches between tabs. Each tab is a `DemoMode` subclass in `Modes/`: Earth, Place, Monsters, Streetscape, Semantics, Record and CloudAnchors. |
| `Scripts/Game/` | `Monster.cs` and `StreetscapeVisualizer.cs` |
| `Scripts/Map/` | `SlippyMapView.cs`, a 2D raster tile map (zoom/x/y tiles from OpenStreetMap) |
| `Scripts/UI/` | `ShowcaseUI.cs` |
| `Editor/` | `GeoMonstersSetup.cs`: the menu items Configure, Rebuild scene and Build APK. It also injects the API key at build time. |

## Rules

- **Android only.** Don't add iOS code or settings.
- **Never write an API key into a file.** It comes from the environment variable `GEOMONSTERS_ARCORE_API_KEY` at build time. Before every commit, check the diff for `AIza`.
- **Don't reinstall ARCore Extensions from git.** `Packages/com.google.ar.core.arfoundation.extensions` is a patched copy of 1.57.0, because the stock package has a build bug on Android-only setups.
- **Add a new feature as a new `DemoMode` tab**, or build it on top of `IGeoProvider`, rather than calling ARCore everywhere. That keeps the game testable in the editor.
- **Geospatial only works on a real phone, outdoors.** In the editor, use the fake provider or the Record tab.

## Docs worth reading

- [ARCore Geospatial developer guide (Unity, AR Foundation)](https://developers.google.com/ar/develop/unity-arf/geospatial/developer-guide-android)
- [Geospatial anchors: WGS84, terrain and rooftop](https://developers.google.com/ar/develop/unity-arf/geospatial/anchors)
- [Streetscape Geometry](https://developers.google.com/ar/develop/unity-arf/geospatial/streetscape-geometry)
- [Scene Semantics](https://developers.google.com/ar/develop/unity-arf/scene-semantics)
- [ARCore Extensions releases](https://github.com/google-ar/arcore-unity-extensions/releases)
- [AR Foundation 6 manual](https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@6.0/manual/index.html)
- [Android XR: Geospatial on headsets and glasses](https://developer.android.com/develop/xr)
- [OpenStreetMap tile usage policy](https://operations.osmfoundation.org/policies/tiles/), which you must follow if you use OSM tiles
- `Docs/student-guide.md` and `Docs/setup-guide.md` in this repo

## Good first tasks

1. **Campus spawns:** add fixed coordinates in `MonstersMode`.
2. **Rooftop boss:** spawn one monster on a rooftop anchor.
3. **Hide and seek:** use Streetscape meshes as invisible occluders.
4. **Fair catching:** only allow a catch within 15 m and when the horizontal accuracy is under 5 m.
5. **Swap the map:** point `SlippyMapView` at a styled tile server.
