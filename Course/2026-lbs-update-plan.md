# Putting it on the map — 2026 update plan

Based on four Sonnet research reports (24 Nov 2026, in `research/`), spot-checked by Opus.
Verified directly: Peridot shutdown, 8th Wall open-source transition, EEA restriction on Google Photorealistic 3D Tiles.
Partly verified: iOS Geospatial build/crash problems on Unity 6 (real reports exist, exact cause unconfirmed).

## What changed since last year (Nov 2025)

| Item | Last year's deck | Now | Action |
|---|---|---|---|
| Niantic | One company | Games sold to Scopely ($3.5bn, closed May 2025), games team renamed **Scopely Explore** (Jul 2026); rest is **Niantic Spatial** (enterprise, robotics mapping) | Rewrite Niantic slide as a "split" story |
| Peridot | Live example | Delisted 14 May 2026, servers off 31 Aug 2026; lives on as Hello, Dot (Quest/Vision Pro) and Peridot Beyond (Snap Spectacles) | Move to graveyard; use as "mobile → glasses" pivot story |
| 8th Wall | Live framework | Hosted platform ended 28 Feb 2026, open source (MIT, no SLAM) at 8thwall.org, hosted projects through Feb 2027 | Move to history |
| Niantic Maps SDK for Unity | Framework | Sunset Jul–Oct 2025 | Drop / history |
| Lightship ARDK | Framework | Now **Niantic Spatial SDK 4.x** (4.5.0), lightship.dev closes 20 Feb 2027, VPS 2.0 (Apr 2026) | Update |
| Mapbox Unity SDK | Framework | Still alive: v3.2.0 (Oct 2026), Landmarks 3D module; Unity 6 "best effort" | Keep, update |
| Google 3D Tiles | Framework | Blocked (403) for EEA-billed projects created/modified after 8 Jul 2025 → affects Austria | Keep with big caveat |
| ARCore Geospatial | Framework | Extensions 1.57.0 (Oct 2026), full AR Foundation 6 support; preview on Android XR | Keep, it's the main hands-on stack |
| Cesium for Unity | Framework | 1.26.1 (Oct 2026), Bentley-owned, ion free for non-commercial use | Keep |
| Ingress | Example | Live under Niantic Spatial, lost portal nominations/OPR/Overclock (Mar 2026) | Update |
| Zombies, Run! | Example | Co-creator Naomi Alderman bought the franchise (Nov 2025) | Update |
| Pokémon GO | Example | 10th anniversary, 800M+ lifetime players, >$1bn revenue 2025 | Update numbers |
| Minecraft Earth, Wizards Unite, Catan, Witcher | Examples | Long dead | Merge into one graveyard slide |

## Proposed deck outline (style: like "Gamification & The Dark Arts")

1. **Press start**: cover, about me, projects (Ocean Maps, NXRT, City Games Vienna)
2. **The past**: BotFighters → Geocaching → Ingress → the Niantic era
3. **The great split (2025–26)**: Scopely buys the games, Niantic Spatial goes enterprise; graveyard slide (Minecraft Earth … Peridot, 8th Wall hosting, Niantic Maps SDK) + "why they died" lessons
4. **Who's still standing**: Pokémon GO at 10, Monster Hunter Now (shrinking), Pikmin Bloom (record year), Ingress, Zombies Run, Geocaching, Dragon Quest Walk; LBS beyond games: Snap Map, Google Ask Maps / Immersive Navigation, Strava, GeoGuessr; Kojima × Niantic Spatial "ODRADEK" prototype
5. **How it works**: location tech (GNSS, maps), AR features (reuse last year's motion tracking/depth slides), VPS & Geospatial API, 3D tiles (+EEA caveat), 3D capture: Gaussian splats / Scaniverse
6. **Unity workflow today**: stack diagram Unity 6.3 LTS + AR Foundation 6 + ARCore Extensions / Niantic Spatial SDK / Cesium / Mapbox / ArcGIS / Immersal; decision table "which tool for what"
7. **Best practices**: Niantic VPS site guidelines, safety & trespassing, rural vs. urban density, battery, GPS accuracy & spoofing, privacy by design
8. **Where is it all going**: Large Geospatial Model + the Pokémon GO scan-data controversy (Trouw, Jun 2026), AI that sees where you are, glasses (Android XR glasses 10 Dec, Meta Ray-Ban Display, Snap Specs), world models (Genie 4), EU AI Act timeline
9. **Build it**: workshop intro + updated "Play & Prototype" list

## Hands-on recommendation

- **Main stack:** Unity 6.3 LTS + AR Foundation 6 + ARCore Extensions (Geospatial API), starting from Google's official Geospatial sample. Android first.
- **Always-works fallback:** a thin `IGeoProvider` layer: Mock (editor/desk) / device GPS + compass / ARCore Geospatial. No accounts or cards needed for mock + GPS.
- **iOS students:** GPS + compass only, unless iOS Geospatial builds pass a test first (known crash/linker issues with Unity 6 + Xcode 26).
- **Niantic Spatial SDK:** optional lecturer demo (VPS needs a scanned site, about 1,500 free queries/month, enterprise focus).
- **Mini-project "Relic Hunt"** (2 × 3h + pre-flight): place relics at real coordinates around campus, walk to them, AR reveal + interaction.
- **To test before class:** whether the Google Cloud project / ARCore API needs billing or a card, exact AR Foundation patch, Android API 37 target in Unity.
