# Unity Geospatial Workshop: Geo Labs

A Unity project for location-based AR with Google's ARCore Geospatial API. It is a set of small **labs**, each one scene with one short, commented script that teaches one idea, plus an empty starter for your own app. It was built for the "Putting it on the map" workshop (Spatial Computing, WS 2026).

| Lab | What you learn | Where |
|---|---|---|
| 1 GPS only | The phone's GPS and compass, and why they are 5–50 m off | anywhere |
| 2 VPS | ARCore Geospatial: the camera is matched against Street View for metre accuracy | outdoors |
| 3 Map tiles | A 2D map from OpenStreetMap tiles, and the zoom/x/y maths behind it | anywhere |
| 4 Pin it | Paste coordinates from Google Maps and an object appears there: size, height, anchor type | outdoors |
| 5 Monsters | A tiny game: monsters spawn around you, find them on the map, catch them in AR | outdoors |
| 6 Streetscape | Google's 3D buildings around you; hide things behind real walls | outdoors |
| 7 Scene Semantics | Every camera pixel labelled: sky, building, road, person… | outdoors |
| 8 Record & Replay | Record a walk outside, replay it indoors; the other labs work on the replay | anywhere |
| 9 Places | Real cafés, castles and churches from OpenStreetMap, pinned around you and on the map | outdoors |
| Your App | One pinned cube and an empty `MyApp.cs` to start your own idea | |

**Just want to try it?** Download the ready-made APK from [Releases](https://github.com/GeorgiKostov/Unity-Geospatial-Workshop/releases/latest), open it on your Android phone and allow installing. It uses the course's ARCore key, which is switched off after the course; after that, build your own (below).

## What you need

- **Unity 6000.5.4f1** with the Android Build Support module (tick OpenJDK and the Android SDK & NDK)
- **An Android phone** on the [ARCore supported devices list](https://developers.google.com/ar/devices), plus a USB cable
- **An ARCore API key**, for full Geospatial (VPS). In the workshop your lecturer gives you one. Without a key the app still runs, on GPS only.

## Start

1. Clone the repo. That's the way to do it, because `git pull` then gets you every fix:
   ```bash
   git clone https://github.com/GeorgiKostov/Unity-Geospatial-Workshop.git
   ```
   GitHub Desktop works too (*File → Clone repository*). Only if you can't use Git: *Code → Download ZIP*. Either way, use a short path without special characters, such as `C:\Unity\`. Do this at home: the first import takes about 10 minutes.
2. In Unity Hub, open the `GeospatialDemo/` folder.
3. **Geo Monsters → 0. Set API key…**: paste the key and click **Save**. You do this once per computer.
4. Switch the platform to Android (*File → Build Profiles → Android → Switch Platform*) and build with **Geo Monsters → 3. Build APK**.
5. Go outside. Geospatial needs streets and buildings in view.

In the Unity editor every lab runs with a fake location on the FH Hagenberg campus (move with WASD, turn with Q/E). AR itself only runs on the phone.

## Pin your own object (2 minutes)

1. Open `Assets/GeoMonsters/Scenes/Lab99_YourApp` (or any lab scene).
2. *GameObject → 3D Object → Cube*, then *Add Component → GeoPin*.
3. In Google Maps, right-click a spot and click the numbers to copy them. Paste them into **Coordinates**.
4. Set **Size** (metres), **Height Above Ground** and **Anchor Type** (Terrain, Rooftop or WGS84). Press Play.

## Ideas to build

- **Treasure hunt:** hide a few GeoPins, show "warmer / colder" from the distance.
- **Audio tour:** play a clip when someone gets within 20 m of a pin.
- **AR signs:** big labels on rooftop anchors.
- **Territory game:** colour the map tiles you have walked through.
- **Ghost walls:** hide monsters behind real buildings with Streetscape.

## What's here

| Path | What it is |
|---|---|
| `GeospatialDemo/` | The Unity project. Scenes in `Assets/GeoMonsters/Scenes`, one script per lab in `Assets/GeoMonsters/Scripts/Labs` |
| `Docs/student-guide.md` | The ideas in plain words, what each lab shows, and troubleshooting |
| `Docs/setup-guide.md` | Run the demo, rebuild it from an empty project, set up the API key |
| `AGENTS.md` | Context for AI coding assistants (Claude Code, Codex, Cursor and so on) |

## Never commit your API key

This repo is public. **0. Set API key** saves the key in Unity's preferences on your computer, outside the project. Every Android build copies it into the ARCore settings just before building and blanks it again straight after, so it never stays in a project file. The environment variable `GEOMONSTERS_ARCORE_API_KEY` works too, and wins if it is set.
