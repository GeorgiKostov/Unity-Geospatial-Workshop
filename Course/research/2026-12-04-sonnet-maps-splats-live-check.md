# Maps and splat SDKs: live check on official sources
Author: Sonnet 5.5 research agent. Date: 2026-12-04, about 08:40 UTC. Method: GitHub REST API (releases, tags, readme), raw package.json, and official vendor pages. Anything unconfirmed is marked UNVERIFIED.

## 1. Cesium for Unity
| Fact | Finding | Source |
|---|---|---|
| Latest | **v1.27.0**: the GitHub release went up 2026-12-02 10:00 UTC, and the changelog dates it 2026-12-01 | api.github.com/repos/CesiumGS/cesium-unity/releases |
| Gaussian splats | **Confirmed**: "Added support for gaussian splat tilesets". D3D12, Metal and Vulkan only. HDRP and URP get an auto-setup prompt | release notes v1.27.0 |
| Other | Basic 3D Tiles 2.0 / glTF 2.1 loading by URL; web build performance fixes | release notes |
| Unity | `package.json` sets 2022.3 as the minimum. The Quickstart still says 2021.3.2f1 (stale). Web builds need Unity 6+. Whether 6000.3 or 6000.6 is tested: UNVERIFIED | package.json; cesium.com/learn/unity/unity-quickstart/ |
| Pipelines | Built-in, URP, HDRP | Quickstart |
| Platforms | Windows, macOS, Android ARM64/x86-64, iOS, UWP, Web (Unity 6+). Quest is not listed (in principle Android ARM64, UNVERIFIED) | README |
| License | Apache-2.0 | README |
| Cesium ion Community tier | $0, personal and non-commercial use; "unfunded educational activities" are allowed. 10 GB storage, 15 GB/month streaming, Google P3DT 1,000 root tiles/month, 50,000 geocodes. Commercial plan: $149/month | cesium.com/platform/cesium-ion/pricing/ |
| Health | 12 monthly releases in 12 months (v1.20.0 2025-12-01 to v1.27.0 2026-12-02). Not archived | releases API |

Outlook: **likely to survive 2+ years.**

## 2. Google Photorealistic 3D Tiles: EEA restriction
| Fact | Finding | Source |
|---|---|---|
| Who | Projects linked to a billing account with an EEA address (Austria included). The rule depends on the billing address, not on where the user is | developers.google.com/maps/comms/eea/map-tiles |
| From | 8 July 2025 | same |
| Blocked | Projects created after that date with EEA billing, and projects that left the "Unmodified State" (adding a new feature, platform or map counts as a change) | same + developers.google.com/maps/comms/eea/faq |
| Effect | HTTP 403 for photorealistic 3D tiles. Satellite 2D tiles are also unavailable | same |
| Exceptions | None for new projects. Old, never-changed projects are grandfathered, which is unsafe to rely on for a course | FAQ |
| Via Cesium ion | ion lists P3DT on the free tier. Whether that works for an EEA-billed project: UNVERIFIED | |

Outlook: **at risk for EU teaching.** Plan on a non-Google tile source.

## 3. Mapbox Maps SDK for Unity
| Fact | Finding | Source |
|---|---|---|
| Latest | **v3.2.0, 2026-10-20** (the only GitHub Release; older versions are tags). Last push 2026-12-03 | releases/tags API |
| Unity | Minimum 2022.3 LTS (primary target). 2021.3 and **6000.x best-effort**. 2023.x untested | README |
| Pipeline | **URP only**. Needs Burst, Input System, glTFast 6.18+, meshopt | README |
| Platforms | **iOS and Android only** (editor on Windows/macOS). No standalone, WebGL or visionOS | README |
| 3.2.0 | Landmarks module (preview, 3D buildings), traffic-aware routing, a Minimap prefab, a **`LocationBasedGame` sample**, the Directions API | release notes |
| Pricing | Mobile SDKs free up to 25,000 MAU; Directions 100k/month. No education programme listed | mapbox.com/pricing |

Outlook: **likely to survive 2+ years, with caveats** (URP and mobile only; Landmarks is preview).

## 4. ArcGIS Maps SDK for Unity
| Fact | Finding | Source |
|---|---|---|
| Latest | **2.5.0, December 2026** (exact day not shown). 2.4.0 August 2026 | developers.arcgis.com/unity-sdk/ ; release-notes-2-5-0 |
| Unity | 2.5.0 drops Unity 6.5 support. The full supported list is UNVERIFIED (system requirements page empty) | release notes 2.5.0 |
| Platforms | Windows, macOS (Apple silicon only), Android API 29+, iOS. Ubuntu is deprecated | release notes 2.5.0 |
| Splats | 2.4 added georeferenced splat layers (desktop). **2.5 adds Android and iOS.** Known issues: always opaque; Mali + GLES may not render (use Vulkan) | release notes 2.5.0 |
| Licensing | Needs a free ArcGIS Location Platform or Online account. Education terms UNVERIFIED | developers.arcgis.com/unity-sdk/ |
| Health | Releases about every 3–4 months; Esri-backed | |

Outlook: **likely to survive 2+ years.**

## 5. Splat renderers and Scaniverse
| Item | Finding | Source |
|---|---|---|
| aras-p/UnityGaussianSplatting | **v2.0.0, 2026-11-02.** README: no significant further development planned. Reads .ply/.spz (SPZ 4), editing removed, global sorting and stochastic rendering added. Samples for 2022.3 BiRP and 6000.0 URP/HDRP; "should also work" on 6000.3, 6000.6 and 7000.0. D3D12, Metal and Vulkan only. Mobile "may or might not work" | releases API; README |
| wuyize25/gsplat-unity | **v1.4.0** (a tag, about late July 2026, UNVERIFIED). Last commit 2026-08-02. Unity 2021+, BiRP/URP/HDRP, PLY and SPZ v1–4, tested on Windows, Mac and Android. Needs Gamma color space | tags API; package.json; README |
| Unity first-party | None announced. 6000.6 is current, 6000.7 beta, 7000.0 alpha; 6000.3 and 6000.0 are LTS | docs.unity.com 6000.6 what's new |
| Scaniverse | scaniverse.com redirects to nianticspatial.com/products/capture. Owner: Niantic Spatial. Web, iOS and Android apps; exports SPZ/PLY splats and GLB/USDZ meshes. Free-tier export UNVERIFIED | nianticspatial.com/products/capture |

Outlook: aras-p **maintenance-only**; gsplat-unity **at risk (single maintainer)**; Scaniverse **likely to survive**.

## 6. Other map options
- **MapTiler**: no Unity SDK. It is used as a tile source inside Cesium for Unity. Likely to survive as a tile source.
- **MeshMap/LocationBasedARSample**: community sample for Unity 6, activity unverified. At risk.

## Takeaways
- Google P3DT is unavailable for new Austrian-billed projects. Use Cesium World Terrain + OSM Buildings, Mapbox, or ArcGIS.
- Mapbox 3.2 and ArcGIS 2.5 are the map SDKs documented for phones. ArcGIS 2.5 is the only vendor-maintained option with splats on mobile.
