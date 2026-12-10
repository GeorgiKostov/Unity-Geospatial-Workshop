# Unity Geospatial Workshop: Geo Monsters

A Unity demo of Google's ARCore Geospatial API: you pin content to real places on Earth and catch monsters on your street. It was built for the "Putting it on the map" workshop (Spatial Computing, WS 2026).

## What you need

- **Unity 6000.5.4f1** with the Android Build Support module (tick OpenJDK and the Android SDK & NDK)
- **An Android phone** on the [ARCore supported devices list](https://developers.google.com/ar/devices), plus a USB cable
- **An ARCore API key** from your own Google Cloud project, for full Geospatial. Without a key the app falls back to GPS. The setup guide explains how to get one.

## Start

1. Clone the repo. That's the way to do it, because `git pull` then gets you every fix:
   ```bash
   git clone https://github.com/GeorgiKostov/Unity-Geospatial-Workshop.git
   ```
   GitHub Desktop works too (*File → Clone repository*). Only if you can't use Git: *Code → Download ZIP*. Either way, use a short path without special characters, such as `C:\Unity\`. Do this at home: the first import takes about 10 minutes.
2. In Unity Hub, open the `GeospatialDemo/` folder.
3. Switch the platform to Android and build with **Geo Monsters → 3. Build APK**.
4. Go outside. Geospatial needs streets and buildings in view.

## What's here

| Path | What it is |
|---|---|
| `GeospatialDemo/` | The Unity project: one scene with seven tabs (Earth, Place, Monsters, Streetscape, Semantics, Record, Cloud) |
| `Docs/student-guide.md` | The ideas in plain words, what each tab shows, and troubleshooting |
| `Docs/setup-guide.md` | Run the demo, rebuild it from an empty project, set up the API key |
| `AGENTS.md` | Context for AI coding assistants (Claude Code, Codex, Cursor and so on) |

## Never commit your API key

This repo is public. The build reads the key from the environment variable `GEOMONSTERS_ARCORE_API_KEY`, so it never has to live in a file.
