# Geo Monsters: ARCore Geospatial demo (WS 2026/27)

A Pokémon-like location-based AR demo:
- **Map:** OpenStreetMap tiles and monster markers.
- **AR view:** monsters on Geospatial Terrain, Rooftop or WGS84 anchors, plus Streetscape building meshes.
- **Catching:** tap a monster to catch it.
- **Location fallback:** Geospatial, then GPS, then an editor mock, all behind `IGeoProvider`.

- Unity **6000.5.4f1**, AR Foundation / ARCore XR Plugin **6.7.1**, ARCore Extensions **1.57.0**. The extensions are embedded in `Packages/` with a patch so they compile without the iOS module.
- Menu **Geo Monsters → 1. Configure / 2. Rebuild scene / 3. Build APK**. The APK goes to `Builds/GeoMonsters.apk`.
- The API key comes from the environment variable `GEOMONSTERS_ARCORE_API_KEY`. Never commit a key: this repo is public.

Full step-by-step guide: [../Course/2026-geospatial-setup-guide.md](../Course/2026-geospatial-setup-guide.md)
