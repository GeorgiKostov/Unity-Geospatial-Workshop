# ARCore Geospatial: student guide

*Spatial Computing, location-based block, WS 2026/27. One page per idea; read it next to the demo app.*

---

## The one idea

**GPS tells you roughly where you are. The camera plus Google's Street View data tells ARCore exactly where you are and where you're looking.**
Once the phone knows that, you can put a Unity object at a real latitude and longitude, and it stays there while you walk around it.

---

## Six concepts

| Concept | In one line |
|---|---|
| **GPS vs VPS** | GPS: satellites, roughly 5–20 m off. VPS (Visual Positioning System): matches the camera image against Street View and gets to about 1–5 m outdoors. |
| **Accuracy** | Every pose (position plus facing direction) comes with an error estimate: horizontal and vertical in metres, heading in degrees. Read it before you trust a position. |
| **Heading** | The direction the camera faces, in degrees from north. With VPS it's good to a few degrees; a phone compass alone is much worse. |
| **Altitude** | Metres above the WGS84 ellipsoid (a mathematical Earth shape), **not** above sea level. In Austria that's roughly 45–50 m higher than map heights. |
| **Anchor** | Pins a Unity object to the real world. **WGS84** = exact altitude you give. **Terrain** = on the ground. **Rooftop** = on top of the building (or the ground if there's none). |
| **API key** | Lets the app use Google's ARCore service. Missing or wrong key → `ErrorNotAuthorized`, and the app falls back to plain GPS. |

> **Where does a tap end up?** A tap first hits something in Unity space: a Streetscape building mesh or a detected AR plane. `AREarthManager.Convert(pose)` turns that hit into latitude, longitude and altitude. That is what we save.

---

## The labs

Open the app and pick a lab from the menu. Each lab is one scene with one short script in `Scripts/Labs/`; open it next to the app. The coloured chip at the top always shows where your position comes from: **red** = a problem, **grey** = waiting, **amber** = GPS (rough), **green** = VPS (exact). Tap it to see what is missing and what to do.

Anywhere = works indoors too. Outdoors = needs streets and buildings in view (or a replay from lab 8).

### 1 GPS only: where does the phone think it is? (Anywhere)
- **What it is:** Plain phone GPS and compass, no ARCore. Latitude, longitude, the error estimate, heading, and how far you've walked.
- **Try it:** Walk 10 m and compare. Stand still for a minute and watch the position drift.
- **Remember:** "±12 m" means you are probably within 12 m. Indoors it's often far worse.
- **In code:** `Input.location` and `Input.compass`, wrapped in `DeviceGpsGeoProvider` (`LabGps.cs`)

### 2 VPS: where am I, really? (Outdoors, start here)
- **What it is:** A live readout of your Geospatial pose: position, altitude, heading, their error estimates, and how far plain GPS is off. A traffic light rates the fix.
- **Try it:**
  1. Go outside. Point the phone at buildings across the street, not the ground.
  2. Watch the error drop from GPS level (~10 m) to a metre or two.
  3. **CHECK VPS** asks Google whether VPS covers this spot. **COPY** and **MAPS** check your position.
- **Remember:** `ErrorNotAuthorized` = key missing, wrong, or ARCore API not enabled.
- **In code:** `AREarthManager.CameraGeospatialPose` (`LabVps.cs`)

### 3 Map tiles: a map is just pictures (Anywhere)
- **What it is:** An OpenStreetMap map built from 256-pixel tiles at `tile.openstreetmap.org/{zoom}/{x}/{y}.png`. The card shows which tile you're on.
- **Try it:** Zoom with **+ / –**. Tap the map to drop a marker, **COPY MARKER**, paste it into a GeoPin in lab 4.
- **Remember:** OSM tiles are free for light use only; always show "© OpenStreetMap contributors".
- **In code:** `GeoMath.LatLngToWorldPixel`, `SlippyMapView` (`LabMap.cs`)

### 4 Pin it: put anything at a real spot (Outdoors)
- **What it is:** Every object with a **GeoPin** component appears at its coordinates. With VPS it becomes a Geospatial anchor; with GPS only it is placed roughly by distance and compass direction. With VPS you can also tap a building or the street to pin a new cube there.
- **Try it:**
  1. In Unity, add a cube, *Add Component → GeoPin*, paste coordinates from Google Maps (right-click a spot, click the numbers).
  2. Change **Size**, **Height Above Ground** and **Anchor Type**, even while playing.
  3. Indoors: **PIN IN FRONT OF ME** puts the first pin 8 m ahead of you, on the ground.
- **Remember:** **Terrain** = on the ground, **Rooftop** = on the building, **WGS84** = an exact altitude.
- **In code:** `ResolveAnchorOnTerrainAsync`, `ResolveAnchorOnRooftopAsync`, `AddAnchor`, `AREarthManager.Convert` (`GeoPin.cs`, `LabPin.cs`)

### 5 Monsters: the game (Outdoors)
- **What it is:** Monsters spawn at random coordinates around you. Find them on the map, switch to **AR VIEW**, tap to catch. Each monster is simply a GeoPin made from code.
- **Try it:** Cycle the anchor button **TERRAIN → ROOFTOP → WGS84** and see where they stand. Add campus spots to *Fixed Spawns*.
- **In code:** `LabMonsters.cs`

### 6 Streetscape: Google's 3D city (Outdoors)
- **What it is:** Google's simplified building and terrain meshes within about 100 m. **DEPTH** hides virtual objects behind real buildings.
- **Remember:** The meshes come from Google's map data, not from your phone scanning. Depth needs a phone that supports it.
- **In code:** `ARStreetscapeGeometryManager`, `RaycastStreetscapeGeometry` (`LabStreetscape.cs`)

### 7 Scene Semantics: what is in the picture? (Outdoors)
- **What it is:** An on-device model labels every camera pixel: sky, building, tree, road, sidewalk, person, vehicle…
- **Remember:** Outdoor scenes only, and not every phone supports it. Game idea: birds only in the sky.
- **In code:** `ARSemanticManager.GetSemanticLabelFraction` (`LabSemantics.cs`)

### 8 Record & Replay: take the outdoors inside (Anywhere)
- **What it is:** Saves the camera and motion sensors to an MP4, then replays it instead of the live camera.
- **Try it:** Outside: **RECORD**, walk past buildings, **STOP**. Inside: replay it, then open the other labs.
- **In code:** `ARRecordingManager`, `ARPlaybackManager` (`LabRecord.cs`)

### 9 Places: what is around me? (Outdoors)
- **What it is:** Geospatial knows where you are, not what is around you. Cafés, the castle and the church come from OpenStreetMap: a plain text file in the lab folder (`places-hagenberg.txt`), one place per line. The nearest ones get a GeoPin, a coloured ball in AR and a dot on the map.
- **Try it:** Walk to a place until the card says **You are at …**. Press **MAP** to see them all. Away from Hagenberg, press **LOAD NEAR ME**: it asks OpenStreetMap live for the places around you.
- **Your own area:** run the query from `LabPlaces.cs` on [overpass-turbo.eu](https://overpass-turbo.eu), export it, and drag the file onto *Places File*. Or add a line by hand: `48.3683, 14.5140, Lecture room`.
- **In code:** `Parse`, `ShowNearest`, `LoadNearMe` (`LabPlaces.cs`). Show "© OpenStreetMap contributors" whenever you use OSM data.

### Your App
- **What it is:** One pinned cube and an empty `MyApp.cs` with ideas and the handy functions listed at the top. Start your own project here.

---

## Seven things to remember

1. Geospatial needs **outdoors and buildings in view**. Indoors you only get GPS.
2. **Read the error estimate** before trusting a position: a few metres is good, 20 m is GPS.
3. **Altitude is above the ellipsoid**, not sea level.
4. Pick the anchor for the height: **Terrain** = ground, **Rooftop** = roof, **WGS84** = exact.
5. A tap is **Unity space → `Convert` → lat/lng/alt**. Save coordinates, not objects.
6. **Never commit an API key.** Paste it in *Geo Monsters → 0. Set API key*, never into Project Settings.
7. **Record once outside**, debug inside.

---

## Install and run

1. On the phone: Android 10 or newer, *Google Play Services for AR* up to date, developer mode + USB debugging on.
2. In Unity: *Geo Monsters → 0. Set API key…* (once per computer), then *Geo Monsters → 3. Build APK*. Copy `Builds/GeoMonsters.apk` to the phone and tap it to install. With `adb` on your PATH: `adb install -r GeoMonsters.apk`.
3. Allow **camera** and **precise location**. If you denied one, allow it in Android settings and restart the app.
4. Go outside, open lab **2 VPS**, and wait for "Good" or "Excellent".

Tap the status chip (top right) to see every check: permission, GPS, AR tracking, API key, VPS coverage.

**Editor test without a phone:** press Play in Unity. A mock location puts you on the FH Hagenberg campus: W/S walks, A/D moves sideways, Q/E turns. AR does not run in the editor, but the labs, map, pins, spawning and UI do.

## When something doesn't work

| You see | It means | Do this |
|---|---|---|
| VPS lab: `ErrorNotAuthorized` | No valid key in the build | *Geo Monsters → 0. Set API key*, then build again |
| Tracking stays `None` / error 20 m+ | Indoors, or only sky and ground in view | Go outside, point at buildings across the street |
| VPS: `Unavailable` | No Street View coverage here | Try a bigger street; check coverage in Google Maps Street View |
| Anchor floats or is in the ground | Wrong height reference | Use **Terrain** for things on the ground |
| Semantics lab: "not supported" | Phone has no Scene Semantics | Watch on a classmate's phone |
| Places lab: "OpenStreetMap didn't answer" | Its free server is busy, or no internet | Wait a minute and press **LOAD NEAR ME** again; the places from the file still work |
| Pins and monsters are a few metres off | GPS only (amber chip) | That's on purpose: indoors it still works. Outdoors, wait for the green VPS chip |

Setup from zero (Unity, packages, Google Cloud key): [setup-guide.md](setup-guide.md)
