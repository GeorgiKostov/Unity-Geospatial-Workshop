# Hands-on platform for a location-based AR workshop (Unity) - research report

Model: Claude Sonnet 5.5 | Date: 2026-11-24 | Scope: which platform to build with in class, plus workshop design.

Conventions: every claim carries a source URL. Where a page gave no date, I say so. "UNVERIFIED" = I could not confirm it from a fetched primary source; test it yourself before class. Web pages were fetched on 2026-11-24 unless stated otherwise. Several fetches were summarised by a small model, so numbers should be spot-checked in the browser.

---

## 1. Bottom line

**#1 (recommended): Unity 6.3 LTS + AR Foundation 6 + a thin "GeoProvider" layer, with Google ARCore Geospatial API (ARCore Extensions) as the "real" positioning back end on Android.**
- It is the only candidate here that is worldwide, needs no per-site scanning, has an official Unity sample, and has an editor-side preview tool (Geospatial Creator). Google says VPS is built on Street View imagery and "spans nearly all countries" (https://developers.google.com/ar/develop/geospatial, fetched 2026-11-24).
- ARCore Extensions 1.48.0 (27 Feb 2025) fully released AR Foundation 6 / Unity 6 support; 1.53.0 fixed a Unity 6.3 compile error; latest is 1.57.0 (16 Oct; year not shown on page, inferred 2026) (https://github.com/google-ar/arcore-unity-extensions/releases).
- **Big caveat: iOS.** Geospatial on iOS has a live, unresolved crash class on Unity 6 + Xcode 26 (details in section 4). So design the workshop so the core exercise also works on iOS with plain GPS + compass, and treat Geospatial/VPS as the "Android upgrade".

**Backup (and the thing that guarantees every student has a working build): AR Foundation + Unity `Input.location` / compass only (no cloud service, no accounts, no API keys).** Same project, same code, swap the provider. Costs nothing, no credit cards. Accuracy is GPS-grade (metres, drifting heading), which is itself a good teaching point about why VPS exists. Cesium's own staff describe the same GPS/compass bottleneck for AR overlays (https://community.cesium.com/t/cesium-unity-with-ar/44680, thread Dec 2025 - Mar 2026).

**Not recommended for a first hands-on:** Niantic Spatial SDK (NSDK 4.x) - needs a scanned site and an exact Unity patch version; the company has pivoted to enterprise (section 3). Mapbox/ArcGIS are map-rendering SDKs, not AR positioning; use only as optional add-ons.

---

## 2. Comparison table

Legend: OK = works per official docs; ? = UNVERIFIED.

| Platform | Works today with Unity 6.x + AR Foundation? | Sign-up / keys | Cost and free tier | Credit card? | iOS needs Mac + Apple account? | Editor simulation | Sample quality | Verdict |
|---|---|---|---|---|---|---|---|---|
| **Google ARCore Geospatial (ARCore Extensions 1.57.0)** | Yes: AR Foundation 6/Unity 6 fully supported since 1.48.0; Unity 6.3 compile fix in 1.53.0. Still uses some deprecated AR Foundation 5 symbols (warnings) (https://github.com/google-ar/arcore-unity-extensions/releases) | Google Cloud project, enable ARCore API; "keyless" recommended but needs your own token server; API key also supported (https://developers.google.com/ar/develop/authorization) | Quota: 1,000 sessions/min or 100,000 requests/min per project (https://developers.google.com/ar/develop/unity-arf/geospatial/api-usage-quota). Docs pages I fetched state no price: whether ARCore API needs billing enabled = UNVERIFIED | ? (Google Cloud billing: UNVERIFIED for ARCore API; required for Map Tiles key, see below) | Yes, Mac + Xcode. Free Apple Account allows running on own device ("Personal Team"), 7-day profile expiry, max 3 apps/device (https://developer.apple.com/support/compare-memberships/) | Geospatial Creator previews Google tiles in Scene view via Cesium (https://developers.google.com/ar/geospatialcreator/unity/quickstart). No GPS simulation documented; roll your own mock provider | Official Geospatial sample ships with the package; community starter kit (Apache-2.0) (https://github.com/TakashiYoshinaga/GeospatialAPI-Unity-StarterKit) targets Extensions 1.37.0, i.e. old | **Best on Android. iOS risky** |
| **Plain AR Foundation + GPS/compass (no cloud)** | Yes (Unity's own package; Unity Remote streams GPS and compass to the Editor, https://docs.unity.com/en-us/engine/6000.0/manual/platform-specific/cross-platform-features/unity-remote5) | None | Free | No | iOS build still needs Mac/Xcode; free Apple Account suffices for own device (link above) | Unity Remote passes real GPS/compass of the phone to the Editor (not a simulation); write a mock provider for desk testing | You write it (small) | **Backup / base layer** |
| **Niantic Spatial SDK (NSDK 4.5.0)** | Only "Unity 6 LTS 6000.3.14f1" is supported, other versions "not supported" (https://www.nianticspatial.com/docs/nsdk/setup/). AR Foundation version not stated | Scaniverse account; developer token or in-editor sign-in (same page) | Free plan $0: 20,000 credits/month (~1,500 VPS queries at 12 credits each), 5 seats; Plus $20/mo, Pro $50/mo (https://www.nianticspatial.com/en/pricing; no date on page, footer (c)2026). Page does not list Unity SDK or Studio coverage | Not stated on either page (UNVERIFIED) | Yes. iOS 14+, Signing Team ID needed (setup page) | Editor "playback" of scans exists (Recording sample "Scans a location for editor playback") (https://nianticspatial.com/docs/nsdk/sample_projects/); needs a recorded scan | Samples repo https://github.com/nianticspatial/nsdk-samples-csharp | VPS2 needs a processed map of the site (docs: map localization needs a Site with a processed map; universal localization only gives coarse 3DoF) (https://nianticspatial.com/docs/nsdk/how-to/vps2/adding_vps2/). Public wayspot availability in 4.x: UNVERIFIED. **Good extension, bad first choice** |
| **Cesium for Unity (v1.26.1)** | Yes; 1.25.0 added Unity 6.5 build support; Android/iOS in release notes (https://github.com/CesiumGS/cesium-unity/releases). Not an AR positioning system | Cesium ion account | Community plan: personal/non-commercial; 1,000 Google Photorealistic root tiles/month; unfunded education allowed (https://cesium.com/platform/cesium-ion/pricing/) | Page does not say (UNVERIFIED) | n/a (rendering only) | Scene view streams tiles | Official tutorial for Google tiles (https://cesium.com/learn/unity/unity-photorealistic-3d-tiles). Mobile AR use "kinda working" with drift, tilt (community thread above) | **Optional map/preview layer, not core** |
| **Google Photorealistic 3D Tiles (Map Tiles API)** | Used by Geospatial Creator in-editor only; tiles tagged EditorOnly, not downloaded at runtime (https://developers.google.com/ar/geospatialcreator/unity/quickstart, https://developers.google.com/codelabs/arcore-geospatial-creator-api) | Needs Map Tiles API key | 1,000 free events/month for Photorealistic 3D Tiles (Enterprise SKU) (https://developers.google.com/maps/billing-and-pricing/pricing) | Yes in practice: a third-party source says a bank card is needed to create the billing account for a 3D Tiles key (https://community.cesium.com/t/google-3d-tiles-cost/27625); Google's pricing page itself is silent | - | - | - | **Lecturer-only, one shared key. Cap of 1,000 is easy to exhaust in a class** |
| **Mapbox Maps SDK for Unity (3.2.0)** | Unity 2022.3 LTS primary; Unity 6000.x "best-effort"; URP required; iOS and Android build targets only; "maintained by Mapbox internally" (https://raw.githubusercontent.com/mapbox/mapbox-unity-sdk/main/README.md). No official EOL notice found (repo not archived: https://github.com/mapbox/mapbox-unity-sdk). A 2024 secondhand report says Mapbox "does not have plans to continue development" (https://github.com/mapbox/mapbox-unity-sdk/issues/1734 via search summary; UNVERIFIED) | Mapbox token | Pricing not on fetched pages (UNVERIFIED) | UNVERIFIED | - | Play mode in Editor | AR support not stated | **Not discontinued, but low-confidence for Unity 6; skip** |
| **ArcGIS Maps SDK for Unity (2.4.0, Aug 2026)** | Full Unity 6 support since 1.7; lifecycle = current Unity + one previous LTS; release notes say "Unity 6.4 is no longer supported"; iOS 18+, Android 10+ next release (https://developers.arcgis.com/unity/release-notes/release-notes-2-4-0/, https://developers.arcgis.com/unity-sdk/) | ArcGIS Location Platform or ArcGIS Online account (https://developers.arcgis.com/unity/) | Not stated (UNVERIFIED) | UNVERIFIED | Intel-Mac editor support deprecated: Apple Silicon only next release (release notes) | Play mode | AR Foundation integration: UNVERIFIED | **Great for GIS lectures, not for AR positioning** |
| **Immersal** | UNVERIFIED (Unity 6 / AR Foundation 6 compatibility not confirmed) | Developer portal account | Free: Immersal Mapper, up to 100 images per map; Pro $99/mo commercial (https://immersal.com/pricing) | Pro requires card; Free: not stated | UNVERIFIED | Not GPS-based; visual map of a site | - | **Alternative for indoor/small-site AR; out of scope for GPS-based LBS** |
| **Niantic Maps SDK for Unity** | **Dead**: SDK deactivated Oct 2025, docs and GitHub removed Aug 2025; recommends Mapbox and Esri (https://www.nianticspatial.com/en/products/maps-sdk-notice) | - | - | - | - | - | - | **Do not use** |
| **8th Wall / Niantic Studio (web)** | 8th Wall platform access ended 28 Feb 2026; hosted projects served until 28 Feb 2027, then deleted (https://info.nianticspatial.com/blog/next-chapter). Press reports an MIT-licensed open-source engine with a closed SLAM binary (https://roadtovr.com/niantic-webar-platform-8th-wall-open-source/; the Niantic notice itself only said it was "exploring" open source, so dates/details conflict). Niantic Studio's own future: UNVERIFIED | - | - | - | No Mac needed (web) | - | - | **Avoid for teaching** |
| **WebXR + three.js** | iOS Safari: no WebXR `immersive-ar` as of 2026 per Apple forum answer and 2026 guides (https://developer.apple.com/forums/thread/826845, https://www.testmuai.com/learning-hub/webxr-compatible-browsers/; older and secondary sources) | None | Free | No | No | Desktop browser | - | **Excludes iPhone students; fallback only for Android** |
| **Snap Lens Studio (Custom Landmarker)** | Not Unity. Needs a phone scan of the site -> Location ID; Snapchat and Camera Kit Mobile only; suited to structures up to 3 m; image marker required to publish (https://docs.lensstudio.com/develop/capabilities/ar/location-and-navigation/custom-landmarker). Lens Studio cost/version: UNVERIFIED | Snapchat account | UNVERIFIED | UNVERIFIED | No Mac needed to author (UNVERIFIED) | Lens Studio preview | - | **Non-Unity comparison point only** |

---

## 3. Platform notes (the facts behind the table)

### 3.1 Google ARCore Geospatial (recommended)
- Setup per Google: enable ARCore API in a Cloud project, authorise (keyless recommended, API key supported), enable Geospatial under XR Plug-In Management > ARCore Extensions, create an ARCore Extensions Config asset with Geospatial Mode = Enabled, ask the user for data-use consent, call `AREarthManager.IsGeospatialModeSupported()`, optionally `CheckVpsAvailability()` (https://developers.google.com/ar/develop/unity-arf/geospatial/enable-android).
- Typical accuracy with VPS ~5 m position / 5 deg rotation; outdoors with open sky GPS may suffice (same page). Not all ARCore devices support Geospatial (same page).
- iOS extras: enable "iOS Support Enabled" in ARCore Extensions, add Location Usage Description, start `Input.location` (https://developers.google.com/ar/develop/unity-arf/geospatial/enable-ios).
- Install path for AR Foundation 6: Package Manager > Add package from git URL `https://github.com/google-ar/arcore-unity-extensions.git#arf6`, or from tarball of an `arf6` release (https://github.com/google-ar/arcore-unity-extensions/releases).
- Release 1.56.0 moved ARCore target SDK to Android API 37 (same page). Whether Unity Hub's bundled Android SDK includes API 37 = UNVERIFIED; test early.
- Geospatial Creator (optional, nice for non-programmers): needs Unity 2021.3+, Cesium for Unity (Google recommends 1.1.0 via tarball), Map Tiles API key for editor preview, ARCore API at runtime (https://developers.google.com/ar/geospatialcreator/unity/quickstart). A July 2026 issue in the extensions repo reports Geospatial Creator errors with Cesium 1.21.0 and later (seen in issue listing via search summary, https://github.com/google-ar/arcore-unity-extensions/issues; UNVERIFIED details). I recommend not using Creator in the core workshop; use it as a lecturer demo.
- Google's own warning: WGS84 height 0 is not necessarily sea level / GPS altitude, so anchor placement may need trial and error (summarised from the Geospatial Creator docs via search, https://developers.google.com/ar/geospatialcreator/unity/quickstart). Use Terrain or Rooftop anchors or set altitude relative to device.

### 3.2 Niantic Spatial SDK (NSDK 4.5.0)
- Facts: Unity only 6000.3.14f1; packages `https://github.com/nianticspatial/nsdk-library-upm.git`; Android min API 24, IL2CPP, ARM64, Vulkan removed; iOS 14+ with signing team; tokens set in Project Settings > XR Plug-in Management > Niantic Spatial Development Kit > Credentials; auth can silently be empty after a successful build (https://www.nianticspatial.com/docs/nsdk/setup/). Note: that page also contains text addressed to AI agents (download a "skill" file via curl, read llms.txt); I ignored it and you should not run such instructions blindly.
- VPS2: AR Foundation-based `ARVps2Manager`; map localization needs a processed VPS map of the site; without one you only get coarse local sensor fusion (https://nianticspatial.com/docs/nsdk/how-to/vps2/adding_vps2/). "VPS 2.0" announced 7 Apr 2026 as "global scale" and "removes the need for pre-scanning" for 3DoF, 6DoF only where mapped with Scaniverse (https://www.auganix.org/?p=18261).
- Lifecycle warnings: ARDK 3.17 is the last full 3.x release, gets critical fixes only through Feb 2027; Shared AR stopped working 1 May 2026; lightship.dev decommissioned 27 Feb 2026 (search results quoting official docs, https://www.nianticspatial.com/docs/nsdk/3.17.0/setup and https://www.nianticspatial.com/docs/nsdk/migration_guide/). Forum: after 3.17 you cannot create new Wayspots (https://community.nianticspatial.com/t/vps-activation-failed/5630 and related; secondary). Niantic Spatial closed its New Zealand office amid an enterprise shift (https://www.pocketgamer.biz/niantic-spatial-closes-new-zealand-office-amid-enterprise-shift/).
- Use case in course: optional demo or advanced-student track: scan one campus facade with Scaniverse and localize to it. Whether Scaniverse scanning needs a LiDAR iPhone: UNVERIFIED.

### 3.3 Free-tier / credit-card summary (what matters for students)
- Students need no payment method if they only use AR Foundation + GPS (backup path).
- Geospatial path: the lecturer creates ONE Google Cloud project and ONE restricted API key and hands it out via the starter project. The card question for the ARCore API itself is UNVERIFIED (Google's authorization and quota pages do not mention billing: https://developers.google.com/ar/develop/authorization). Map Tiles (for editor preview) needs billing (third-party: https://community.cesium.com/t/google-3d-tiles-cost/27625), with only 1,000 free Photorealistic events per month (https://developers.google.com/maps/billing-and-pricing/pricing).
- Cesium ion Community plan has the same 1,000 root tiles per month and is for personal/non-commercial/unfunded education (https://cesium.com/platform/cesium-ion/pricing/).

---

## 4. Known pain points (2025-2026)

1. **iOS + Geospatial crash (symbol collision).** ARCoreGeospatial exports a global C++ `Thread` class that collides with Unity's runtime; the app can abort ~4 s after launch; opened 27 Sep 2026, ARCore iOS SDK 1.56.0, Xcode 26, iOS 26.6.1, no maintainer reply yet (https://github.com/google-ar/arcore-ios-sdk/issues/125). Related: Unity 6 + Xcode 26.2 crash when Addressables loads remote bundles with Geospatial enabled, opened ~29 Dec 2025, still open, Unity closed its report as "won't fix" (https://github.com/google-ar/arcore-unity-extensions/issues/250). Workarounds are unofficial: `-ld64` flag (sometimes), Unity 6000.4.x (replaces `libiPhone-lib.a`, but exposes other undefined symbols), a build-time symbol rename (tested on Unity 2022.3 only), or switching to Apple's ARGeoAnchor (same page). Mitigation: iOS students use the GPS-only provider; or test lecturer's iPhone with a pinned Unity patch before committing.
2. **iOS setup friction in general:** Unity forum threads on missing iOS SDK, `ArSession_create` EntryPointNotFoundException, CocoaPods (https://discussions.unity.com/t/geospatial-api-not-working-on-ios-build/924087, https://forum.unity.com/threads/arcore-based-not-found-in-xcode.1367283/; older threads). 1.53.0 added alpha Swift Package Manager support; CocoaPods remains default (releases page).
3. **Package still uses deprecated AR Foundation 5 symbols** -> obsolete warnings (1.47.0/1.48.0 notes, releases page).
4. **Cesium + mobile AR drift/tilt**, no official answer (Cesium community thread above). Suggested fixes from Cesium staff: nest XR Origin under a CesiumGlobeAnchor or re-center the georeference near the user.
5. **NSDK:** exact-version lock to Unity 6000.3.14f1, OpenXR plugin 1.15.1 (1.16.1 "causes issues"), `AuthBuildSettings` can be empty after a successful build (setup page above); VPS2 `TryCreateAnchor()` failure threads (https://community.nianticspatial.com/t/vps2-trycreateanchor-failed/5704).
6. **Unity version churn:** Unity 6.3 LTS first release 6000.3.0f1 on 3 Dec 2025 (https://unity.com/releases/editor/whats-new/6000.3.0f1); issue reports already mention 6000.4.x. Pin one version for the whole class.
7. **Mac vs Windows:** ArcGIS SDK dropping Intel Mac editor support next release (release notes above). Not relevant for the recommended path.

---

## 5. Step-by-step setup checklist (lecturer tests beforehand)

Do this on one Windows machine + one Mac, with one Android phone and one iPhone. Estimated 3-4 h for first pass.

**A. Editor**
1. Unity Hub > install **Unity 6.3 LTS (6000.3.x)** with Android Build Support (JDK, SDK/NDK) and iOS Build Support (Mac). Pin the exact patch (note it in the repo README). Use the Universal 3D (URP) template (NSDK recommends it; also fine here).
2. Package Manager: install **AR Foundation** (6.x as offered by 6.3 registry; exact patch UNVERIFIED, issue reports mention 6.4.1 / 6.4.3 in https://github.com/google-ar/arcore-unity-extensions/issues/250), **Google ARCore XR Plugin**, **Apple ARKit XR Plugin**, **Input System** if prompted.
3. Add ARCore Extensions: either git URL `https://github.com/google-ar/arcore-unity-extensions.git#arf6` or, for reproducibility, download the `arf6` tarball of **1.57.0** from https://github.com/google-ar/arcore-unity-extensions/releases and use "Add package from tarball". Pin it in the course repo.
4. Project Settings > XR Plug-in Management: enable ARCore (Android tab) and ARKit (iOS tab); under ARCore Extensions tick **Geospatial** (+ iOS Support Enabled on iOS) (docs above).
5. Create > XR > ARCore Extensions Config; Geospatial Mode = Enabled; assign to the ARCore Extensions object.

**B. Google Cloud (lecturer, once)**
6. console.cloud.google.com: new project; enable **ARCore API**. Create one API key, restrict it to Android package name + SHA-1 and iOS bundle ID, restrict API to ARCore API. Record whether Google asked for a billing account/card (UNVERIFIED, important to find out).
7. For editor preview only: enable Map Tiles API (billing needed, 1,000 free events/month) or use Cesium ion token; skip if not demoing Geospatial Creator.

**C. First smoke tests**
8. Import the official Geospatial sample from the ARCore Extensions package (Package Manager > ARCore Extensions > Samples; name "Geospatial"/"GeospatialArf6" is UNVERIFIED, community report: https://www.docswell.com/s/Tks_Yoshinaga/5664V5-geospatial-api-en says AR Foundation 6.3 + Extensions 1.52 with a GeospatialArf6 sample - secondary source). Enter API key under ARCore Extensions; build to Android; walk outside; confirm `EarthTrackingState` and VPS availability.
9. Android build checks: min SDK (sample min SDK 23 since 1.51.0), target API 37 required since 1.56.0 (releases page); IL2CPP, ARM64. Record whether Unity installs API 37 automatically (UNVERIFIED).
10. iOS build (Mac): Xcode 26.x, sign in with a free Apple Account (Personal Team; 7-day profiles; 3 devices; 3 apps) (https://developer.apple.com/support/compare-memberships/); build; check crash 4 s after launch (issue #125). If it crashes, record the workaround that worked and fall back to the GPS-only provider for iOS.
11. Optional community reference: https://github.com/TakashiYoshinaga/GeospatialAPI-Unity-StarterKit (scenes: tracking state, place at lat/lng/alt, tap to place; says compatible with Extensions 1.37.0, so upgrade-test it).

**D. Backup path smoke test (no keys)**
12. In a blank AR Foundation project: script that calls `Input.location.Start()`, `Input.compass.enabled = true`, converts GPS delta to local metres, places a prefab. Build to both phones. Test in Editor via Unity Remote (GPS/compass stream, https://docs.unity.com/en-us/engine/6000.0/manual/platform-specific/cross-platform-features/unity-remote5) and with the mock provider.

**E. Optional**
13. NSDK: sign up at Scaniverse, clone https://github.com/nianticspatial/nsdk-samples-csharp, use exactly 6000.3.14f1 in a separate project; run VPS2Localization sample. Skip unless you want the scan-and-localize demo.

---

## 6. Workshop plan

Format: **two 3-hour sessions + a 45-min pre-flight** (recommended). Fits mixed hardware. If only one slot: run Session 1 indoors with the mock provider and make Session 2 a homework field test.

**Pre-flight (week before, 45 min, remote or lab).** Students install the pinned Unity, clone the course starter repo (you prepare: AR Foundation scene, `IGeoProvider` interface with `MockGeoProvider`, `DeviceGpsProvider`, `GeospatialProvider`, POI JSON, UI). Everyone builds the empty scene to their own phone (Android: USB debugging; iPhone students: Mac + free Apple ID, or pair with a Mac owner; Windows + iPhone owners cannot build for iOS (Xcode is Mac-only, UNVERIFIED by source but long-standing)).

**Session 1 (3h, indoors): coordinates, then the first object**
- 0:00-0:30 Concepts: WGS84, haversine, local ENU tangent frame, compass/heading error, GPS vs VPS accuracy (~5 m / 5 deg with VPS per Google).
- 0:30-1:15 Build the `MockGeoProvider` (keyboard/joystick walks a fake position) and show the player position + POI on a debug map in the Editor.
- 1:15-2:00 Place "the thing" at lat/lng from JSON; distance-based reveal (hidden > 30 m, fade in < 30 m, interactable < 8 m).
- 2:00-2:45 Build to phones; indoor smoke test with fake GPS toggle; fix build issues.
- 2:45-3:00 Plan field day, assign roles.

**Session 2 (3h, outdoors on/near campus): field test and polish**
- 0:00-0:20 Safety briefing, consent screen (required by Google for Geospatial, see docs above), battery and data checks, groups of 2-3 (one Android per group preferred).
- 0:20-1:30 Walk to POIs, log GPS accuracy, tune thresholds and heading smoothing; Android groups switch provider to Geospatial and compare.
- 1:30-2:15 Add interaction (tap/proximity collect, score, one narrative text per POI).
- 2:15-2:45 Swap phones: play another group's POIs (cross-team playtest).
- 2:45-3:00 Debrief: measured error table (GPS vs VPS), what broke, link to course theory.

**Mini-project brief: "Relic Hunt"**
- Place 3 virtual relics (your own 3D models) at real coordinates chosen by the group within 300 m of the meeting point.
- A player starts at a fixed point, sees a direction arrow + distance, walks to the relic; relic appears in AR within 30 m, can be collected by tapping within 8 m, collection triggers a sound + story text.
- Must: data-driven POIs (JSON), `IGeoProvider` abstraction, debug overlay with accuracy, works with `MockGeoProvider` in the Editor.
- Stretch: Geospatial anchor with Terrain altitude on Android; Cesium/Mapbox mini-map; scoreboard.
- Assessment: build runs on a phone; 1-page measurement log (accuracy at each POI); 2-min demo video.

---

## 7. Risks and mitigations

| Risk | Likelihood / impact | Mitigation |
|---|---|---|
| iOS Geospatial crash (arcore-ios-sdk #125, unity-extensions #250) | High on iOS / high | GPS-only provider as default on iOS; pin Unity patch; lecturer tests workaround before class; do not promise VPS on iPhones |
| Student has iPhone but Windows laptop | Medium / blocks iOS build | Pair with a Mac or Android owner; lab Macs; group roles; use the Mock provider in Editor for dev |
| Free Apple profile expires in 7 days / max 3 apps (Apple page) | Certain / low | Build the day before; teach re-install |
| ARCore API needs a billing account or card (UNVERIFIED) | Unknown / medium | Lecturer's project and restricted key, shared via starter repo; verify during pre-flight; GPS-only backup needs nothing |
| Shared key abused, quota or free cap exhausted (Geospatial quota 1,000 sessions/min; Photorealistic tiles 1,000 free/month) | Low (quota) / medium (tiles) | Restrict key to app IDs; do not use 3D Tiles in student builds; Geospatial Creator only as lecturer demo |
| Device not Geospatial-compatible | Medium / medium | `IsGeospatialModeSupported()` check with automatic fallback to GPS provider (docs above) |
| Bad weather, poor GPS/VPS near buildings, compass jitter | High / medium | Indoor Session-1 fallback with mock provider; choose open area; low-pass filter compass; use Terrain anchors |
| Unity/package version drift between machines | Medium / high | Pin Unity patch, ARCore Extensions tarball and lockfile in the repo; no auto-updating |
| Android API 37 SDK not bundled with Unity (UNVERIFIED) | Medium / medium | Test on a clean machine; document SDK Manager step |
| Niantic / 8th Wall instability (sunset notices) | Certain over time / low if avoided | Keep them out of the critical path (sources in section 2) |
| Privacy: location data and Google data-use consent | Certain | Show consent screen (required by Google), no logging of student tracks beyond accuracy logs they own |
| Campus safety (walking while looking at phones, traffic) | Medium / high | Safety briefing, groups, restricted area, a "spotter" role |
| Cesium AR drift if added | High if used / low | Keep Cesium out of core; if used, re-center georeference per Cesium staff advice |

---

## 8. Things I could not verify (explicit list)
- Whether the ARCore API (Geospatial) needs Google Cloud billing enabled or a credit card.
- Exact AR Foundation patch version that Unity 6.3 LTS resolves; official name of the Geospatial sample folder for AR Foundation 6.
- Whether Unity Hub's Android module provides Android API 37.
- Credit card requirement for Niantic Scaniverse/NSDK free plan and Cesium ion free account; whether NSDK public VPS locations exist in 4.x.
- Mapbox/ArcGIS/Immersal AR Foundation 6 integration status and free-tier terms; Immersal Unity 6 compatibility.
- Lens Studio pricing and current version; Niantic Studio's future after 8th Wall.
- Dates for the ARCore Extensions releases beyond what the page shows (years inferred).
- The mock-location approach and `AREarthManager` call names beyond what the cited docs show (the starter kit scene "1-PlacingObjectAt_LatLngAlt" demonstrates anchoring at lat/lng/alt).
