# Unity / LBS-AR developer tooling landscape (as of 2026-11-24)
Author: Sonnet 5.5 research pass. Method: web search + fetch of official docs, GitHub APIs, vendor blogs. Where a source gave no year/date or sources conflicted, marked UNVERIFIED. Source IDs [Sx] are listed in section 5.

## 1. Status table

| Tool | Status | Latest version / date | Unity support | Cost | Verdict |
|---|---|---|---|---|---|
| Niantic Spatial SDK (NSDK 4.x, ex-Lightship ARDK) | Active, renamed; 3.x is legacy | Docs show Release 4.5.0 (date not stated, UNVERIFIED); UPM repo pushed 2026-11-12 [S1,S2,S3] | Extends AR Foundation; setup page names Unity LTS or specifically 6000.0.74f1 (4.1.0 notes) [S4]; separate Quest 3 package [S3] | API-key auth removed in 4.0, "Enterprise Authentication" required [S1]; dev token via Scaniverse Web [S4]; free-tier terms conflict across sources (UNVERIFIED) [S5] | TEACH (AR + VPS option), warn about migration churn |
| Lightship ARDK 3.x | Legacy. Critical fixes only through Feb 2027; lightship.dev decommissioned Feb 20, 2027; SharedAR stopped May 1, 2026 [S1] | 3.17 | - | - | MENTION AS HISTORY |
| Niantic Maps SDK for Unity (Lightship Maps) | Sunset: support ended Jul 2025, repo removed Aug 2025, deactivated Oct 2025; Niantic recommends Mapbox or Esri [S6] | - | - | - | DROP (history only) |
| Niantic VPS 2.0 + Scaniverse (business) | Launched ~Apr 2026 [S7]; VPS2Session replaces VPS+WPS in NSDK 4 [S1] | NSDK 4.x | via NSDK | Scaniverse Free (20k credits/mo), Plus $20, Pro $50, Enterprise; commercial rights need Pro+ (search summary of pricing page, verify live) [S5] | TEACH (VPS concept); flag cost gating |
| Large Geospatial Model | Company strategy, powers VPS; ">30B posed images" is a secondary-source claim [S7,S8] | - | not a dev SDK | - | MENTION (concept slide) |
| 8th Wall | Hosted platform closed 2026-02-28 (login, cloud editor, Studio gone); published projects hosted until 2027-02-28 then deleted; engine framework MIT open source without SLAM; SLAM only in free binary-only "Distributed Engine Binary" (Jan 2026); VPS/Maps/Hand Tracking not included [S9,S10,S11] | - | Web, not Unity | Free | MENTION AS HISTORY / WebAR alternative |
| Niantic Studio (web) | Hosted Studio gone per [S9]; any current offering UNVERIFIED | - | - | - | DROP / UNVERIFIED |
| Google ARCore Extensions for AR Foundation (Geospatial API, Geospatial Creator) | Active | v1.57.0 2026-10-16 (bug fixes); v1.56.0 2026-09-04 (targetSdk -> Android API 37); v1.54.0 2026-04-22; v1.53.0 2026-03-10 (iOS Swift Package Manager alpha, Unity 6.3 compile fix) [S12,S13] | AR Foundation 6 / Unity 6 via arf6 branch (full since 1.48) [S13]; Geospatial Creator quickstart still says Unity 2021.3+ [S14] | Google Cloud project; quota/pricing specifics UNVERIFIED [S15] | TEACH (main geo-anchor path on phones) |
| Geospatial features: Terrain anchors, Rooftop anchors, Streetscape Geometry, Scene Semantics | Terrain anchors since 1.33; yaw accuracy API since 1.35 [S13]. Streetscape/Rooftop/Semantics not confirmed on pages I fetched; 2026 changes UNVERIFIED | - | - | - | TEACH |
| Google Photorealistic 3D Tiles / Map Tiles API | Active. 1,000 free root requests then $6/1,000 (tiered); billing per root tileset request; EEA billing address gets 403 (secondary summary of Google pricing page, verify) [S16] | - | via Cesium for Unity or own 3D Tiles loader | see left | TEACH, with EEA caveat |
| Android XR + ARCore for Jetpack XR | Geospatial API in preview for Jetpack XR (blog 2026-06-17); Jetpack XR ARCore 1.0.0 stable 2026-10-21, 1.1.0-alpha02 2026-11-18 [S17,S18]. Blog does not mention Unity | - | Unity 6.5 notes mention XREAL AURA via OpenXR + Android XR package [S19] | - | MENTION (what's coming) |
| Cesium for Unity | Active; Bentley acquired Cesium (announced Sep 2024), monthly releases continue [S20,S21] | v1.26.1 2026-10-29 (cesium-native 0.66.0); v1.25.0 2026-08-03 added Linux + Unity 6.5; Web needs Unity 6+ [S21] | Unity 6.5 confirmed; older minimum UNVERIFIED | ion Community free (non-commercial / under $50K revenue, 1,000 Google root tiles/mo); Commercial $149/mo individual, $524 team (5,000 tiles); Premium $499/$874 [S22] | TEACH (3D Tiles / globe) |
| Mapbox Unity SDK | NOT discontinued: v3.2.0 published 2026-10-20 (Landmarks 3D module preview, traffic directions, minimap, credentials allowlist, breaking changes); v3.1.1 Jul 2026; repo not archived [S23,S24] | 3.2.0 | Minimum Unity version not found (UNVERIFIED); needs Input System, glTFast for Landmarks | Mapbox token, usage-based free tier (numbers UNVERIFIED) | TEACH (vector/2D basemap). 2024 "dead" rumor was disputed and is now outdated [S24] |
| ArcGIS Maps SDK for Unity | Active | 2.4.0 Aug 2026 (Gaussian splat layers desktop-only, 3D Tiles improvements); 2.3.0 Apr 2026; 2.4 last to support Android 9; Unity 6.4 no longer supported [S25] | Unity 6 line; exact versions UNVERIFIED | Esri licensing, details UNVERIFIED | MENTION (enterprise GIS) |
| Immersal (Hexagon) | Active | Unity SDK 2.4.0 stable 2026-08-31 (Unity 6, tested 6.3 LTS); 2.3.0 2026-02-12; portal lists 2.5.0 (UNVERIFIED) [S26] | Unity 6 | UNVERIFIED | MENTION (indoor / custom VPS) |
| MultiSet AI | Active; v1.9.0 recent (exact date UNVERIFIED) [S27] | - | Unity 6.0+ (Quest guide recommends 6000.3.21f1) | UNVERIFIED | MENTION (alternative VPS) |
| Auki / posemesh | Nothing found | - | - | - | UNVERIFIED |
| Snap (Lens Studio / Specs) | Niantic Spatial VPS partnership announced AWE 2025; consumer Specs planned 2026 [S28]; launch status UNVERIFIED | - | no Unity | - | MENTION (non-Unity competitor) |
| Apple ARKit location anchors (ARGeoAnchor) | Unchanged since ARKit 4 (2020): geotracking only in supported areas, A12+ with GPS; no 2026 change found (UNVERIFIED) [S29] | AR Foundation docs have ARKit geo-anchor sample [S29] | via ARKit XR plugin | Free | TEACH briefly (iOS, limited cities) |
| Unity AR Foundation 6.x | Active | 6.5.1 (ARCore changelog entry dated 2026-08-27; mirror shows conflicting date); 6.4.2 2026-03-20; 6.6.0-pre.1 2026-05-20 [S19,S30] | Unity 6.x | Free | TEACH |
| Unity 6.3 LTS | Released 2025-12-04; supported to Dec 2027 (6.0 LTS to Oct 2026) [S31] | 6.3 LTS | - | - | Recommended editor |
| Overture Maps / OSM in Unity | No dedicated Unity package found; use Overture CLI to GeoJSON; monthly releases [S32]. Buildings licence reported inconsistently, check attribution page | - | DIY, or Cesium GeoJSON overlay (v1.26.0 adds GeoJSON points/polygons) [S21] | Open data | MENTION |
| Meta (Quest spatial anchors, etc.) | NOT researched | - | - | - | UNVERIFIED |

## 2. What changed since Nov 2025
- Lightship ARDK became Niantic Spatial SDK (NSDK) 4.x. ARDK 3.17 fix-only to Feb 2027; lightship.dev decommissioned (Feb 20, 2027); SharedAR removed; API-key auth dropped; namespaces now NianticSpatial.NSDK.AR [S1].
- Niantic Maps SDK for Unity fully sunset (Jul-Oct 2025) [S6].
- VPS 2.0 and Scaniverse for business launched ~Apr 2026 [S7]. A CEO change (Inhi Cho Suh, Mar 2026) appears in one profile only: UNVERIFIED [S7].
- 8th Wall: announced Nov 2025 [S33]; hosted platform closed Feb 28, 2026; engine open sourced (MIT, no SLAM) plus free SLAM binary; hosting ends Feb 28, 2027 [S9,S10,S11].
- ARCore Extensions 1.52 to 1.57 (Dec 2025 to Oct 2026): Android API 37 target, iOS SPM alpha, Unity 6.3 fix [S12,S13].
- Android XR: Geospatial API preview in Jetpack XR (Jun 2026); Jetpack XR ARCore 1.0.0 stable 2026-10-21 [S17,S18].
- Cesium for Unity 1.22 to 1.26.1; Linux and Unity 6.5 support; Bentley iModel import to ion [S21].
- Mapbox Unity SDK 3.x active, new Landmarks module [S23].
- ArcGIS Maps SDK for Unity 2.3 (Apr) and 2.4 (Aug 2026) [S25].
- Unity 6.3 LTS (Dec 2025), Unity 6.5 with Android XR/XREAL support, AR Foundation 6.5 [S19,S31].
- Immersal Unity SDK 2.4 with Unity 6 [S26].

## 3. Recommended Unity workflow for a location-based AR game (late 2026)
This is my synthesis from the sources above, not an official recipe.
1. Editor: Unity 6.3 LTS (supported to Dec 2027) [S31]. If using NSDK, use the exact build it pins (6000.0.74f1 per 4.1.0 notes) [S4].
2. Packages: AR Foundation 6.x with ARCore and ARKit XR plugins [S19]; ARCore Extensions (arf6) for Geospatial [S12,S13]; optionally Cesium for Unity 1.26 for 3D Tiles/Google tiles [S21]; optionally Mapbox Unity SDK 3.2 for a 2D map layer [S23].
3. Cloud accounts: Google Cloud project with ARCore API (and Map Tiles API if using photoreal tiles); Cesium ion token; Mapbox token. Watch the EEA 3D Tiles restriction [S16].
4. Location: device GPS for the map view; Geospatial API/VPS for accurate pose and heading [S13,S17].
5. Content placement: Geospatial anchors (terrain/rooftop), or NSDK VPS2 anchors where scanned; fall back to GPS + compass.
6. Basemap/world data: Cesium or Mapbox for map view; Overture/OSM through your own GeoJSON pipeline for POIs/buildings [S21,S32].
7. Build Android first (ARCore Extensions targets Android API 37 since 1.56); iOS via CocoaPods (SPM alpha) [S12]; test on physical devices.
8. Teaching stack of lowest friction: Google Geospatial + Cesium/Mapbox. NSDK is the stronger VPS story but has migration churn and unclear developer pricing.

## 4. Gaps / UNVERIFIED
NSDK 4.x release dates and per-release Unity minimums; NSDK developer pricing; Niantic Studio status; Meta; Auki; Immersal 2.5.0; ArcGIS Unity minimums; Mapbox free-tier numbers; ARKit geo-tracking 2026 changes and city list; Geospatial Streetscape/Rooftop/Semantics 2026 changes; Google Geospatial quotas/pricing; Cesium for Unity minimum Unity version. Several figures come from search-engine summaries of pages, not read directly.

## 5. Sources (retrieved 2026-11-24; publish date where known)
- S1 https://www.nianticspatial.com/docs/nsdk/migration_guide/ (undated, current)
- S2 https://www.nianticspatial.com/docs/nsdk/ (Release 4.5.0 landing, undated)
- S3 https://api.github.com/orgs/nianticspatial/repos (pushes 2026-11-12, 2026-06-03)
- S4 https://www.nianticspatial.com/docs/nsdk/setup/ ; https://www.nianticspatial.com/docs/nsdk/release_notes/index.html (via search summary)
- S5 https://www.nianticspatial.com/pricing ; https://community.nianticspatial.com/t/pricing-changes-of-lightship/5134 (search summaries, conflicting)
- S6 https://www.nianticspatial.com/en/products/maps-sdk-notice
- S7 https://roboticsandautomationnews.com/2026/04/08/niantic-spatial-launches-two-new-world-models-to-support-real-world-ai-deployment/100393/ (2026-04-08); https://en.wikipedia.org/wiki/Niantic_Spatial
- S8 https://startuply.vc/article/niantic-spatial-s-large-geospatial-model-maps-a-million-scans-a-week-mjwu6x
- S9 https://info.nianticspatial.com/blog/8th-wall-open-source (undated, ~Mar 2026)
- S10 https://roadtovr.com/niantic-webar-platform-8th-wall-open-source/ (2026-03-10)
- S11 https://8thwall.org/docs/migration/faq
- S12 https://github.com/google-ar/arcore-unity-extensions/releases
- S13 https://api.github.com/repos/google-ar/arcore-unity-extensions/releases ; https://developers.google.com/ar/whatsnew-arcore
- S14 https://developers.google.com/ar/geospatialcreator/unity/quickstart
- S15 https://developers.google.com/ar/develop/unity-arf/geospatial/developer-guide-android
- S16 https://developers.google.com/maps/billing-and-pricing/pricing (via search summary)
- S17 https://android-developers.googleblog.com/2026/06/android-xr-geospatial-api-gemini.html (2026-06-17)
- S18 https://developer.android.com/jetpack/androidx/releases/xr-arcore
- S19 https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@6.5/manual/whats-new.html ; https://docs.unity3d.com/6000.5/Documentation/Manual/WhatsNewUnity65.html
- S20 https://www.businesswire.com/news/home/20240906426926/en (2024-09)
- S21 https://api.github.com/repos/CesiumGS/cesium-unity/releases ; https://cesium.com/blog/2026/09/02/cesium-releases-in-september-2026/
- S22 https://cesium.com/platform/cesium-ion/pricing/
- S23 https://api.github.com/repos/mapbox/mapbox-unity-sdk/releases (v3.2.0, 2026-10-20)
- S24 https://api.github.com/repos/mapbox/mapbox-unity-sdk/commits ; https://github.com/mapbox/mapbox-unity-sdk/issues/1734 (2024 rumor, disputed)
- S25 https://developers.arcgis.com/unity/release-notes/release-notes-2-4-0/ ; https://www.esri.com/arcgis-blog/products/unity/announcements/announcing-arcgis-maps-sdk-2-4-for-unity
- S26 https://developers.immersal.com/docs/unitysdk/changelog/
- S27 https://multiset.ai/developers ; https://docs.multiset.ai/unity-sdk/meta-quest/installation-guide
- S28 https://roadtovr.com/snapchat-niantic-spatial-partnership-vps/ ; https://newsroom.snap.com/launch-specs-2026
- S29 https://developer.apple.com/documentation/arkit/argeoanchor ; https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@6.3/manual/samples/arkit/geo-anchors.html
- S30 https://docs.unity3d.com/Packages/com.unity.xr.arcore@6.5/changelog/CHANGELOG.html ; https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@6.4/changelog/CHANGELOG.html
- S31 https://unity.com/blog/unity-6-3-lts-is-now-available (2025-12-04)
- S32 https://docs.overturemaps.org/blog/2026/10/21/release-notes/
- S33 https://info.nianticspatial.com/blog/next-chapter ; https://8thwall.org/docs/migration/faq (Nov 2025 per Niantic FAQ)
