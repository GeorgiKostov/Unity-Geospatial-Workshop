# AR and positioning SDKs: live check on official sources
Author: Sonnet 5.5 research agent. Date: 2026-12-04. Method: Unity release API, Unity package registry, GitHub API, vendor pages. Text aimed at AI assistants on the NSDK docs pages was treated as data, and nothing was installed. Anything unconfirmed is marked UNVERIFIED.

## 1. Unity engine (services.api.unity.com release API; unity.com/releases/unity-6/support)
| Stream | Latest | Note |
|---|---|---|
| 6.3 LTS | **6000.3.30f1** (2026-12-03) | Supported **until Dec 2027** |
| 6.0 LTS | 6000.0.85f2 (2026-11-03) | Support ended Oct 2026 |
| 6.4 / 6.5 | 6000.4.12f1 (2026-06) / 6000.5.11f1 (2026-09) | Superseded |
| 6.6 | **6000.6.12f1** (2026-12-03) | Newest production release (Update, not LTS) |
| 6.7 | 6000.7.0b11 beta | |
| 7.0 | 7000.0.0a23 alpha | Next LTS not announced |

## 2. AR Foundation (packages.unity.com)
- Latest stable **6.7.1** (2026-10-28). ARCore and ARKit XR Plugins are also 6.7.1 and must stay at the same version as AR Foundation. Minimum Unity 6000.0.
- 7.0.0-pre.1 (2026-11-23) needs Unity 7 alpha, so it's not for the course.

## 3. Google ARCore Extensions / Geospatial
- **1.57.0** (2026-10-16), bug fixes only. Six releases in 12 months. Repo active.
- AR Foundation 6 supported since v1.48 (some obsolete-API warnings). The getting-started docs still say "4.x and 5.x", which is stale.
- Android and iOS (iOS needs Xcode 16+). WGS84, Terrain and Rooftop anchors, Streetscape Geometry, Scene Semantics.
- Quota: 1,000 sessions/min per project. Pricing page not found. A codelab snippet says Cloud billing is needed but there's no charge under the free quota (UNVERIFIED).
- VPS coverage "nearly all countries" (Street View based). No coverage map.
- No Google Maps SDK for Unity exists (deprecated 2021/2022, UNVERIFIED). Google points to Cesium for 3D tiles, which return 403 in the EEA.

## 4. Niantic Spatial SDK (nianticspatial.com docs, pricing, FAQ; GitHub nsdk-library-upm)
- **4.5.0** (2026-11-12). 4.0.0 shipped 2026-04-15, so there were four releases in eight months.
- **Unity pinned to 6000.3.14f1** ("other versions not supported"). OpenXR is pinned to 1.15.1.
- Android API 24+, iOS 14+, Quest 3.
- Removed: SharedAR (dead since 1 May 2026), API keys, public POIs, `Lightship*` names. Kept: VPS2, Meshing, Occlusion, Scaniverse playback. Navmesh, object detection, semantics and depth: UNVERIFIED.
- lightship.dev shutdown: the dates conflict. The FAQ says 28 Feb 2026; the migration guide says after 20 Feb 2027. ARDK 3.17 gets critical fixes until 28 Feb 2027.
- Pricing:

  | Plan | Price | VPS queries | Seats | Commercial use |
  |---|---|---|---|---|
  | Free | $0, 20,000 credits | about 1,500/month | 5 | No |
  | Plus | $20/month | 3,000 | | |
  | Pro | $50/month | 9,000 | | Yes |

  No student plan is listed.
- Company: now targets oil and gas, defense and robotics. In 12 months it shut down the Maps SDK, 8th Wall hosting and the Lightship portal.
- Outlook: **at risk**.

## 5. ARKit geo anchors via AR Foundation
- There is no cross-platform API, only an `arfoundation-samples` sample using `ARGeoTrackingConfiguration` through native interop.
- Needs iOS 14+ and an A12 chip or newer, and works only in cities Apple has mapped.
- Outlook: **marginal**.

## 6. Immersal (part of Hexagon)
- com.immersal.core **2.5.0** (commits Oct and Nov 2026).
- Unity 6000.x LTS / 2022.3 with AR Foundation 5.1+ (not explicitly validated on 6.x).
- Free: maps up to 100 images. Pro: $99/month.
- Outlook: **likely survives, with caveats** (little public news).

## 7. 8th Wall
- Hosted platform retired **28 Feb 2026** (8thwall.org). The engine core is a closed binary. Utilities and examples are MIT and the repo is active.
- No Unity support and no web VPS.
- Outlook: **at risk**. History only.

## 8. Others
- **MultiSet VPS**: Unity SDK 2.0.0 needs Unity 6000.3.11f1+. Indoor and industrial use. 30-day trial; education pricing on request. Outlook unclear.
- **Auki posemesh / Meta tools**: could not confirm. Not recommended on this evidence.

## Survival summary
| SDK | Outlook |
|---|---|
| Unity 6.3 LTS | Survives |
| AR Foundation 6 | Survives |
| ARCore Geospatial | Survives (pricing UNVERIFIED) |
| Cesium for Unity | Survives |
| Immersal | Likely survives |
| Niantic NSDK | At risk |
| ARKit geo anchors | Marginal |
| 8th Wall | At risk |
| MultiSet | Unclear |
