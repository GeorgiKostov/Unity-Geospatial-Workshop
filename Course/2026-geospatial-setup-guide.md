# Geo Monsters: ARCore Geospatial setup guide (WS 2026/27)

A step-by-step guide to building a location-based AR game in Unity with Google ARCore Geospatial. At the end you have an Android APK where you:

1. walk around a real map with monsters around you,
2. switch to AR and see the monsters standing at their real GPS coordinates,
3. tap them to catch them.

The finished demo project is [`GeospatialDemo/`](../GeospatialDemo). Part A runs it, Part B rebuilds it from an empty project, Part C explains what each piece does, and Part D sets up the Google Cloud key.

Checked on 2026-12-04 with Unity **6000.5.4f1**, AR Foundation **6.7.1**, ARCore XR Plugin **6.7.1** and ARCore Extensions **1.57.0**.

---

## 🧭 What ARCore Geospatial gives you

| Feature | What it does | Game idea | In the demo |
|---|---|---|---|
| **Earth / VPS localization** | Combines GPS, compass and the camera image matched against Street View. Typically about 1–5 m and a few degrees of heading, where VPS is available. | Content that stays on the exact same spot for everybody. | EARTH tab |
| **VPS availability check** | Asks Google whether Street View localization exists at a lat/lng. | Fall back to GPS-only quests where there is no coverage. | EARTH tab, CHECK VPS |
| **WGS84 anchor** | Pins content at lat/lng plus an absolute altitude above the ellipsoid. | Drones or rings floating at a fixed height. | MONSTERS / PLACE: WGS84 |
| **Terrain anchor** | Pins content at lat/lng on the ground. Google supplies the ground height. | Treasure chests and NPCs on the footpath. | MONSTERS / PLACE: TERRAIN (default) |
| **Rooftop anchor** | Pins content on top of the building at lat/lng, or on the ground if there is no building. | A boss on the university roof. | MONSTERS / PLACE: ROOFTOP |
| **Streetscape Geometry** | Low-poly meshes of buildings and terrain within about 100 m. | Occlusion, physics, hiding behind real corners. | STREETSCAPE tab, MESH |
| **Geospatial Depth** | Extends depth occlusion with Streetscape meshes. | Distant creatures disappearing behind buildings. | STREETSCAPE tab, DEPTH (supported phones) |
| **Scene Semantics** | Labels every camera pixel: sky, building, tree, road, person… | Replace the sky, spawn only on sidewalks. | SEMANTICS tab (supported phones) |
| **Cloud Anchors** | Uploads a spot the camera learned; other phones resolve it by id. No Street View needed. | Shared indoor treasure, two-player hide and seek. | CLOUD tab |
| **Recording & Playback** | Records camera and sensors to MP4 and replays it as if live. | Debug outdoor sessions at your desk. | RECORD tab |
| Geospatial Creator | Place anchors in the Unity editor on Google's 3D city model. | Author a campus route at your desk. | **No: blocked in Austria** (Google 3D Tiles return 403 for EEA-billed projects since 8 Jul 2025) |

**Map:** Geospatial has no map view of its own. The demo draws a simple OpenStreetMap tile map, which is about 100 lines of Web Mercator maths with no SDK. Mapbox or ArcGIS could replace it later.

---

## ✅ Requirements

| What | Detail |
|---|---|
| Unity | **6000.5.4f1** with **Android Build Support** (tick OpenJDK and Android SDK & NDK Tools in Unity Hub). Unity lists 6.5 as out of support; 6000.6.x should also open the project but is untested here. |
| iOS Build Support | **Not needed.** ARCore Extensions 1.57 does not compile without it, so the demo contains a patched copy of the package (see B3). |
| Phone | Android 10+ on the [ARCore supported devices list](https://developers.google.com/ar/devices), with *Google Play Services for AR* installed or updated from the Play Store. |
| Google account | To create the Google Cloud project and API key (Part D). |
| Outdoors | VPS needs buildings and streets in view. Indoors you only get the GPS fallback. |

---

# Part A: run the finished demo (about 15 minutes)

1. **Get the project.**
   ```powershell
   git clone https://github.com/GeorgiKostov/SCLocationCourse.git
   ```
   ```powershell
   git -C SCLocationCourse checkout ws2026
   ```
2. **Open it.** Unity Hub → *Add* → `SCLocationCourse/GeospatialDemo` → open with 6000.5.4f1. The first import takes a few minutes.
3. **Switch to Android.** *File → Build Profiles → Android → Switch Platform*.
4. **Add the ARCore API key** (Part D below). Without a key the app still runs, but it only uses GPS.
5. **Run the setup menu.** *Geo Monsters → 1. Configure project settings*, then *Geo Monsters → 2. Rebuild demo scene*.
6. **Build.** Plug in the phone with USB debugging on, then *Geo Monsters → 3. Build APK*. The APK lands at `GeospatialDemo/Builds/GeoMonsters.apk`. Install it:
   ```powershell
   & "C:\Program Files\Unity\Hub\Editor\6000.5.4f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe" install -r SCLocationCourse\GeospatialDemo\Builds\GeoMonsters.apk
   ```
   Build with the menu, not *File → Build Profiles → Build And Run*: only *3. Build APK* blanks the API key in the settings file again afterwards. If you do use Build And Run, clear the key in the ARCore Extensions settings before you commit.
7. **Play outside.** Allow camera and precise location. Start in the **EARTH** tab and point at buildings until it shows **Good** or **Excellent** (the **i** button, top right, opens the debug panel with `Earth: Enabled / Tracking`). Then open **MONSTERS**, walk within about 80 m of a monster and tap **AR VIEW**.

**Editor test without a phone:** press Play. The editor mock puts you at Karlsplatz, Vienna. W/S walks, A/D moves sideways, Q/E turns. AR does not run in the editor, but the map, spawning and UI all do.

---

# Part B: from an empty project, step by step

This is what `GeoMonstersSetup.cs` automates. Do it by hand once and you know where every setting lives.

### B1. Create the project
1. Unity Hub → *New project* → **Universal 3D** or **3D (Built-in)**. The demo uses Built-in for simplicity. With URP, step B7 is extra.
2. *File → Build Profiles → Android → Switch Platform*.

### B2. Install AR Foundation and the ARCore plug-in
*Window → Package Manager → + → Install package by name*:

| Package | Version |
|---|---|
| `com.unity.xr.arfoundation` | 6.7.1 |
| `com.unity.xr.arcore` | 6.7.1 (must match AR Foundation exactly) |

Unity asks to enable the new Input System. Say **Yes**, then set *Project Settings → Player → Other Settings → Active Input Handling* to **Both**. AR Foundation's camera driver needs the new system; the demo's tap code uses the old one.

### B3. Install ARCore Extensions (Geospatial)
*Package Manager → + → Install package from git URL*:
```
https://github.com/google-ar/arcore-unity-extensions.git#arf6
```
Alternatively, download `arcore-unity-extensions-1.57.0-arf6.tgz` from [GitHub releases](https://github.com/google-ar/arcore-unity-extensions/releases) and use *Install package from tarball*.

> ⚠️ **Known bug in 1.57.0 (Dec 2026).** If the iOS Build Support module is not installed, you get:
> `IOSPostProcessBuild.cs: The type or namespace name 'iOS' does not exist in the namespace 'UnityEditor'`.
> There are two fixes:
> - **(a)** Install *iOS Build Support* in Unity Hub (Installs → ⚙ → Add modules). It's free and about 1 GB.
> - **(b)** Embed the package: copy `Library/PackageCache/com.google.ar.core.arfoundation.extensions@…` to `Packages/com.google.ar.core.arfoundation.extensions`, remove the git line from `Packages/manifest.json`, and wrap `Editor/Scripts/Internal/IOSPostProcessBuild.cs` in `#if UNITY_IOS … #endif`.
>
> The demo uses (b). Embedding also pins the version, so a Google update can't break the class mid-semester.

### B4. XR Plug-in Management
*Edit → Project Settings → XR Plug-in Management* → **Android tab** → tick **Google ARCore**.

### B5. ARCore Extensions project settings
*Project Settings → XR Plug-in Management → ARCore Extensions*:
- **Android Authentication Strategy:** `API Key` for class use, or `Keyless` (see Part D).
- **Android API Key:** paste the key. ⚠️ This is saved in `ProjectSettings/ARCoreExtensionsProjectSettings.json`. Our repo is **public**, so never commit a key. Use the environment variable route from Part D.
- **Optional Features → Geospatial:** ✔. This adds `play-services-location` and the location permission to the build.
- **Optional Features → Cloud Anchors:** ✔. Needed for the CLOUD tab; if the config asset (B8) enables Cloud Anchors and this is off, the build fails.
- **iOS Support Enabled:** leave off.

### B6. Player settings (Android tab)

| Setting | Value | Why |
|---|---|---|
| Other Settings → Scripting Backend | **IL2CPP** | ARCore needs 64-bit |
| Target Architectures | **ARM64** only | |
| Minimum API Level | **29** (Android 10) | ARCore Geospatial needs 24+. 29 also allows Vulkan later. |
| Graphics APIs | untick *Auto*, use **OpenGLES3** only | Safest with ARCore. Vulkan works on newer devices. |
| Application Entry Point | **Activity** (untick GameActivity) | Per Google's ARF6 guide |
| Internet Access | **Require** | Map tiles + Geospatial |
| Package Name | e.g. `com.yourname.geomonsters` | Needed for Keyless auth and API key restriction |
| Default Orientation | Portrait | |

### B7. URP only: AR background
If you picked URP, open your *Universal Renderer Data* asset → **Add Renderer Feature → AR Background Renderer Feature**. Without it, the camera image is black.

### B8. ARCore Extensions config asset
*Project window → Create → XR → ARCore Extensions Config*:
- **Geospatial Mode:** Enabled
- **Streetscape Geometry Mode:** Enabled
- **Cloud Anchor Mode:** Enabled (for the CLOUD tab)
- **Semantic Mode:** leave Disabled. The SEMANTICS tab turns it on at runtime, only while the tab is open.

### B9. Scene
1. Delete the default *Main Camera*.
2. *GameObject → XR → AR Session*.
3. *GameObject → XR → XR Origin (Mobile AR)*. This creates the camera with `ARCameraManager`, `ARCameraBackground` and a `TrackedPoseDriver`. Set the camera's **Far Clip Plane to 1000**, because monsters can be about 80 m away.
4. On **XR Origin**, *Add Component*: `AR Anchor Manager`, `AR Raycast Manager`, `AR Plane Manager`, `AR Earth Manager`, `AR Streetscape Geometry Manager`. On the Main Camera add `AR Occlusion Manager` (disabled; the STREETSCAPE tab turns it on).
5. *GameObject → Create Empty* named **ARCore Extensions**, then *Add Component → ARCore Extensions*, `AR Semantic Manager`, `AR Recording Manager` and `AR Playback Manager`. Drag in **Session** (AR Session), **Origin** (XR Origin), **Camera Manager** (the Main Camera) and **ARCore Extensions Config** (the asset from B8).
6. Copy `GeospatialDemo/Assets/GeoMonsters/Scripts` and `Shaders` into your project. Create an empty **Showcase** object with `GeoLocationService`, `ShowcaseUI`, `StreetscapeVisualizer`, `ShowcaseContext`, `ShowcaseApp`, then the tabs in the order they appear in the app: `MonstersMode`, `EarthMode`, `PlaceMode`, `StreetscapeMode`, `SemanticsMode`, `CloudAnchorsMode`, `RecordMode`. Fill in `ShowcaseContext` (every manager above, plus a base material and a material with the `GeoMonsters/SemanticOverlay` shader). This is exactly what *Geo Monsters → 2. Rebuild demo scene* does in code.
7. Check B5 and B8 once more: Cloud Anchors must be on in both places. Otherwise the build fails with "AuthenticationModule isn't compatible with the ARCoreExtensionsConfig".

### B10. Build
*File → Build Profiles → Android → Build And Run*.

---

# Part C: how the demo works

```
Assets/GeoMonsters/
  Scripts/Geo/GeoMath.cs              distance, bearing, offset, Web Mercator
  Scripts/Geo/GeoProviders.cs         IGeoProvider + Editor mock / GPS / ARCore Geospatial
  Scripts/Geo/GeoLocationService.cs   picks the best provider every frame; VPS check
  Scripts/Map/SlippyMapView.cs        OpenStreetMap raster tiles in a UI panel
  Scripts/Game/Monster.cs             monster data + procedural monster model
  Scripts/Game/StreetscapeVisualizer.cs  shows Google's building/terrain meshes
  Scripts/UI/ShowcaseUI.cs            whole HUD built from code: tabs, card, buttons, map
  Scripts/Showcase/ShowcaseApp.cs     switches tabs, routes taps, status + debug panel
  Scripts/Showcase/ShowcaseContext.cs every AR manager in one place
  Scripts/Showcase/DemoMode.cs        base class of a tab: Enter / Tick / OnTap / Exit
  Scripts/Showcase/Modes/*.cs         one file per tab (Monsters, Earth, Place, Streetscape,
                                      Semantics, CloudAnchors, Record)
  Shaders/SemanticOverlay.shader      colours the Scene Semantics label image
  Editor/GeoMonstersSetup.cs          menu: configure, rebuild scene, build APK
```

**The fallback chain (`GeoLocationService`):**
1. **ARCore Geospatial** when `EarthState == Enabled`, `EarthTrackingState == Tracking` and accuracy is better than 20 m.
2. Otherwise **phone GPS + compass** (Unity `LocationService`, about 5–20 m).
3. In the editor, the **mock provider** (keyboard).

The game only ever sees `IGeoProvider`. When an SDK dies (and they do, see the graveyard slide), you replace one class.

What each tab shows, in plain words: [2026-geospatial-student-guide.md](2026-geospatial-student-guide.md).

**In AR (`MonstersMode`):**
- **With a Geospatial fix,** every monster within 80 m gets an anchor of the selected type (`ResolveAnchorOnTerrainAsync`, `ResolveAnchorOnRooftopAsync` or `AddAnchor`). The monster model is parented to the anchor, so it stays at its real coordinate while you walk.
- **Without a fix** (indoors, no key, no VPS), the nearest monster is placed 3 m in front of you. This is a classic "encounter" mode, so the demo works anywhere.
- **Tap** a monster to throw a ball at it. The monster shrinks and is caught.

**Reading the debug panel:**

| Line | Meaning |
|---|---|
| `Earth: Enabled / Tracking` | Geospatial works. |
| `Earth: ErrorNotAuthorized` | Key missing or wrong, ARCore API not enabled, or (Keyless) the SHA-1 or package name doesn't match. |
| `VPS here: Available / Unavailable` | Whether Street View localization exists at your GPS position. |
| `Geospatial ±1.2 m, yaw ±2.0°` (yaw = heading) | Good enough to anchor. Above about 10 m, keep scanning buildings. |
| `Nearest: … terrain: Success` | Anchor resolved. `ErrorUnsupportedLocation` means Google has no terrain data there. |

---

# Part D: Google Cloud and the ARCore API key

Do this once per course. The lecturer owns the project and students use one shared key.

> **Status WS 2026 (done 2026-12-04):** project **Spatial Computing WS2026** (`spatial-computing-ws2026`) exists, the ARCore API is enabled (no billing prompt appeared), and the key **"GeoMonsters ARCore WS2026"** is restricted to the ARCore API, with no application restriction. Get the key from *APIs & Services → Credentials → Show key*. It is not in this repo.

1. Open the [Google Cloud console](https://console.cloud.google.com/) → *New project*, e.g. `spatial-computing-ws2026`.
2. *APIs & Services → Library* → search **ARCore API** → **Enable**.
3. *APIs & Services → Credentials → Create credentials → API key*.
4. **Restrict the key:** *API restrictions → Restrict key → ARCore API* only. If you like, also add *Application restrictions → Android apps* with the package name and SHA-1 of each student's debug keystore. Delete the key after the semester.
5. **Billing:** Google documents quotas (1,000 sessions per minute per project) but no price for the ARCore API. Whether a billing account is required is not clearly documented. If you see `ErrorNotAuthorized` with a correct key, link a billing account and set a €1 budget alert. *(Test this before the course.)*
6. **Give the key to the build without committing it.** Set a user environment variable (Windows PowerShell):
   ```powershell
   [Environment]::SetEnvironmentVariable("GEOMONSTERS_ARCORE_API_KEY", "PASTE-KEY-HERE", "User")
   ```
   Menu *Geo Monsters → 1. Configure project settings* reads it and injects it; *3. Build APK* blanks the key in the settings file again after the build, so run 1 before every 3. You don't need to restart Unity Hub: the script also reads your stored Windows user variables. On macOS or Linux, `export GEOMONSTERS_ARCORE_API_KEY=...` in a terminal and start Unity Hub from that terminal.

**Keyless (the more secure alternative):** set *Android Authentication Strategy = Keyless*, then in Cloud create *Credentials → OAuth client ID → Android* with the package name and the SHA-1 of the signing key. Get the SHA-1 with:
```powershell
keytool -list -v -keystore "$env:USERPROFILE\.android\debug.keystore" -alias androiddebugkey -storepass android
```
Every student machine has its own debug keystore, which means 20 OAuth clients. That's why the class uses an API key.

---

## 🛠 Troubleshooting

| Problem | Fix |
|---|---|
| `UnityEditor.iOS` compile error | See B3: install the iOS module or embed and patch the package. |
| Black camera image | URP without AR Background Renderer Feature (B7), or ARCore not ticked in XR Plug-in Management (B4). |
| "This device does not support AR" | The phone isn't on the ARCore list, or *Google Play Services for AR* needs an update. |
| Location stays "Waiting…" | Precise location was denied. Android Settings → Apps → Geo Monsters → Permissions → Location → *Allow while using* + *Use precise location*. If you deny the Geospatial permission once, the AR session stays failed until the app restarts. |
| Map stays grey | No internet, or the tile server is blocking you. OpenStreetMap's tile policy allows light use only. For a whole class, swap `tileUrlTemplate` on SlippyMapView for a MapTiler or Mapbox raster URL with your own key. |
| Monster floats or sinks | Terrain anchors use Google's ground model, so try ROOFTOP or WGS84 and compare. That comparison is a good discussion point. |
| Monsters jump when Geospatial kicks in | GPS and VPS disagree by a few meters. That's the point of the accuracy line. |
| Gradle error about `compileSdk 37` | ARCore Extensions 1.56+ targets API 37. Install *Android SDK Platform 37* with the SDK manager and set Target API to 37. (The demo built fine with Unity's bundled API 36 on 2026-12-04.) |

---

## 👓 Where this goes next: Android XR glasses

What you learn here carries over. Google brought the same Geospatial service to **Android XR**:

| Device (Dec 2026) | Unity? | Geospatial? |
|---|---|---|
| Samsung Galaxy XR headset (Oct 2025) | Yes: OpenXR + *Android XR Extensions for Unity* | Yes: `XRGeospatialManager` (OpenXR `XR_ANDROID_geospatial`) |
| XREAL Aura wired XR glasses (orders since 28 Oct 2026, not in the EU yet) | Yes, same packages as the headset | Yes |
| Gentle Monster / Warby Parker AI glasses (10 Dec 2026) | **No**: Kotlin, Jetpack XR / Compose Glimmer only | They have no display. Geospatial via ARCore for Jetpack XR. |
| Display AI glasses | announced, no date | – |

**To port Geo Monsters to a headset or XREAL Aura:**
1. Replace the ARCore XR Plugin and ARCore Extensions with *Unity OpenXR: Android XR* and *Android XR Extensions for Unity*.
2. Enable the features "Android XR: Geospatial" and "Android XR: Google Cloud".
3. Swap `GeospatialGeoProvider` for one built on `XRGeospatialManager`. That's exactly why the game is behind `IGeoProvider`.
4. Change touch to hand or gaze input, and design for see-through displays (no dark UI panels).

Sources: `Course/research/2026-12-04-sonnet-geospatial-setup-androidxr.md` and `Course/research/2026-12-04-gemini-neon-geospatial-androidxr.md`.

---

## 🎯 Student exercises (pick one, 30–60 minutes)

1. **Campus spawns:** add 3 fixed coordinates in *MonstersMode → Fixed Spawns* (copy them from Google Maps with a right-click), so everybody hunts the same monsters.
2. **Rooftop boss:** one big monster that always uses a rooftop anchor on the main building.
3. **Hide and seek:** turn Streetscape meshes into invisible occluders (a depth-only material) so monsters disappear behind real buildings.
4. **Fair catching:** catch only works within 15 m and when `HorizontalAccuracy < 5 m`. Discuss what that means for players in Street-View-less areas.
5. **Swap the map:** replace the OSM tile URL with a styled tile server.
