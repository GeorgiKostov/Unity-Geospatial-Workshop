# Geo Labs: ARCore Geospatial setup guide (WS 2026/27)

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
| **Earth / VPS localization** | Combines GPS, compass and the camera image matched against Street View. Typically about 1–5 m and a few degrees of heading, where VPS is available. | Content that stays on the exact same spot for everybody. | Lab 2 VPS |
| **VPS availability check** | Asks Google whether Street View localization exists at a lat/lng. | Fall back to GPS-only quests where there is no coverage. | Lab 2 VPS, CHECK VPS |
| **WGS84 anchor** | Pins content at lat/lng plus an absolute altitude above the ellipsoid. | Drones or rings floating at a fixed height. | Lab 4 Pin it / 5 Monsters: WGS84 |
| **Terrain anchor** | Pins content at lat/lng on the ground. Google supplies the ground height. | Treasure chests and NPCs on the footpath. | Lab 4 Pin it / 5 Monsters: Terrain (default) |
| **Rooftop anchor** | Pins content on top of the building at lat/lng, or on the ground if there is no building. | A boss on the university roof. | Lab 4 Pin it / 5 Monsters: Rooftop |
| **Streetscape Geometry** | Low-poly meshes of buildings and terrain within about 100 m. | Occlusion, physics, hiding behind real corners. | Lab 6 Streetscape, MESH |
| **Geospatial Depth** | Extends depth occlusion with Streetscape meshes. | Distant creatures disappearing behind buildings. | Lab 6 Streetscape, DEPTH (supported phones) |
| **Scene Semantics** | Labels every camera pixel: sky, building, tree, road, person… | Replace the sky, spawn only on sidewalks. | Lab 7 Semantics (supported phones) |
| **Recording & Playback** | Records camera and sensors to MP4 and replays it as if live. | Debug outdoor sessions at your desk. | Lab 8 Record & Replay |
| Geospatial Creator | Place anchors in the Unity editor on Google's 3D city model. | Author a campus route at your desk. | **No: blocked in Austria** (Google 3D Tiles return 403 for EEA-billed projects since 8 Jul 2025) |

**Map:** Geospatial has no map view of its own. The demo draws a simple OpenStreetMap tile map, which is about 100 lines of Web Mercator maths with no SDK. Mapbox or ArcGIS could replace it later.

---

## ✅ Requirements

| What | Detail |
|---|---|
| Unity | **6000.5.4f1** with **Android Build Support** (tick OpenJDK and Android SDK & NDK Tools in Unity Hub). Unity lists 6.5 as out of support; 6000.6.x should also open the project but is untested here. |
| Phone | Android 10+ on the [ARCore supported devices list](https://developers.google.com/ar/devices), with *Google Play Services for AR* installed or updated from the Play Store. |
| Google account | To create the Google Cloud project and API key (Part D). |
| Outdoors | VPS needs buildings and streets in view. Indoors you only get the GPS fallback. |

---

# Part A: run the finished demo (about 15 minutes)

1. **Get the project.**
   ```powershell
   git clone https://github.com/GeorgiKostov/Unity-Geospatial-Workshop.git
   ```
2. **Open it.** Unity Hub → *Add* → `Unity-Geospatial-Workshop/GeospatialDemo` → open with 6000.5.4f1. The first import takes a few minutes.
3. **Switch to Android.** *File → Build Profiles → Android → Switch Platform*.
4. **Add the ARCore API key.** *Geo Monsters → 0. Set API key…*, paste the key, **Save** (Part D says where the key comes from). Without a key the app still runs, but it only uses GPS.
5. **Run the setup menu.** *Geo Monsters → 1. Configure project settings*. The lab scenes are already in the repo; *2. Rebuild Geo Core and lab scenes* only regenerates them from code (it overwrites your changes to them).
6. **Build.** Plug in the phone with USB debugging on, then *Geo Monsters → 3. Build APK*. The APK lands at `GeospatialDemo/Builds/GeoMonsters.apk`. Install it:
   ```powershell
   & "C:\Program Files\Unity\Hub\Editor\6000.5.4f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe" install -r Unity-Geospatial-Workshop\GeospatialDemo\Builds\GeoMonsters.apk
   ```
   *Build And Run* from *File → Build Profiles* works too: every Android build puts the saved key in first and blanks it again afterwards.
7. **Play outside.** Allow camera and precise location. Open lab **2 VPS** and point at buildings until it shows **Good** or **Excellent** and the status chip turns green (tap the chip to see every check). Then open **5 Monsters** and tap **AR VIEW**.

**Editor test without a phone:** press Play. The editor mock puts you on the FH Hagenberg campus. W/S walks, A/D moves sideways, Q/E turns. AR does not run in the editor, but the map, spawning and UI all do.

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

> ⚠️ **Use the copy in the demo.** ARCore Extensions 1.57.0 has a build bug on Android-only setups. The demo ships a patched copy in `Packages/com.google.ar.core.arfoundation.extensions`. For a new project, copy that folder from the demo instead of installing from git.

### B4. XR Plug-in Management
*Edit → Project Settings → XR Plug-in Management* → **Android tab** → tick **Google ARCore**.

### B5. ARCore Extensions project settings
*Project Settings → XR Plug-in Management → ARCore Extensions*:
- **Android Authentication Strategy:** `API Key` for class use, or `Keyless` (see Part D).
- **Android API Key:** paste the key. ⚠️ This is saved in `ProjectSettings/ARCoreExtensionsProjectSettings.json`. Our repo is **public**, so never commit a key. Use the environment variable route from Part D.
- **Optional Features → Geospatial:** ✔. This adds `play-services-location` and the location permission to the build.
- **Optional Features → Cloud Anchors:** leave it off. It must match *Cloud Anchor Mode* in the config asset (B8), or the build fails.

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
- **Cloud Anchor Mode:** Disabled (must match the Cloud Anchors setting in B5)
- **Semantic Mode:** leave Disabled. The Semantics lab turns it on at runtime, only while the lab is open.

### B9. Scene
1. Delete the default *Main Camera*.
2. *GameObject → XR → AR Session*.
3. *GameObject → XR → XR Origin (Mobile AR)*. This creates the camera with `ARCameraManager`, `ARCameraBackground` and a `TrackedPoseDriver`. Set the camera's **Far Clip Plane to 1000**, because monsters can be about 80 m away.
4. On **XR Origin**, *Add Component*: `AR Anchor Manager`, `AR Raycast Manager`, `AR Plane Manager`, `AR Earth Manager`, `AR Streetscape Geometry Manager`. On the Main Camera add `AR Occlusion Manager` (disabled; the Streetscape lab turns it on).
5. *GameObject → Create Empty* named **ARCore Extensions**, then *Add Component → ARCore Extensions*, `AR Semantic Manager`, `AR Recording Manager` and `AR Playback Manager`. Drag in **Session** (AR Session), **Origin** (XR Origin), **Camera Manager** (the Main Camera) and **ARCore Extensions Config** (the asset from B8).
6. Copy `GeospatialDemo/Assets/GeoMonsters/Scripts` and `Shaders` into your project. Put everything from steps 2–5 under one empty **GeoCore** object, add a **Services** child with `GeoLocationService`, `LabHud` and `StreetscapeVisualizer`, and add `GeoCore` to the root. Fill in its fields (every manager above, plus a base material and a material with the `GeoMonsters/SemanticOverlay` shader). Save it as `Assets/GeoMonsters/Resources/GeoCore.prefab` and delete it from the scene: every lab loads it by itself. Then each lab scene is just one empty object with a lab script (`LabMenu`, `LabGps`, …). This is exactly what *Geo Monsters → 2. Rebuild Geo Core and lab scenes* does in code.
7. Check B5 and B8 once more: Cloud Anchors must be **off in both places**. If only one is on, the build fails with "AuthenticationModule isn't compatible with the ARCoreExtensionsConfig".

### B10. Build
*File → Build Profiles → Android → Build And Run*.

---

# Part C: how the demo works

```
Assets/GeoMonsters/
  Scripts/Geo/GeoMath.cs              distance, bearing, offset, Web Mercator, parse "lat, lng"
  Scripts/Geo/GeoProviders.cs         IGeoProvider + Editor mock / GPS / ARCore Geospatial
  Scripts/Geo/GeoLocationService.cs   picks the best provider every frame; VPS check
  Scripts/Core/GeoCore.cs             the shared AR rig, loaded once and kept between scenes
  Scripts/Core/Lab.cs                 base class of a lab: OnLabStart / OnLabUpdate / OnTap / OnLabEnd
  Scripts/Core/LocationStatus.cs      the status chip and its "Why?" hints
  Scripts/UI/LabHud.cs                whole HUD built from code: title, chip, steps, card, buttons, map, menu
  Scripts/Game/GeoPin.cs              put any object at lat/lng (anchor with VPS, GPS + compass without)
  Scripts/Game/Monster.cs             procedural monster models
  Scripts/Game/StreetscapeVisualizer.cs  shows Google's building/terrain meshes
  Scripts/Map/SlippyMapView.cs        OpenStreetMap raster tiles in a UI panel
  Scripts/Labs/NN_Name/Lab*.cs        one script per lab scene; 99_YourApp/MyApp.cs to start your own
  Scenes/Menu.unity, Lab01_Gps.unity … the menu and one scene per lab
  Resources/GeoCore.prefab            AR Session, XR Origin, ARCore Extensions, services
  Shaders/SemanticOverlay.shader      colours the Scene Semantics label image
  Editor/GeoMonstersSetup.cs          menu: configure, rebuild Geo Core and lab scenes, build APK
  Editor/ApiKeyWindow.cs              menu: Set API key; puts the key into every Android build and takes it out again
```

**The fallback chain (`GeoLocationService`):**
1. **ARCore Geospatial** when `EarthState == Enabled`, `EarthTrackingState == Tracking` and accuracy is better than 20 m.
2. Otherwise **phone GPS + compass** (Unity `LocationService`, about 5–20 m).
3. In the editor, the **mock provider** (keyboard).

The game only ever sees `IGeoProvider`. When an SDK dies (and they do, see the graveyard slide), you replace one class.

What each lab shows, in plain words: [2026-geospatial-student-guide.md](2026-geospatial-student-guide.md).

**Placing things (`GeoPin`, used by labs 4, 5 and Your App):**
- **With a Geospatial fix,** the object gets an anchor of the selected type (`ResolveAnchorOnTerrainAsync`, `ResolveAnchorOnRooftopAsync` or `AddAnchor`) and is parented to it, so it stays at its real coordinate while you walk.
- **Without a fix** (indoors, no key, no VPS), it is placed by GPS distance and compass direction from you. Rough, but the labs work anywhere.
- Size, height and anchor type can be changed while playing; the pin is placed again.

**Reading the status chip** (tap it for the full list):

| Chip | Meaning |
|---|---|
| green `VPS ±1.2 m` | Geospatial works. Good enough to anchor. |
| amber `GPS ±12 m` | Only phone GPS. Outside, point at buildings across the street. |
| amber `Fake GPS` | Unity editor: move with WASD, turn with Q/E. |
| red `No location permission` | Allow location in Android settings, restart the app. |
| `ARCore Earth: ErrorNotAuthorized` (in the list) | Key missing or wrong, ARCore API not enabled, or (Keyless) the SHA-1 or package name doesn't match. |

---|---|
| `Earth: Enabled / Tracking` | Geospatial works. |
| `Earth: ErrorNotAuthorized` | Key missing or wrong, ARCore API not enabled, or (Keyless) the SHA-1 or package name doesn't match. |
| `VPS here: Available / Unavailable` | Whether Street View localization exists at your GPS position. |
| `Geospatial ±1.2 m, yaw ±2.0°` (yaw = heading) | Good enough to anchor. Above about 10 m, keep scanning buildings. |
| `Nearest: … terrain: Success` | Anchor resolved. `ErrorUnsupportedLocation` means Google has no terrain data there. |

---

# Part D: Google Cloud and the ARCore API key

Do this once per team: one person owns the Google Cloud project and shares the key.


1. Open the [Google Cloud console](https://console.cloud.google.com/) → *New project*, e.g. `spatial-computing-ws2026`.
2. *APIs & Services → Library* → search **ARCore API** → **Enable**.
3. *APIs & Services → Credentials → Create credentials → API key*.
4. **Restrict the key:** *API restrictions → Restrict key → ARCore API* only. If you like, also add *Application restrictions → Android apps* with the package name and SHA-1 of each student's debug keystore. Delete the key after the semester.
5. **Billing:** Google documents quotas (1,000 sessions per minute per project) but no price for the ARCore API. Whether a billing account is required is not clearly documented. If you see `ErrorNotAuthorized` with a correct key, link a billing account and set a €1 budget alert. *(Test this before the course.)*
6. **Give the key to the build without committing it.** *Geo Monsters → 0. Set API key…*, paste, **Save**. The key is stored in Unity's EditorPrefs on that computer (outside the project). Every Android build copies it into the ARCore Extensions settings just before building and blanks it again afterwards, so `ProjectSettings/ARCoreExtensionsProjectSettings.json` stays empty in git. Never paste the key into *Project Settings → ARCore Extensions* directly: that file is in the repo.
   For a build server, set the environment variable `GEOMONSTERS_ARCORE_API_KEY` instead; it wins over the saved key.
   The key does end up inside the APK, where anyone with the file can read it. So keep it restricted to the ARCore API (step 4), don't post APKs publicly, and delete the key after the course.

**Keyless (the more secure alternative):** set *Android Authentication Strategy = Keyless*, then in Cloud create *Credentials → OAuth client ID → Android* with the package name and the SHA-1 of the signing key. Get the SHA-1 with:
```powershell
keytool -list -v -keystore "$env:USERPROFILE\.android\debug.keystore" -alias androiddebugkey -storepass android
```
Every student machine has its own debug keystore, which means 20 OAuth clients. That's why the class uses an API key.

---

## 🛠 Troubleshooting

| Problem | Fix |
|---|---|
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


---

## 🎯 Student exercises (pick one, 30–60 minutes)

1. **Campus spawns:** add 3 fixed coordinates in *MonstersMode → Fixed Spawns* (copy them from Google Maps with a right-click), so everybody hunts the same monsters.
2. **Rooftop boss:** one big monster that always uses a rooftop anchor on the main building.
3. **Hide and seek:** turn Streetscape meshes into invisible occluders (a depth-only material) so monsters disappear behind real buildings.
4. **Fair catching:** catch only works within 15 m and when `HorizontalAccuracy < 5 m`. Discuss what that means for players in Street-View-less areas.
5. **Swap the map:** replace the OSM tile URL with a styled tile server.
