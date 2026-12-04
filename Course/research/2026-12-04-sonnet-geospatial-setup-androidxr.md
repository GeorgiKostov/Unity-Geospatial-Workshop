# ARCore Geospatial Unity setup and Android XR: official-docs check
Author: Sonnet 5.5 research agent. Date: 2026-12-04. Sources: developers.google.com/ar (.md.txt pages), github.com/google-ar/arcore-unity-extensions (releases, branches, package.json), developer.android.com/xr, blog.google. Anything unconfirmed is marked UNVERIFIED. Google's per-version doc tabs are JS-driven, so only the default variant could be read.

## A. Installing ARCore Extensions for AR Foundation 6
- Latest release: **1.57.0** (2026-10-16). The notes only say "various bug fixes and performance improvements".
- Package name: `com.google.ar.core.arfoundation.extensions`. Branches: arf4, arf5, arf6, main.
- Git URL: `https://github.com/google-ar/arcore-unity-extensions.git#arf6`. Tarball: `arcore-unity-extensions-1.57.0-arf6.tgz`; there is also a `_without-edm4u` variant.
- The `package.json` on the arf6 branch still declares AR Foundation and ARCore 4.1.5 and Unity 2019.4, which is stale. In practice, install AR Foundation 6.x and the ARCore XR Plugin at the same version first.
- History:

  | Version | Change |
  |---|---|
  | 1.47 | Unity 6 / AR Foundation 6 beta |
  | 1.48 | Full Unity 6 / AR Foundation 6 support |
  | 1.52 | AR Foundation 6 samples use GPU lightmapping |
  | 1.53 | Unity 6.3 compile fix; EDM4U 1.2.187 |
  | **1.56** | **ARCore targetSdkVersion 37** (breaking) |
- Unity 6000.5: no known issues are listed, but it is also not stated as tested (UNVERIFIED). Unity's docs list 6000.5 as an unsupported update release; 6000.6 is current.

## B. Geospatial setup
- Google Cloud: enable the **ARCore API**. Keyless is preferred; API key is also supported and should be restricted. Billing requirement and price are UNVERIFIED. Quota: 1,000 sessions/min or 100,000 requests/min per project.
- Keyless on Android needs an OAuth client that matches the package name and the SHA-1 of the signing certificate. Otherwise you get `ErrorNotAuthorized`.
- Project Settings > XR Plug-in Management > ARCore Extensions > Optional Features > **Geospatial**. On the Android tab, enable **ARCore**.
- Create the config asset with Create > XR > ARCore Extensions Config. Set `GeospatialMode = Enabled` and `StreetscapeGeometryMode = Enabled` (Streetscape needs both).
- At runtime, call `AREarthManager.IsGeospatialModeSupported(GeospatialMode.Enabled)` first. ARCore Extensions requests location permission automatically. If the user denies precise location, the session fails until the app restarts. A privacy prompt is required.
- API, namespace `Google.XR.ARCoreExtensions`:
  - `AREarthManager`: `EarthState`, `EarthTrackingState`, `CameraGeospatialPose` (use only while Tracking), `Convert(...)`, static `CheckVpsAvailabilityAsync(lat, lng)`.
  - `GeospatialPose`: `Latitude`, `Longitude`, `Altitude` (above the ellipsoid), `EunRotation`, `HorizontalAccuracy`, `VerticalAccuracy`, `OrientationYawAccuracy`. `Heading` is deprecated.
  - `ARAnchorManager` extensions: `AddAnchor(lat, lng, alt, eunRotation)` (WGS84), `ResolveAnchorOnTerrainAsync(...)`, `ResolveAnchorOnRooftopAsync(...)`. Promises are yieldable; read `.State` and `.Result`.
- Player settings: no official page was found. The only verified item is target SDK 37.

## C. Official sample
- "Geospatial Sample" (`Samples~/Geospatial`), scene `GeospatialArf6.unity`. It shows Terrain anchors, a VPS check and the geospatial pose. Import it from Package Manager > ARCore Extensions > Samples.
- There is also a "Persistent Cloud Anchor Sample".

## D. Android XR
- Unity packages:
  - **Unity OpenXR: Android XR** (`com.unity.xr.androidxr-openxr` 1.1.0) covers the AR Foundation basics: planes, anchors, raycasts, occlusion.
  - **Android XR Extensions for Unity** (Google) adds the **"Android XR: Geospatial"** feature (`XRGeospatialManager`, OpenXR `XR_ANDROID_geospatial`), Google Cloud auth, and geospatial and surface anchors.
  - Google recommends URP + Vulkan.
- Jetpack XR: ARCore for Jetpack XR exposes geospatial pose and anchors. Its Geospatial page applies to wired XR glasses and audio/display glasses.
- Which tools target which devices:

  | Device class | Tools |
  |---|---|
  | Headsets and wired XR glasses | Jetpack XR, **Unity**, OpenXR, WebXR |
  | Audio and display glasses | **Jetpack XR only** (Compose Glimmer). No Unity. |

- Devices:

  | Device | Status |
  |---|---|
  | Samsung Galaxy XR headset | Out since 2025-10-21, $1,799 |
  | XREAL Aura wired glasses | Orders since 2026-10-28 (US, CA, KR, then JP), from $1,099 |
  | Gentle Monster / Warby Parker AI glasses | In stores 2026-12-10, from $395–449. Camera and audio, no display. |
  | Display glasses | Announced, no date |

- Porting the student project to a headset or XREAL Aura: swap ARCore XR Plugin + ARCore Extensions for OpenXR + Android XR Extensions, replace `AREarthManager` and the anchor calls with `XRGeospatialManager`, and switch input from touch to hands or eyes. There is no Unity route to AI/display glasses.
