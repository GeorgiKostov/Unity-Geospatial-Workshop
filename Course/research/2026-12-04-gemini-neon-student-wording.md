# Student wording for the Geospatial showcase

Model: **Gemini 4 Neon** (`gemini-4-neon-high` via Antigravity CLI `agy`). Date: 2026-12-04. Brief: plain-English explanations of each demo tab for students, two wording options per core line.
Used as the draft for `Course/2026-geospatial-student-guide.md`; Claude corrected facts where they went beyond the API (see the guide).

---

# ARCore Geospatial: Student Guide

## 1. What Is ARCore Geospatial?

**Option A**
ARCore Geospatial locates your phone in the real world. Plain GPS tells you roughly where you are. By matching your camera view against Google Street View, ARCore Geospatial tells you precisely where you stand and where you are looking. You can then place Unity objects at real-world coordinates so they stay in place as you walk.

**Option B**
GPS alone only places your phone within several meters. ARCore Geospatial adds your phone's camera and Google Street View to find your exact position and facing direction outdoors. Once the phone knows where it is, you can attach Unity objects to real latitude and longitude coordinates and walk around them like physical things.

---

## 2. Core Concepts

1. **GPS vs VPS**
   - *Option A:* **GPS vs VPS:** GPS uses satellites (5–20 m error); VPS matches camera views to Street View for roughly 1–5 m accuracy.
   - *Option B:* **GPS vs VPS:** GPS gives rough outdoor location anywhere; VPS matches visible buildings against Street View for precise outdoor localization.

2. **Accuracy**
   - *Option A:* **Accuracy:** Horizontal, vertical, and yaw error margins show fix quality: under 1.5 m is VPS-locked, while 10–20 m is GPS-level.
   - *Option B:* **Accuracy:** Each pose reports position and yaw error; under 5 m suits anchors, while over 20 m triggers the GPS fallback.

3. **Heading**
   - *Option A:* **Heading:** The compass angle your camera faces in degrees (0° = north), refined by VPS to within a few degrees.
   - *Option B:* **Heading:** Where your phone points in degrees from north (0°), derived from East-Up-North rotation rather than raw phone compass readings.

4. **Altitude**
   - *Option A:* **Altitude:** Height in meters above the WGS84 ellipsoid (a mathematical Earth surface), not sea level, so values differ from maps.
   - *Option B:* **Altitude:** Measured above the WGS84 reference ellipsoid instead of sea level, which shifts readings relative to standard local elevation data.

5. **Anchor**
   - *Option A:* **Anchor:** Locks an object to coordinates as WGS84 (exact altitude), Terrain (ground height), or Rooftop (building roof, or ground).
   - *Option B:* **Anchor:** Fixes a Unity object in the world: WGS84 uses absolute height, Terrain uses Google's ground model, Rooftop uses roofs.

6. **API key**
   - *Option A:* **API key:** A Google Cloud key authorizing ARCore requests; without it the app still runs, using plain phone GPS instead.
   - *Option B:* **API key:** Authorizes your build with Google Cloud's ARCore API; if missing or invalid, Geospatial fails and falls back to GPS.

---

## 3. The Seven Tabs

### MONSTERS
- **What it is:** A location-based monster game that spawns creatures on an OpenStreetMap map and places them in AR using Geospatial anchors.
- **Try it:**
  1. Find monsters on the map, then tap **AR VIEW**.
  2. Point at buildings and tap a monster to catch it.
  3. Tap **TERRAIN** / **ROOFTOP** / **WGS84** to re-place monsters and compare anchor heights.
- **Remember:**
  - Without a Geospatial fix, the nearest monster spawns 3 m ahead as fallback.
  - Comparing Terrain, Rooftop, and WGS84 shows how Google's height models behave.
- **In code:** `anchorManager.ResolveAnchorOnTerrainAsync(lat, lng, 0, eunRotation)`

### EARTH
- **What it is:** A live readout of your Geospatial pose, accuracy numbers, VPS coverage, and how far Geospatial differs from plain phone GPS.
- **Try it:**
  1. Go outside and aim at buildings across the street, not the ground.
  2. Watch horizontal accuracy drop from GPS (~10 m) toward VPS (~1 m).
  3. Tap **CHECK VPS** for local coverage, or **GOOGLE MAPS** to verify your spot.
- **Remember:**
  - Check this tab first when other tabs say there is no Geospatial fix.
  - `ErrorNotAuthorized` means the API key is missing, wrong, or disabled in Cloud.
- **In code:** `AREarthManager.CameraGeospatialPose`

### PLACE
- **What it is:** Lets you tap buildings, streets, or floors to place and save Geospatial anchors that return after restarting the app.
- **Try it:**
  1. With a Geospatial fix, pick **WGS84**, **TERRAIN**, or **ROOFTOP**, and tap a surface.
  2. Close and reopen the app at the same spot.
  3. Open **PLACE** and tap **RESTORE** to reload your saved anchors.
- **Remember:**
  - Saved anchors store coordinates locally and reload once VPS relocalizes.
  - Raycasts test Streetscape Geometry first, then fall back to detected AR planes.
- **In code:** `Ctx.EarthManager.Convert(hitPose)`

### STREETSCAPE
- **What it is:** Shows Google's 3D building and terrain meshes within about 100 m, lets you paint them, and tests occlusion behind real buildings.
- **Try it:**
  1. Wait for Geospatial tracking until blue building and green terrain meshes appear.
  2. Tap buildings to place colored paint splats on their surfaces.
  3. Set **MESH: OFF** and **DEPTH: ON** to check occlusion behind real corners.
- **Remember:**
  - Meshes come from Google's city data, not from scanning walls yourself.
  - Geospatial Depth merges these meshes into the depth map for real-world occlusion.
- **In code:** `Ctx.RaycastManager.RaycastStreetscapeGeometry(screenPosition, ref hits)`

### SEMANTICS
- **What it is:** Runs an on-device ML model that labels every outdoor camera pixel as sky, building, tree, road, sidewalk, person, or vehicle.
- **Try it:**
  1. Open **SEMANTICS** outdoors and check if your phone supports it.
  2. Aim at a street scene and read the live label percentages.
  3. Tap **OVERLAY** to toggle colors or **FLIP** if the overlay is upside down.
- **Remember:**
  - Scene Semantics works outdoors only and is unsupported on some Android phones.
  - It costs battery, so the app disables it whenever you leave this tab.
- **In code:** `Ctx.SemanticManager.TryGetSemanticTexture(ref labels)`

### CLOUD
- **What it is:** Shares an anchor between phones—even indoors without Street View—by uploading a visual feature map and resolving its ID.
- **Try it:**
  1. Tap the white plane grid to place a cube, then walk around until quality is **Good**.
  2. Tap **HOST**, then **COPY ID**, and send the ID to a classmate.
  3. On their phone, tap **PASTE ID**, aim at the spot, and tap **RESOLVE**.
- **Remember:**
  - Cloud Anchors work indoors because they use your scan instead of Street View.
  - With an API key, hosted IDs expire after 1 day (OAuth allows 365).
- **In code:** `Ctx.AnchorManager.HostCloudAnchorAsync(localAnchor, 1)`

### RECORD
- **What it is:** Saves camera video and motion sensors to an MP4 so you can replay an outdoor walk indoors for debugging.
- **Try it:**
  1. Outdoors, tap **RECORD**, walk past buildings briefly, and tap **STOP**.
  2. Indoors, tap **REPLAY LAST**, then switch to other tabs to debug.
  3. Tap **LIVE CAMERA** to return to live sensors.
- **Remember:**
  - Every other tab runs on the replayed MP4 just like a live walk.
  - The AR session briefly pauses and resumes whenever you switch camera sources.
- **In code:** `Ctx.RecordingManager.StartRecording(config)`

---

## 4. Seven Things to Remember

1. **Option A:** VPS needs buildings outdoors; indoors the app falls back to GPS.
   **Option B:** Point the camera at buildings outdoors; indoors you only get GPS.
2. **Option A:** Check horizontal and yaw accuracy before trusting where an anchor sits.
   **Option B:** Watch accuracy numbers: under 5 m is good; over 20 m drifts.
3. **Option A:** Altitude is above the WGS84 ellipsoid, not above sea level.
   **Option B:** Geospatial altitude uses the WGS84 ellipsoid, so heights differ from sea level.
4. **Option A:** Choose Terrain for ground, Rooftop for roofs, WGS84 for exact altitude.
   **Option B:** Match anchor type to height: Terrain (ground), Rooftop (roof), WGS84 (absolute).
5. **Option A:** Never commit your Google Cloud API key to a public repo.
   **Option B:** Keep your ARCore API key out of git; use environment variables.
6. **Option A:** Use Cloud Anchors for shared indoor spots without Street View.
   **Option B:** Indoors, use Cloud Anchors instead of Geospatial anchors to share spots.
7. **Option A:** Record one outdoor walk with RECORD, then debug all tabs indoors.
   **Option B:** Save one outdoor walk in RECORD to test every tab indoors.
