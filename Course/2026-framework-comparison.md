# Framework comparison for the location-based track (checked 4 Dec 2026)

Every version and date below was read on the vendor's own site, the Unity release API or package registry, or GitHub releases on 2026-12-04. Full notes and links are in `research/2026-12-04-sonnet-ar-sdks-live-check.md` and `research/2026-12-04-sonnet-maps-splats-live-check.md`.

**Survival** = how likely the tool still works for the course in 2 years. **Course fit** = how well it fits a 4–5 hour spatial-computing block. Both are rated out of 5 stars (★★★★★ = best).

## 1. Base: engine and AR layer

| Tool | Latest (date) | Unity support | Platforms | Survival | Note |
|---|---|---|---|---|---|
| **Unity 6.3 LTS** | 6000.3.30f1 (3 Dec 2026) | – | all | ★★★★★ | Supported until Dec 2027. 6.6 (6000.6.12f1) is newer but not LTS. 6.0 LTS support ended Oct 2026. No next LTS announced. |
| **AR Foundation 6** + ARCore/ARKit XR Plugins | 6.7.1 (28 Oct 2026) | 6000.0+ | Android, iOS | ★★★★★ | Keep all three packages at the same version. 7.0 preview needs Unity 7 alpha, so don't use it. |

## 2. Positioning and AR: how content gets to a real place

| Tool | Latest (date) | Unity | Platforms | Free for students | Survival | Course fit | Verdict |
|---|---|---|---|---|---|---|---|
| **Google ARCore Geospatial** (ARCore Extensions) | 1.57.0 (16 Oct 2026) | AR Foundation 6 since 1.48 (works on 6.3 LTS) | Android, iOS (Xcode 16+) | Free under quota; Cloud project needed, billing unclear | ★★★★☆ | ★★★★★ | **Main path.** Street View VPS in Vienna, place anchors by lat/long, rooftop/terrain anchors. One Google Cloud key. Risk: 1.57 only fixed bugs, so Google is in maintenance mode. |
| **GPS + compass only** (Unity Location Service) | built in | any | any | free | ★★★★★ | ★★★★☆ | **Fallback** for iOS or no-key cases. 5–20 m accuracy is enough for "walk to the relic". |
| **Niantic Spatial SDK (NSDK)** | 4.5.0 (12 Nov 2026) | **pinned to 6000.3.14f1 only** | Android, iOS, Quest 3 | Free: ~1,500 VPS/month, 5 seats, no commercial use | ★★☆☆☆ | ★★☆☆☆ | **Demo only.** Best meshing and VPS, but the company pivoted to enterprise/defense and in one year dropped SharedAR, API keys, public POIs, the Maps SDK, 8th Wall hosting and Lightship.dev. VPS needs your own Scaniverse scan of the site. |
| **Immersal** (Hexagon) | 2.5.0 (Nov 2026) | 6000.x LTS / 2022.3, AR Foundation 5.1+ | phones, HoloLens, ML2, web | Free: maps up to 100 images | ★★★☆☆ | ★★☆☆☆ | Good VPS for *your own* scanned spot, but it is another account and scan step. Mention only. |
| **ARKit geo anchors** | sample only | AR Foundation sample + native interop | iOS, mapped cities only | free | ★★☆☆☆ | ★☆☆☆☆ | Skip. Geospatial covers iOS. |
| **MultiSet VPS** | 2.0.0 (Oct 2026) | 6000.3.11f1+ | Android, iOS | 30-day trial | ★★☆☆☆ | ★☆☆☆☆ | Indoor/industrial. Skip. |
| **8th Wall** | hosted platform retired 28 Feb 2026 | not Unity | web | open-source utilities | ★☆☆☆☆ | ☆☆☆☆☆ | History slide only. |

## 3. Maps and 3D world: what the player sees around them

| Tool | Latest (date) | Unity | Pipeline / platforms | Free for students | Survival | Course fit | Verdict |
|---|---|---|---|---|---|---|---|
| **Cesium for Unity** | 1.27.0 (2 Dec 2026) | 2022.3+ (6000.x works; exact test range unverified) | BiRP/URP/HDRP; desktop, Android, iOS, web | Apache-2.0; ion Community tier free for unfunded teaching | ★★★★★ | ★★★☆☆ | **Lecture demo.** Monthly releases for two years. 1.27 adds Gaussian splat tilesets. Use Cesium World Terrain + OSM Buildings. |
| **Google Photorealistic 3D Tiles** | – | via Cesium | – | **HTTP 403 for new Austrian-billed projects** (since 8 Jul 2025) | ★☆☆☆☆ (for us) | ☆☆☆☆☆ | Can't use it in the course. Show a video. |
| **Mapbox Maps SDK for Unity** | 3.2.0 (20 Oct 2026) | 2022.3 main; **6000.x "best effort"** | **URP only; iOS and Android only** | Mobile free up to 25,000 MAU | ★★★☆☆ | ★★★☆☆ | **Optional** map screen. Ships a `LocationBasedGame` sample and minimap. Unity 6 not officially supported; Landmarks 3D is in preview. |
| **ArcGIS Maps SDK for Unity** (Esri) | 2.5.0 (Dec 2026) | 6.x (6.5 dropped; full list unverified) | desktop, Android 10+, iOS | free developer account; education terms unverified | ★★★★☆ | ★★☆☆☆ | Strongest geo-data stack, and 2.5 shows **splats on phones**. Heavy GIS concepts and another account. Mention as "where it's going". |
| **Niantic Maps SDK** | dead since Oct 2025 | – | – | – | ☆☆☆☆☆ | – | Graveyard slide. |

## 4. Scan and splat: capture a place, play in it

| Tool | Latest (date) | Unity / platforms | Free | Survival | Course fit | Verdict |
|---|---|---|---|---|---|---|
| **Scaniverse** (Niantic Spatial) | live app | iOS, Android, web; exports SPZ/PLY splats, GLB/USDZ meshes | on-device scan free (export terms unverified) | ★★★☆☆ | ★★★★★ | **Use it.** Students scan on their phone in 2 minutes. |
| **aras-p UnityGaussianSplatting** | 2.0.0 (2 Nov 2026) | 2022.3 / 6000.0, "should work" 6000.3+; D3D12/Metal/Vulkan; **desktop** | MIT | ★★☆☆☆ (no further development) | ★★★★☆ | **Desktop viewer.** Drag in the .spz file, it renders. |
| **gsplat-unity** | 1.4.0 (~Jul 2026) | Unity 2021+; tested on Android | MIT | ★★☆☆☆ (one maintainer) | ★★☆☆☆ | Backup if a phone build is wanted. |
| **Cesium 1.27 splat tilesets** | 1.27.0 | see Cesium | free | ★★★★☆ | ★★☆☆☆ | Splats on the globe. Brand new; demo only. |
| **ArcGIS 2.5 splat layers** | 2.5.0 | desktop + mobile | account needed | ★★★★☆ | ★★☆☆☆ | Only vendor-supported mobile splats. Mention. |
| **Unity first-party splats** | none announced | – | – | – | – | Nothing on Unity's roadmap. |

## 5. Who dies next? (our bet, Dec 2026)

1. **Niantic NSDK**: the most likely to break again. Fourth rename and auth change in three years, pinned to one Unity patch, and the owner now sells to industry. Use it as a demo and don't build the course on it.
2. **aras-p splat renderer**: will not die suddenly, but it is frozen. It will stop compiling on some future Unity version.
3. **Mapbox for Unity**: alive, but Unity 6 is "best effort" and it was nearly dead in 2024. It could be dropped quietly.
4. **Google Geospatial**: safest of the AR options, but the latest release only fixed bugs. Google has killed AR products before (Tango, Maps SDK for Unity). That is why the starter wraps it behind `IGeoProvider`.
5. **Safe**: Unity 6.3 LTS, AR Foundation, Cesium, ArcGIS (paid companies with regular releases).

## 6. Decision for 4–5 hours

Teach **one** stack hands-on and show the rest:

- **Hands-on:** Unity 6.3 LTS + AR Foundation 6.7 + ARCore Geospatial 1.57, behind `IGeoProvider` (Mock / GPS / Geospatial). Plus Scaniverse → aras-p splat viewer as a short second exercise.
- **Shown (live demo or video):** Niantic NSDK meshing/VPS, Cesium globe + splat tileset, Mapbox map screen, ArcGIS mobile splats.
- **Removed from last year's hands-on:** Niantic samples. ARDK 3 needs lightship.dev, which is shutting down, and NSDK needs exactly 6000.3.14f1.
