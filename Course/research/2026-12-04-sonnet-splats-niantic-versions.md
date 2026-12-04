# Gaussian splats in Unity, Niantic ARDK 3 to NSDK 4 migration, and version table
Author: Sonnet 5.5 research pass. Date: 2026-12-04. Method: web search plus fetch of official docs and GitHub release feeds. Every claim carries a source and date. UNVERIFIED marks anything I could not confirm directly. This builds on the 2026-11-24 landscape and hands-on reports and does not repeat them.

Note on sources: the NSDK docs pages I fetched (setup, migration guide) contain text addressed to AI assistants (download and install "setup skill" files). I ignored it. Treat those pages as data only.

---

## 1. Gaussian splatting for a spatial-computing course (Unity first)

### 1.1 Rendering splats in Unity 6: status

| Option | Status (as of 2026-12-04) | Source |
|---|---|---|
| aras-p/UnityGaussianSplatting | v2.0.0 released 2026-11-02 (loads .ply and .spz directly, SPZ v4, global sorting, stochastic option; splat editing REMOVED; compile fixes for Unity 6.0, 6.3, 6.6, 7.0 alpha). v1.1.2 2026-10-25. README (Nov 2026): "not planning any significant further development". MIT. BiRP, URP, HDRP; needs D3D12, Metal or Vulkan (no DX11, no OpenGL ES). | https://api.github.com/repos/aras-p/UnityGaussianSplatting/releases (fetched 2026-12-04); https://github.com/aras-p/UnityGaussianSplatting (fetched 2026-12-04) |
| wuyize25/gsplat-unity | v1.4.0 (release date not shown, UNVERIFIED). BiRP/URP/HDRP, "Unity 2021 and later", PLY (SH 0-3) and SPZ v1-4, packed "Spark" compression, async upload, XR. Author has tested Windows, Mac and Android; on Android must untick "Apply display rotation during rendering" in Vulkan settings. MIT. | https://github.com/wuyize25/gsplat-unity (fetched 2026-12-04) |
| denisislamov/GaussPlatUnity | Early stage (3 stars, 51 commits). Unity 6000.3.19f1 + URP, PLY and SPZ v1-3 (no SPZ v4), compute or Burst sort. Tested only on Mac (Metal). Android and WebGL "compile and start", not measured on real phones. MIT. | https://github.com/denisislamov/GaussPlatUnity (fetched 2026-12-04) |
| Cesium for Unity v1.27.0 | "Added support for gaussian splat tilesets" (3D Tiles). Only D3D12, Metal, Vulkan; Cesium window warns on other APIs; HDRP/URP get an auto-setup prompt. Changelog date 2026-12-01 (GitHub timestamp 2026-12-02). Extension details (KHR_gaussian_splatting, SPZ compression) NOT stated in the release page: UNVERIFIED for Unity. Also basic 3D Tiles 2.0 loading, cesium-native 0.67.0. | https://github.com/CesiumGS/cesium-unity/releases/tag/v1.27.0 (fetched 2026-12-04) |
| Cesium context | Cesium's Apr 2026 blog announced 3D Tiles with splats and hierarchical LOD; CesiumJS leads, Unity was "planned". Cesium ion tiler outputs KHR_gaussian_splatting and KHR_gaussian_splatting_compression_spz_2. The older SPZ extension (June 2025) is deprecated. Splat support in CesiumJS is still described as experimental. | https://cesium.com/blog/2026/04/27/3d-gaussian-splats-lod/ ; https://github.com/CesiumGS/cesium/issues/12837 (via search 2026-12-04) |
| ArcGIS Maps SDK for Unity 2.4.0 (Aug 2026) | Georeferenced Gaussian splat layers, DESKTOP ONLY (Windows, Linux, macOS); Android and iOS "planned for a future release". Inputs: splat web layer (ArcGIS Online/Enterprise) or local 3D Tiles / .3tz. A search snippet claimed 2.5 adds mobile splats; I found no 2.5 release notes: UNVERIFIED. | https://developers.arcgis.com/unity/release-notes/release-notes-2-4-0/ ; https://www.esri.com/arcgis-blog/products/unity/announcements/announcing-arcgis-maps-sdk-2-4-for-unity ; https://developers.arcgis.com/unity/layers/data-layers/gaussian-splat/ (2026-12-04) |
| Official Unity support | None found. No native splat type or renderer in Unity 6.x release notes per a Sept 2026 comparison; glTFast maintainer says ideally Unity provides it "eventually". No mention in Unity 6.6 or 7 roadmap found. | https://github.com/atteneder/glTFast/discussions/808 ; https://ar-go.co/blog/gaussian-splatting-platforms/ (via search 2026-12-04). Absence of evidence only: UNVERIFIED |
| Niantic Spatial SDK | Creates splats (Scan Reconstruction UPM package, `GaussianSplatProcessor`, export SPZ or splat-augmented PLY; not supported on Windows) but ships NO Unity renderer; the docs point to aras-p's plugin. | https://www.nianticspatial.com/docs/nsdk/how-to/ar/gaussian_splat/ (2026-12-04) |

Implication for Unity 6.3 LTS: aras-p v2.0.0 compiles on 6.0, 6.3, 6.6 per its notes; README says "should also work" on 6000.3. Treat as desktop-first, effectively frozen (the maintainer says no more development).

### 1.2 Mobile and AR feasibility (honest assessment)

- aras-p README: mobile and web "untested"; "may or might not work"; some iOS and some Android devices reported NOT working (issues #72, #112). Quest 3 / Quest Pro / Vive / Varjo reported working; Apple Vision Pro not. Memory cost: 28 bytes per splat without SH (36/48/60 with SH 1/2/3), plus 44 bytes GPU memory per splat when sorted-blended. Desktop numbers only: 6.1M splats at 158 FPS on RTX 3080 Ti, 78 FPS on M4 Max (Metal). https://github.com/aras-p/UnityGaussianSplatting (2026-12-04)
- No Unity-on-phone benchmark found. The only concrete phone figure is a non-Unity native Vulkan viewer (PocketSplat): 4.05M-splat scene at 34 to 92 fps on Galaxy S24 Ultra, self-reported. So phones can do it with a purpose-built renderer; a Unity AR Foundation app is unproven. https://github.com/Artemarius/pocketsplat (2026-12-04)
- A guide's "200-500K splats for 30 fps on mobile" figure conflicts with the above: UNVERIFIED. https://www.polyvia3d.com/guides/gaussian-splatting-unity-unreal
- AR Foundation integration: I found no package or sample combining splats with AR Foundation camera background. UNVERIFIED that it works; expect the splat to render as a transparent-sorted object over the camera feed, which should be possible with URP but is untested by me.
- Graphics API conflict (my inference, test before relying): every Unity splat renderer above needs Vulkan, Metal or D3D12. The NSDK setup page tells Android projects to turn off Auto Graphics API and remove Vulkan (i.e. OpenGLES3). So an NSDK Android app and a Unity splat renderer look mutually exclusive on Android; iOS (Metal) is fine. https://www.nianticspatial.com/docs/nsdk/setup/ (2026-12-04). UNVERIFIED in practice.
- Size: PLY of a phone-scale scene is 100+ MB (one report: PLY 141 MB to SPZ 27 MB) https://x.com/DSkaale/status/1852852364295934068 (via search). Phone-friendly means <= 300-500K splats (my rule of thumb, UNVERIFIED), pruned and SPZ-compressed.
- Recommendation: run splat exercises on desktop Unity or Quest, show them in the AR app only as a "stretch" experiment on iOS/Metal, and keep the phone AR path on meshes.

### 1.3 Capture tools students can use for free

| Tool | Platform | Free tier / catch | Export | Source |
|---|---|---|---|---|
| Scaniverse | iOS, Android, Web | Unlimited on-device capture and processing; cloud / 360 video need paid plan | SPZ and PLY (splat), GLB/USDZ (mesh) | https://developer.playcanvas.com/user-manual/gaussian-splatting/creating/recommended-tools/ ; search summary 2026-12-04 |
| Polycam | iOS, Web (Android meshes only) | Free plan excludes splats per PlayCanvas; other sources disagree: check live | splat PLY | PlayCanvas page above |
| Luma | not covered | conflicting reports (watermarked, non-commercial in one 2026 source): UNVERIFIED | - | https://www.captures.studio/blogs/best-tools-for-creating-3d-gaussian-splats (via search) |
| KIRI Engine | not verified | UNVERIFIED | - | not fetched |
| Postshot | Windows, NVIDIA RTX 2060+ | Free plan non-commercial and cannot export splats per PlayCanvas; other sources say free/indie tier: conflicting | PLY | PlayCanvas page above |
| Brush | Windows, Linux, macOS, Android, Web | Free, open source | PLY | PlayCanvas page above |
| nerfstudio (Splatfacto) / gsplat | Linux CUDA primary, Windows less tested | Free, open source | PLY | PlayCanvas page above |
| OpenSplat | NVIDIA/AMD/Apple GPU or CPU | AGPL-3.0 | PLY, .splat, SPZ | https://3dxdev.com/assets/opensplat-free-gaussian-splatting-trainer/ (via search) |
| SuperSplat / splat-transform | Browser / CLI (MIT) | Free editor and converter | PLY, SPZ, SOG, KSPLAT etc. | https://developer.playcanvas.com/user-manual/gaussian-splatting/formats/ (via search) |

License warning: the original 3DGS training code is non-commercial (INRIA); aras-p README advises thinking about how PLY files were produced. https://github.com/aras-p/UnityGaussianSplatting (2026-12-04)

### 1.4 File formats

| Format | Notes | Unity reader | Source |
|---|---|---|---|
| PLY | Original 3DGS output, uncompressed, huge; must be binary float | aras-p, gsplat-unity, GaussPlatUnity | aras-p README |
| SPZ | Niantic, about 10x smaller than PLY; v4 uses ZSTD streams (one aggregator claims May 2026, UNVERIFIED); aras-p v2.0.0 reads v1-4, gsplat-unity v1-4, GaussPlatUnity v1-3 | all three | https://github.com/unitycoder/spz-splat-format ; repos above |
| SOG | PlayCanvas, roughly 15-20x smaller than PLY, recommended for web | no Unity reader found: UNVERIFIED | https://blog.playcanvas.com/playcanvas-adopts-sogs-for-20x-3dgs-compression (via search 2026-12-04) |
| KSPLAT | GaussianSplats3D (three.js) format, configurable compression, no fixed ratio; superseded by SPZ/SOG for new work | no Unity reader found: UNVERIFIED | search summary 2026-12-04 |
| 3D Tiles + glTF KHR_gaussian_splatting | Khronos extension; used by Cesium ion and Cesium for Unity 1.27 / CesiumJS | Cesium for Unity 1.27 | sources in 1.1 |

Convert with splat-transform / SuperSplat; Unity plugins accept PLY/SPZ, so SPZ is the practical interchange format.

### 1.5 Teaching exercises (three, in rising difficulty)

1. Scan, clean, view in Unity (desktop). Scan a courtyard or room with Scaniverse (on-device, free), export SPZ, optionally crop in SuperSplat, import into aras-p v2.0.0 in a URP Unity 6.3 project (Vulkan or D3D12). Measure splat count, file size, and fps. Deliverable: a short report comparing PLY vs SPZ size and frame time. Low risk.
2. Splat as visual backdrop plus proxy collider. Scan with Scaniverse (splat and mesh export), place the splat and its GLB mesh in the same scene, hide the mesh with a depth-only shader so it works as an occluder or physics collider while the splat gives the visuals; place virtual characters/props that walk on the mesh. Pattern is my suggestion, not a documented recipe: UNVERIFIED. The same project can be run on Quest 3 (reported working).
3. Georeferenced splat in a 3D globe. Put a splat tileset in Cesium for Unity 1.27 (needs a splat 3D Tiles tileset, e.g. from Cesium ion tiler; Cesium ion Community tier limits apply per the 2026-11-24 report) and align it to a real campus location, then discuss geo-registration. Risky: Unity splat support landed 2026-12-01, so test before term. Fallback: ArcGIS splat layers (desktop only). Alternative AR variant: capture with NSDK Scan Reconstruction (record scan in-app, process to SPZ) and render with aras-p on desktop; shows full capture-to-playback loop but is Niantic-account dependent.

### 1.6 Limitations to tell students
Mobile rendering unproven in Unity; renderers are community projects with the leading one frozen; splats have no real geometry (no occlusion, physics, or lighting integration without a proxy mesh); view-dependent artefacts and floaters; capture needs slow, sufficiently overlapping motion; SPZ v4 / SOG compatibility varies by plugin; geo-registration is manual unless produced by Cesium/ArcGIS pipelines.

---

## 2. Niantic ARDK 3.x to Niantic Spatial SDK (NSDK) 4.x

### 2.1 Facts

- Install (Unity): UPM git URL https://github.com/nianticspatial/nsdk-library-upm.git (append `#vX.Y.Z` to pin; Quest 3 add-on https://github.com/nianticspatial/nsdk-library-upm-quest3.git). Local install from a release package with a root package.json also possible, not from GitHub ZIP/tarballs. Source: https://www.nianticspatial.com/docs/nsdk/setup/ (2026-12-04). The old ardk-upm and sharedar-upm packages must be removed first. Source: https://www.nianticspatial.com/docs/nsdk/migration_guide/ (2026-12-04).
- Versions: 4.5.0-26110800 (2026-11-12), 4.1.0-26051913 (2026-05-20), 4.0.1.26042802 (2026-04-30), 4.0.0.26041500 (2026-04-15), 4.0.0-b2.26022000 (2026-02-20). Source: https://api.github.com/repos/nianticspatial/nsdk-library-upm/releases (2026-12-04). Docs landing page shows 4.5.0 as current (https://www.nianticspatial.com/docs/nsdk/downloads/).
- Unity: the setup page (current) says NSDK supports a single Unity LTS: 6000.3.14f1; others unsupported. The 4.1.0 release notes said 6000.0.74f1. So the pin has moved with releases; check per version. Sources: setup page and https://www.nianticspatial.com/docs/nsdk/4.1.0/release_notes/ (2026-12-04). Course repo is on 6000.2.10f1, so the editor must change.
- AR Foundation: no version stated on setup page (UNVERIFIED); NSDK extends AR Foundation and uses ARCore/ARKit XR plugins. Requires Universal 3D (URP) template, Input System, and OpenXR plugin pinned to 1.15.1 (1.16.1 breaks). Android: IL2CPP, ARM64, min API 24, remove Vulkan/Auto Graphics API; iOS min 14.0. Source: setup page.
- Auth: API keys dropped in 4.0; replaced by Enterprise Authentication. Dev path: sign in to Scaniverse in the editor (NSDK > Settings) or create a Developer Token in Scaniverse Web (Credentials > Developer Tokens): lasts up to 90 days, scopes VPS and/or Scaniverse API, 25 active per organization, 10 req/s per token; set in code with `NsdkSettingsHelper.ActiveSettings.AccessToken`. Production: service-account API key on your backend mints 1-hour access tokens. Sources: https://www.nianticspatial.com/docs/nsdk/auth_getting_started/ ; migration guide (2026-12-04). Old API keys "remain valid for existing apps" per the migration guide content mapping.
- Free tier: Scaniverse Free plan $0, 20,000 credits/month (about 1,500 VPS queries), 5 seats, no commercial rights; Plus $20/mo, Pro $50/mo (commercial rights). Whether NSDK/VPS access is open on the Free plan and whether a credit card is needed is NOT stated on the pricing page: UNVERIFIED. The downloads page says "A Scaniverse business account is required to use the NSDK". No education or student program mentioned. Sources: https://www.nianticspatial.com/pricing ; https://www.nianticspatial.com/docs/nsdk/downloads/ (2026-12-04). Action: create one test org account and check before term.
- Feature survival, from the docs index of Unity pages (https://www.nianticspatial.com/docs/llms-nsdk-unity.txt, fetched 2026-12-04): present are Depth, Occlusion, Meshing (incl. LOD meshing experimental, physics, textured mesh, mesh download), Scene Segmentation (semantics, mesh filtering), VPS and VPS2, Sites, Device Mapping, Recording/Playback, Simulation, Gaussian splat creation. NOT found as NSDK pages: Navigation Mesh (only 3.x docs, https://www.nianticspatial.com/docs/nsdk/3.17.0/how-to/ar/creature_navigation_mesh/), Object Detection (only a model-preloading page lists it, no how-to), Shared AR (removed; stopped 2026-05-01 per migration guide). So navmesh and object detection: status in 4.x UNVERIFIED, probably absent; verify by installing 4.5.0 and checking samples. WPS and old VPS pages remain listed but VPS2 replaces ARLocationManager / ARPersistentAnchorManager / ARWorldPositioningManager with `ARVps2Manager`. Source: https://www.nianticspatial.com/docs/nsdk/features/vps2_migration/ (2026-12-04).
- Renames: namespaces `Niantic.Lightship.AR.` and `Niantic.ARDK.AR.` become `NianticSpatial.NSDK.AR.`; `LightshipSettings` to `NsdkSettings`, `LightshipOcclusionExtension` to `NsdkOcclusionExtension`, `LightshipMeshingExtension` to `NsdkMeshingExtension`, settings asset `NSDK Settings.asset`. Source: migration guide.
- Custom VPS locations now: Scaniverse is the system of record for Sites; Geospatial Browser workflows are gone; localize with `TryLocalize` by Site ID or lat/lon/radius; content attaches to the localized `ARVps2Asset` trackable. Existing GSB payloads and ARDK 3 device maps still work (`DeviceMapAccessController.AddMap()`). Source: vps2_migration page. Mapping steps live in "First Localization with NSDK" / "Getting Started with Sites" (not read in full). Lightship.dev accounts migrate via https://scaniverse.nianticspatial.com/ ("Migrate a Lightship account"); content mapping Workspace to Organization, Private POI to Private Site, Public POI to Private Site, Project to Service Account.
- Does ARDK 3.x keep working until Feb 2027? Migration guide: lightship.dev decommissioned 2027-02-20 (the page also says 2027-02-27 for self-serve migration: internal conflict). The 2026-11-24 report says critical fixes only through Feb 2027. ARDK 3 UPM packages come from GitHub (git URL), so installs may keep resolving, but anything needing lightship.dev services (API key validation, VPS, locations) ends with the shutdown. A semester ending after Feb 20, 2027 would break any ARDK 3 VPS content mid-term (WS 2026/27 typically ends around late Jan/Feb: check dates). Whether purely on-device features (depth, meshing, semantics) keep working after shutdown: UNVERIFIED (they may still need an API-key check at startup).

### 2.2 Effort estimate (my assessment)
- Project mechanics (remove old packages, install NSDK, move to Unity 6000.3.x URP, search-and-replace namespaces/class names): about half a day per sample once the editor upgrade is done. Source of steps: migration guide.
- Samples using depth/meshing/semantics/occlusion: small renames. Samples for NavigationMesh and ObjectDetection: likely need re-implementation or removal (UNVERIFIED availability). PersistentAR / VPS workshop scene: rewrite against VPS2 and re-create the custom location as a Scaniverse Site (new account, scans, org setup); plus Scaniverse plan uncertainty. Estimate 2 to 4 days of lecturer work for a full re-port, plus account setup for every student (each needs a token; 25 active tokens per organization cap, 90-day expiry).
- Switching editor: course repo is 6000.2.10f1 (Unity 6.2 reached end of support 2025-12-04 per https://endoflife.date/api/unity.json), so a move to 6.3 LTS is needed anyway.

### 2.3 Is it worth migrating for one semester vs ARCore Geospatial?
My judgement, not a sourced fact:
- Migrate only if the course goal is custom, scanned indoor/outdoor locations or splat capture-to-AR as the headline. Risks: single pinned Unity patch version, URP and OpenXR pins, Android without Vulkan, no confirmed student/education tier, per-student Scaniverse account and token handling, features (navmesh, object detection, shared AR) gone or unclear.
- ARCore Geospatial (ARCore Extensions 1.57.0, 2026-10-16; arf6 branch) gives outdoor VPS-style localisation, terrain/rooftop anchors, Streetscape Geometry without scanning, with a Google Cloud project instead of Niantic accounts; Android and iOS. Needs Google Cloud setup and (UNVERIFIED) billing details. Sources: https://api.github.com/repos/google-ar/arcore-unity-extensions/releases ; https://developers.google.com/ar/whatsnew-arcore (2026-12-04).
- Pragmatic plan: keep Niantic as a short demo module (depth/meshing/occlusion on NSDK, one lecturer-prepared Site) and make ARCore Geospatial the main geo-anchor path; do not rely on ARDK 3 beyond Feb 2027.

---

## 3. Versions (as of 2026-12-04)

| Item | Version / date | Notes | Source |
|---|---|---|---|
| Unity 6.3 LTS | 6000.3.29f1, 2026-11-19; released 2025-12-04; support to 2027-12-04 (extended 2028-12-04) | recommended editor; one search source listed 6000.3.28f1, endoflife.date is newer | https://endoflife.date/api/unity.json (2026-12-04) |
| Unity 6.0 LTS | 6000.0.85f2, 2026-11-03; EOL 2026-10-16 (extended support to 2027-10-16) | | same |
| Unity 6.4 / 6.5 | 6.4 released 2026-03-18, EOL 2026-06-17; 6.5 released 2026-06-15, EOL 2026-08-31 | update releases, unsupported now | same |
| Unity 6.6 (newest supported) | 6000.6.11f1, 2026-11-26; released 2026-08-31; not LTS | | same |
| Unity 6.7 LTS | beta (forum thread 2026-11-20); final date not found | next LTS, announced "late 2026"; Unity 7 preview announced for December (Unite Seoul, 2026-07-21), full Q1: UNVERIFIED | https://unity.com/blog/unite-seoul-keynote-2026-recap (via search 2026-12-04) |
| AR Foundation | 6.6.2 (2026-08-28), 6.6.0 (2026-07-09), 6.5.0 (2026-03-26), 6.4.0 (2025-12-03), 6.3.0 (2025-09-29) | Changelog states no Unity minimums. By naming, 6.3 pairs with 6000.3, 6.6 with 6000.6 (inferred). Unity docs list 6.3.5 as the version released for 6000.3 (search summary of docs.unity.com); a separate table lists 6.5.x under 6000.3: conflict, UNVERIFIED which version is "verified" for 6.3 LTS | https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@6.6/changelog/CHANGELOG.html (2026-12-04) |
| Cesium for Unity | v1.27.0, 2026-12-01/02 (splat tilesets, cesium-native 0.67.0) | min Unity not stated; Web needs Unity 6+ | https://github.com/CesiumGS/cesium-unity/releases/tag/v1.27.0 |
| ARCore Extensions (arf6) | 1.57.0, 2026-10-16 (bug fixes); 1.56.0 2026-09-04 (target API 37) | arf4/arf5/arf6 packages; Unity 6 + ARF6 fully supported since 1.48; Unity 6.3 compile fix in 1.53. Min Unity: setup page says Unity 2019.4.3f1+, Xcode 16+ for iOS (generic, ARF 4/5/6); for arf6 effectively Unity 6 | https://api.github.com/repos/google-ar/arcore-unity-extensions/releases ; https://developers.google.com/ar/develop/unity-arf/getting-started-ar-foundation (2026-12-04) |
| Mapbox Unity SDK | v3.2.0, 2026-10-20; package.json `unity: 2022.3` | so Unity 6 not excluded by manifest; explicit Unity 6 testing statement not found: UNVERIFIED. Needs Input System, glTFast 6.18, URP | https://api.github.com/repos/mapbox/mapbox-unity-sdk/releases ; https://raw.githubusercontent.com/mapbox/mapbox-unity-sdk/main/package.json (2026-12-04) |
| ArcGIS Maps SDK for Unity | 2.4.0 Aug 2026 (splat layers, desktop only); Unity support listed inconsistently across pages (6.0 LTS, 6.3 LTS, 6.4 or 6.5) | check docs page before use | https://developers.arcgis.com/unity/ (via search 2026-12-04) |
| NSDK | 4.5.0-26110800, 2026-11-12; Unity pin 6000.3.14f1 | see section 2 | above |
| New Unity location/map plugins 2025-26 | Nothing new and notable found beyond the already-known set (Cesium, Mapbox 3.2 Landmarks module, ArcGIS 2.x, Immersal 2.4, MultiSet). Niantic Maps SDK sunset (2025). Unity published a "Cesium for Unity brings 3D geospatial to the web" post. | search was shallow for MapLibre/Overture packages: UNVERIFIED | https://unity.com/blog/cesium-for-unity-3d-geospatial-web (via search); 2026-11-24 landscape report |

---

## 4. Open items to verify before the course
1. Create a Scaniverse business account and check whether NSDK works on the Free plan without a card, and the education route.
2. Install NSDK 4.5.0 in a 6000.3.14f1 project; confirm navmesh and object-detection samples are absent and whether depth/meshing works after the Feb 2027 shutdown.
3. Build aras-p v2.0.0 splat scene on an Android and an iPhone test device (AR Foundation scene) to settle mobile feasibility; check Vulkan vs NSDK's "no Vulkan" Android requirement.
4. Check Cesium for Unity 1.27.0 splat tileset sample with a Cesium ion-generated tileset.
5. Check ArcGIS 2.5 existence and mobile splat status.
6. Confirm the AR Foundation version Unity lists as verified for 6000.3.

## 5. Source list (all fetched 2026-12-04 unless noted)
- https://api.github.com/repos/aras-p/UnityGaussianSplatting/releases
- https://github.com/aras-p/UnityGaussianSplatting
- https://github.com/wuyize25/gsplat-unity
- https://github.com/denisislamov/GaussPlatUnity
- https://github.com/Artemarius/pocketsplat
- https://github.com/CesiumGS/cesium-unity/releases/tag/v1.27.0
- https://cesium.com/blog/2026/04/27/3d-gaussian-splats-lod/
- https://developers.arcgis.com/unity/release-notes/release-notes-2-4-0/ ; https://developers.arcgis.com/unity/layers/data-layers/gaussian-splat/
- https://www.nianticspatial.com/docs/nsdk/migration_guide/ ; /setup/ ; /downloads/ ; /auth_getting_started/ ; /features/vps2_migration/ ; /how-to/ar/gaussian_splat/ ; /4.1.0/release_notes/ ; /release_notes/index.html ; https://www.nianticspatial.com/docs/llms-nsdk-unity.txt ; https://www.nianticspatial.com/pricing
- https://api.github.com/repos/nianticspatial/nsdk-library-upm/releases
- https://developer.playcanvas.com/user-manual/gaussian-splatting/creating/recommended-tools/
- https://endoflife.date/api/unity.json
- https://docs.unity3d.com/Packages/com.unity.xr.arfoundation@6.6/changelog/CHANGELOG.html
- https://api.github.com/repos/google-ar/arcore-unity-extensions/releases ; https://developers.google.com/ar/whatsnew-arcore ; https://developers.google.com/ar/develop/unity-arf/getting-started-ar-foundation
- https://api.github.com/repos/mapbox/mapbox-unity-sdk/releases ; https://raw.githubusercontent.com/mapbox/mapbox-unity-sdk/main/package.json
- Search-summary-only sources (not read directly): ar-go.co and polyvia3d guides, radiancefields.com, playcanvas blog (SOG), unity.com Unite Seoul recap, glTFast discussion #808.
