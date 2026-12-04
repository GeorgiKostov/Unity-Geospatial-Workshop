# ARCore Geospatial: student guide

*Spatial Computing, location-based block, WS 2026/27. One page per idea; read it next to the demo app.*
Wording drafted with Gemini 4 Neon, teaching order reviewed with GPT-6.2 Sol (records in `research/`), facts checked against the demo code and Google's docs.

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
| **Altitude** | Metres above the WGS84 ellipsoid (a mathematical Earth shape), **not** above sea level. In Vienna that's roughly 45–50 m higher than map heights. |
| **Anchor** | Pins a Unity object to the real world. **WGS84** = exact altitude you give. **Terrain** = on the ground. **Rooftop** = on top of the building (or the ground if there's none). |
| **API key** | Lets the app use Google's ARCore service. Missing or wrong key → `ErrorNotAuthorized`, and the app falls back to plain GPS. |

> **Where does a tap end up?** A tap first hits something in Unity space: a Streetscape building mesh or a detected AR plane. `AREarthManager.Convert(pose)` turns that hit into latitude, longitude and altitude. That is what we save.

---

## The seven tabs

Core = we do it together in class. Show = the lecturer demos it. Backup = the rain plan. Extra = try it at home.

### EARTH: where am I, really? (Core)
- **What it is:** A live readout of your Geospatial pose: position, altitude, heading, the error estimates, and how far plain GPS is off. A traffic light rates how good this position fix is.
- **Try it:**
  1. Go outside. Point the phone at buildings across the street, not the ground.
  2. Watch the horizontal error drop from GPS level (~10 m) to a metre or two.
  3. Tap **CHECK VPS** to see whether Google has VPS coverage at this spot.
- **Remember:**
  - If any other tab says "no Geospatial fix", come here first.
  - `ErrorNotAuthorized` = key missing, wrong, or ARCore API not enabled.
  - **COPY** and **GOOGLE MAPS** help you check your position.
- **In code:** `AREarthManager.CameraGeospatialPose` (in `EarthMode.cs`)

### PLACE: put something at a real spot (Core)
- **What it is:** Tap a building, the street or the floor to drop an anchor at that real-world spot. Anchors are saved and can be restored after a restart.
- **Try it:**
  1. Wait for a Geospatial fix. Set the anchor button to **TERRAIN** and tap a landmark on the ground (a lamp post, a bench).
  2. Close the app, open it again, go to **PLACE** and tap **RESTORE**.
  3. Does the anchor land on the same landmark? How far off is it?
- **Remember:**
  - We save coordinates, not the anchor. RESTORE creates a new anchor from them.
  - The tap hits Streetscape geometry first, then AR planes.
- **In code:** `AREarthManager.Convert(hitPose)`, then `ResolveAnchorOnTerrainAsync(...)` (in `PlaceMode.cs`)

### MONSTERS: the game (Show)
- **What it is:** Monsters spawn at real coordinates around you. Find them on the OpenStreetMap map, switch to AR, tap to catch.
- **Try it:**
  1. Find monsters on the map, then tap **AR VIEW**.
  2. Look around and tap a monster to throw a ball.
  3. Tap the anchor button to cycle **TERRAIN → ROOFTOP → WGS84** and see where the monsters stand now.
- **Remember:**
  - Without a Geospatial fix, the nearest monster just appears 3 m in front of you.
  - The game only uses Geospatial when its error is under 20 m, otherwise GPS.
- **In code:** `ResolveAnchorOnTerrainAsync(lat, lng, 0, eunRotation)` (in `MonstersMode.cs`)

### STREETSCAPE: Google's 3D city (Show)
- **What it is:** Google's simplified building (blue; purple for detailed buildings with roof shapes, called LOD2) and terrain (green) meshes within about 100 m. Tap to paint them. **DEPTH** hides virtual objects behind real buildings.
- **Try it:**
  1. Wait for tracking until meshes appear over the buildings.
  2. Tap a building to put a paint splat on it.
  3. Tap **DEPTH** so it reads DEPTH: ON, and walk so a splat goes behind a corner.
- **Remember:**
  - The meshes come from Google's map data, not from your phone scanning.
  - Depth needs a phone that supports ARCore depth.
- **In code:** `RaycastStreetscapeGeometry(screenPosition, ref hits)` (in `StreetscapeMode.cs`)

### SEMANTICS: what is in the picture? (Show)
- **What it is:** An on-device ML model labels every camera pixel: sky, building, tree, road, sidewalk, person, vehicle, water...
- **Try it:**
  1. Outdoors, open the tab. It first checks whether your phone supports it.
  2. Point at a street and read the percentages.
  3. **OVERLAY** shows the colours; **FLIP** if they look upside down.
- **Remember:**
  - Outdoor scenes only, and not every phone supports it.
  - Game idea: birds only in the sky, monsters only on sidewalks.
- **In code:** `ARSemanticManager.GetSemanticLabelFraction(SemanticLabel.Sky)` (in `SemanticsMode.cs`)

### RECORD: take the outdoors inside (Backup)
- **What it is:** Saves the camera and motion sensors to an MP4 file, then replays it instead of the live camera.
- **Try it:**
  1. Outside: **RECORD**, walk past some buildings, **STOP**.
  2. Inside: **REPLAY LAST**, then switch to other tabs.
  3. **LIVE CAMERA** goes back to normal.
- **Remember:**
  - Replays can track slightly differently each time.
  - Whether Geospatial works on a replay still needs testing. GPS in the EARTH tab stays live.
- **In code:** `ARRecordingManager.StartRecording(config)` (in `RecordMode.cs`)

### CLOUD: share an anchor between phones (Extra)
- **What it is:** Place a cube, let ARCore learn the spot, upload it (HOST). Another phone downloads it by its id (RESOLVE). Works indoors, no Street View needed.
- **Try it:**
  1. Tap the white grid to place a cube. Walk around it until quality says **Good**.
  2. **HOST**, then **COPY ID** and send it to a classmate.
  3. They **PASTE ID**, look at the same spot and **RESOLVE**.
- **Remember:**
  - Cloud Anchors use what the camera saw, not GPS or Street View.
  - With our API key an id lives 1 day. Up to 365 days needs keyless (OAuth) sign-in.
- **In code:** `HostCloudAnchorAsync(anchor, 1)` / `ResolveCloudAnchorAsync(id)` (in `CloudAnchorsMode.cs`)

---

## Seven things to remember

1. Geospatial needs **outdoors and buildings in view**. Indoors you only get GPS.
2. **Read the error estimate** before trusting a position: a few metres is good, 20 m is GPS.
3. **Altitude is above the ellipsoid**, not sea level.
4. Pick the anchor for the height: **Terrain** = ground, **Rooftop** = roof, **WGS84** = exact.
5. A tap is **Unity space → `Convert` → lat/lng/alt**. Save coordinates, not objects.
6. **Never commit an API key.** Use the environment variable.
7. **Record once outside**, debug inside.

---

## Install and run

1. On the phone: Android 10 or newer, *Google Play Services for AR* up to date, developer mode + USB debugging on.
2. Get `GeoMonsters.apk` from the lecturer (or build it, see the setup guide). Copy it to the phone and tap it to install. With `adb` on your PATH: `adb install -r GeoMonsters.apk`.
3. Allow **camera** and **precise location**. If you denied one, allow it in Android settings and restart the app.
4. Go outside, start in **EARTH**, and wait for "Good" or "Excellent".

The **i** button (top right) opens a debug panel with the session, Earth and config state.

**Editor test without a phone:** press Play in Unity. A mock location puts you at Karlsplatz, Vienna: W/S walks, A/D moves sideways, Q/E turns. AR does not run in the editor, but the map, spawning and UI do.

## When something doesn't work

| You see | It means | Do this |
|---|---|---|
| Earth: `ErrorNotAuthorized` | No valid key in the build | Rebuild with `GEOMONSTERS_ARCORE_API_KEY` set (setup guide, Part D) |
| Tracking stays `None` / error 20 m+ | Indoors, or only sky and ground in view | Go outside, point at buildings across the street |
| VPS: `Unavailable` | No Street View coverage here | Try a bigger street; check coverage in Google Maps Street View |
| Anchor floats or is in the ground | Wrong height reference | Use **Terrain** for things on the ground |
| SEMANTICS: "not supported" | Phone has no Scene Semantics | Watch on a classmate's phone |
| Monster is right in front of you | No Geospatial fix (fallback) | That's on purpose: indoors the game still works |

Setup from zero (Unity, packages, Google Cloud key): [2026-geospatial-setup-guide.md](2026-geospatial-setup-guide.md)
