# LBS Lecture 2026 - Future Outlook & Best Practices: candidate slides
Researched 2026-11-24 by Claude Sonnet 5.5 (web search + fetch). Per slide: title / bullets / speaker notes / media. Every claim has a source with its date. "UNVERIFIED" = only secondary or low-quality source, or sources conflict.
Method note: the search tool returned summaries; pages fetched directly are marked [fetched]. Everything else comes from search-result summaries and should be spot-checked before it goes on a slide.

---
## SECTION A - Visual positioning & large geospatial models

### Slide A1: From GPS to "where exactly are you looking?" - VPS 2.0
- Niantic Spatial (spun out of Niantic after the games business was sold to Scopely for $3.5B) shipped a revamped Scaniverse + global VPS 2.0 on 7 Apr 2026. [GeekWire 2026-04-07, updated 04-10, fetched] https://www.geekwire.com/2026/from-pokemon-go-to-physical-ai-niantic-spatial-unveils-its-global-3d-mapping-platform/
- VPS derives position + orientation from the camera image, not GPS; centimetre-level in mapped areas, and it corrects GPS errors even in unscanned areas. [GeekWire, fetched]
- Differentiator vs Google: customers can bring their own data (indoor/private spaces) and keep maps current. [GeekWire, fetched]
- Free tier for scanning/positioning; paid adds e.g. 360-camera support. "Semantic understanding" promised for later in 2026; no evidence found that it shipped (UNVERIFIED). [GeekWire, fetched]
- Uses named: robotics, AR, construction, industrial inspection; delivery-robot partnership with Coco Robotics. [Proton blog citing MIT Technology Review, 2026-03] https://proton.me/blog/pokemon-go-ai-robots
- Speaker notes: Last year's deck presented VPS/LGM as a plan; in 2026 it is a product. Note the customer shift from games to robots ("physical AI").
- Media: https://www.nianticspatial.com/en/blog/scaniverse ; https://thenewstack.io/niantic-spatial-scaniverse-world-models/ ; https://en.wikipedia.org/wiki/Niantic_Spatial (use blog promo images/video; check licence).

### Slide A2: How a Large Geospatial Model is trained - and on whose data?
- Niantic's VPS/LGM is trained on 30+ billion posed images from consumer scanning, largely Pokemon GO/Ingress players. [MIT Technology Review via Proton blog 2026-03; GeekWire 2026-04-07 fetched; Euronews fact-check 2026-03-20] https://www.euronews.com/2026/03/20/fact-check-are-pokemon-go-players-unwittingly-helping-to-train-ai
- Niantic's defence: collection was opt-in, no background collection, anonymised, GDPR-level protections globally; players got in-game rewards. [GeekWire, fetched]
- Critics (MIT Tech Review, PetaPixel, Privacy Guides) question whether players understood the downstream use (robots). [Privacy Guides 2026-03-20] https://www.privacyguides.org/news/2026/03/20/pokemon-go-players-data-used-to-train-visual-positioning-ai/
- Lesson: "terms-of-service consent" vs "informed, purpose-limited consent" - the ethics case study of the lecture.
- Speaker notes: Bridge to the regulation slide. Ask: would you have scanned a PokeStop knowing it trains a delivery robot?
- Media: https://www.gamesradar.com/games/pokemon/with-over-30-billion-images-logged-pokemon-go-is-using-players-activity-to-train-its-spinout-ai-company-to-help-gps-pinpointing-im-very-focused-on-trying-to-re-create-the-real-world/ ; https://popsci.com/technology/pokemon-go-delivery-robots-crowdsourcing

### Slide A3: Google's side - Street View as the map, Geospatial API for developers
- ARCore Geospatial API = Google VPS built on Street View; Streetscape Geometry (building data up to ~100 m), Rooftop anchors, Geospatial Depth (Android only). Launched May 2023; codelab last updated 2024-09-18. [Google Developers Blog 2023-05] https://developers.googleblog.com/en/build-transformative-augmented-reality-experiences-with-new-arcore-and-geospatial-features/ ; https://developers.google.com/codelabs/arcore-streetscape-geometry-rooftop-anchors
- 2026: early preview of Geospatial for wired XR glasses via ARCore for Jetpack XR + VPS. [vr.org 2026] https://vr.org/articles/android-xr-sdk-developer-preview-3-glasses-development ; https://android-developers.googleblog.com/2026/05/android-xr-sdk-developer-preview-4-updates.html (maturity of Jetpack XR libraries is reported inconsistently, beta vs stable - UNVERIFIED)
- Google Maps 12 Mar 2026: Gemini "Ask Maps" (US/India) and 3D "Immersive Navigation" built from Street View + aerial imagery. [TechCrunch 2026-03-12] https://www.techcrunch.com/2026/03/12/google-maps-is-getting-an-ai-ask-maps-feature-and-upgraded-immersive-navigation/ ; https://www.macrumors.com/2026/03/12/google-maps-gemini-integration/
- Speaker notes: Two models: Google = global, Street-View-bound; Niantic = bring-your-own-scan, private/indoor.
- Media: Google Developers blog images; Unity AR Foundation Geospatial docs https://developers.google.com/ar/develop/unity-arf/geospatial/streetscape-geometry (good live-demo hook for a Unity dev).

### Slide A4: World models - generating places, not just recognising them
- DeepMind announced Genie 4 on 27 Oct 2026 (research preview, trusted testers). A May 2026 headline "Genie can simulate real streets with Street View" was seen only as a citation - UNVERIFIED. [Unite.ai; DataCamp] https://www.unite.ai/google-deepmind-rolls-out-genie-4-world-model-in-research-preview/ ; https://www.datacamp.com/blog/genie-4
- Waymo World Model built on Genie 3 (Feb 2026, per Wikipedia reference list - UNVERIFIED primary). https://en.wikipedia.org/wiki/Waymo_World_Model
- Niantic frames "world models" as making the physical world machine-readable. [The New Stack 2026-04] https://thenewstack.io/niantic-spatial-scaniverse-world-models/
- Speaker notes: Two meanings of "world model": positioning/reconstruction (Niantic) vs generative simulation (DeepMind). Do not conflate.
- Media: deepmind.google Genie page (not fetched).

---
## SECTION B - 3D capture of the world

### Slide B1: Everyone is a mapper - Gaussian splats on your phone
- Scaniverse: unlimited on-device splat capture; export PLY or SPZ (Niantic's open-source compressed splat format). [App Store listing; radiancefields.com 2026] https://apps.apple.com/app/id1541433223 ; https://radiancefields.com/scaniverse-adds-usdz-export-to-splats
- SPZ 4 (5 May 2026, reported): 3-5x faster encode, 2x faster load - UNVERIFIED (one Japanese trade-news source). https://cgworld.jp/flashnews/01-202606-Niantic-SPZ4.html
- July 2026: USDZ export (splat + derived mesh) for NVIDIA Isaac Sim robot simulation. [roboticsandautomationnews 2026-07-07] https://roboticsandautomationnews.com/2026/07/07/niantic-spatial-adds-usdz-export-to-scaniverse-to-streamline-robotics-simulation-workflows/103116/
- Research: city-scale splatting trains in tens of minutes (BlitzGS, arXiv May 2026); splats lack semantics/topology, so papers link them to CityGML. [arXiv 2605.13794; ISPRS 2026] https://arxiv.org/abs/2605.13794 ; https://isprs-archives.copernicus.org/articles/XLIX-B4-2026/81/2026/isprs-archives-XLIX-B4-2026-81-2026.html
- No confirmation found that Google Earth/Apple Maps/OSM ship splat-based city maps (only academic results) - UNVERIFIED negative.
- Speaker notes: Demo idea: scan an object in Scaniverse, import PLY/SPZ into Unity live.
- Media: https://www.nianticspatial.com/en/blog/scaniverse ; https://radiancefields.com/platforms/niantic-spatial-inc

### Slide B2: Open map data in the AI era - OSM + Overture
- Overture Maps Foundation reached 50 members (Jul 2026), pitching open data to "ground AI". [Linux Foundation press] https://www.linuxfoundation.org/press/overture-maps-foundation-reaches-50-members-as-industry-converges-on-open-data-to-ground-ai
- Release 2026-11-18: +10.3M buildings (Esri Community Maps refresh), Places +2.1% to 90.3M features; schema v2.0.0. [Overture release notes 2026-11-18] https://docs.overturemaps.org/blog/2026/11/18/release-notes/
- Overture buildings: OpenStreetMap is the primary, highest-priority source; conflation favours community data over ML-generated data. [Overture Buildings Guide] https://docs.overturemaps.org/guides/buildings/
- Member summit "road ahead" 2026: https://overturemaps.org/blog/2026/inside-the-2026-overture-member-summit-the-road-ahead/
- No OSMF policy on AI-generated edits found (gap).
- Speaker notes: Practical tip: pull POIs from Overture (GeoParquet) instead of paying per-call Places APIs.
- Media: https://overturemaps.org ; https://explore.overturemaps.org

### Slide B3: Maps get immersive and conversational
- Google Maps Immersive Navigation (3D, built by Gemini from Street View + aerial) and Ask Maps, Mar 2026, US first. [TechCrunch 2026-03-12] (URL in A3)
- Apple Maps 3D 2026: no source found - gap; check Apple newsroom.
- Speaker notes: The map becomes a generated 3D scene plus a chat interface.
- Media: https://www.forbes.com/sites/anishasircar/2026/03/16/google-maps-adds-gemini-ai-with-conversational-search-and-3d-immersive-navigation/

---
## SECTION C - Hardware: glasses & wearables

### Slide C1: 2026 market reality - the glasses that sell have no screen
- IDC (Connect 2026 recap, 2026-09-25): Meta 68.7% of XR glasses/headset market in Q2 2026; thin/light glasses 70.3% of shipments, display glasses 14.3% (from 11%), headsets 15.4%; smart glasses ~13M units in 2026 -> 25M by 2030. [fetched] https://www.idc.com/resource-center/blog/meta-connect-2026-more-glasses-on-more-faces/
- Passthrough-VR shipments fell 44% in 2025 and a further 27% in 2026 (IDC). [same, fetched]
- TrendForce (2026-01-30): AR glasses shipments ~950k in 2026 after Ray-Ban Display orders were revised up (from search summary; verify). https://www.trendforce.com/presscenter/news/20260130-12908.html
- Speaker notes: Location experiences will first reach people via audio+camera glasses and phones, not world-anchored AR.
- Media: IDC / TrendForce pages (link only).

### Slide C2: Meta - Ray-Ban Display, Gen 3, and the AR successor
- Connect 2026: Ray-Ban Meta Gen 3 $449 (12MP, 9 h), Audio $349, Ray-Ban Display $799 (US), Meta VR glasses $1,299 spring 2027, Muse assistant. [IDC 2026-09-25, fetched]
- Display international rollout: IDC says Sept 2026 (UK, Canada, parts of Europe); another source says Germany/France/Italy at EUR 899 on 13 Oct - conflicting, UNVERIFIED. [onedaymd blog 2026-11, low quality] https://www.onedaymd.com/2026/11/Meta-Ray-Ban-glasses.html
- Jan 2026: Meta paused international Display launch on US demand/supply; pedestrian navigation expanding to Denver, Las Vegas, Portland, Salt Lake City. [Business Standard 2026-01-07] https://www.business-standard.com/technology/tech-news/meta-s-ray-ban-display-glasses-global-launch-delayed-due-to-supply-shortage-ces2026-126010700212_1.html
- Orion is a never-sold prototype; successor "Artemis" reportedly 2027 (Gurman, Jan 2025) - UNVERIFIED, not confirmed by Meta. [9to5Google] https://9to5google.com/guides/meta-orion/
- Speaker notes: Meta's LBS value today = pedestrian navigation + "what am I looking at"; no public geospatial anchoring SDK found.
- Media: https://www.meta.com/blog/orion-ar-glasses-augmented-reality/

### Slide C3: Google / Samsung / Android XR - first glasses on sale 10 Dec 2026
- Announced at Google I/O 19 May 2026: Samsung + Google eyewear with Warby Parker and Gentle Monster; Gemini, translation, turn-by-turn navigation. [Android Authority 2026-05-19, fetched] https://www.androidauthority.com/samsung-google-android-xr-glasses-warby-parker-gentle-monster-google-io-2026-3668380/
- Pre-orders open (2026-11-12), on sale 10 Dec: Gentle Monster 6 frames $449-489 (US + South Korea), Warby Parker 3 styles from $395 (US); Snapdragon AR1 Gen 1, 12MP camera + LED, up to 9 h; no display mentioned. [Road to VR 2026-11-12, fetched] https://roadtovr.com/android-xr-warby-parker-gentle-monster-release-date-price/
- Privacy design: bystander faces redacted before Gemini processes visuals; camera data not stored in Gemini history, not used for training or ads (manufacturer claims). [Road to VR, fetched]
- XREAL Project Aura (wired, ~70 deg FoV) launch/price unconfirmed - UNVERIFIED. https://www.wareable.com/ar/google-android-xr-glasses-2026-warby-parker-gentle-monster-project-aura
- Dev side: Android XR SDK, Compose Glimmer UI for display glasses, AI Glasses emulator in Android Studio; Geospatial on glasses is early preview. [Android Developers Blog 2026-05] https://android-developers.googleblog.com/2026/05/android-xr-sdk-developer-preview-4-updates.html
- Speaker notes: May reports said "audio-only"; the Nov report describes camera + audio, no display. Say "camera + audio AI glasses".
- Media: Road to VR images; https://developer.android.com/develop/xr/devices

### Slide C4: Snap Specs and Apple - the other two bets
- Snap Specs revealed 2026-06-16 (AWE): $2,195, 51 deg FoV, ~4 h battery (20 h with case), 132-136 g, standalone, ships fall 2026 in US/UK/France; $200 refundable deposit. [TechCrunch 2026-06-16, fetched] https://techcrunch.com/2026/06/16/snap-finally-debuts-its-long-awaited-ar-glasses-specs-and-oof-they-arent-cheap/
- Aimed first at enthusiasts, developers, studios. [Forbes Vetted 2026-06-17] https://www.forbes.com/sites/forbes-personal-shopper/2026/06/17/snapchat-smart-glasses-launch/ . Actual ship status by late Nov not checked (UNVERIFIED).
- Apple (rumour, Gurman Nov 2026): unveil at WWDC June 2027, ship before end of 2027; iPhone-tethered, no AR display; true AR glasses not before end of decade. [PetaPixel 2026-11-16] https://petapixel.com/2026/11/16/apples-smart-glasses-could-arrive-by-the-end-of-2027-with-multiple-cameras/ ; https://vr.org/articles/apple-smart-glasses-wwdc-2027-privacy-camera-decision-2026
- Speaker notes: Snap = Lens Studio ecosystem (Unity link not verified); Apple = visionOS/Siri path.
- Media: https://www.specs.com (check); press images.

### Slide C5: What glasses mean for location-based experiences (synthesis)
- Mostly display-less glasses => audio-first, context-triggered, short bursts (inference, not sourced).
- World-anchored AR needs VPS + wide-FoV optics: only Specs (51 deg), Aura and Orion-class devices approach it; Geospatial on glasses is preview-only (sources above).
- Speaker notes: Present as a prediction for students to challenge; give 3 design implications.
- Media: none.

---
## SECTION D - AI + location

### Slide D1: Assistants that see and know where you are
- Gemini Live camera/screen-share (Project Astra capabilities) in the Gemini app; Astra can call Maps/Search/Lens. [secondary explainers 2026, contradictory] - UNVERIFIED; verify at https://deepmind.google/models/project-astra/
- I/O 2026 demo: glasses guiding a user through a Tokyo train station - single secondary source, UNVERIFIED. https://aipowerss.com/google-io-2026-2/
- Meta: Muse assistant on Ray-Ban Meta; Muse Charm pendant announced. [IDC 2026-09-25, fetched]
- Speaker notes: Location context (GPS + VPS + camera) turns a chatbot into a guide; liability and privacy follow.
- Media: Android Authority piece (C3).

### Slide D2: Generative content placed in the world
- Ask Maps turns map data into conversation (Mar 2026; A3). Genie 4 / Waymo show generated environments anchored to real appearance (A4). Overture positions open maps as grounding for AI (B2).
- No sourced shipped product spawning generative content anchored via VPS in an LBS game - gap; treat as opportunity (UNVERIFIED).
- Speaker notes: Risk question: hallucinated POIs that don't exist or sit on private property.
- Media: n/a

---
## SECTION E - Regulation & ethics

### Slide E1: Location + camera data is the new sensitive data
- Niantic LGM controversy (A2) = consent / purpose-limitation case.
- EU AI Act: Digital Omnibus delays high-risk obligations to 2 Dec 2027 (Annex III) and 2 Aug 2028 (embedded products); reported as Regulation (EU) 2026/1744, in force 27 Jul 2026 - verify on EUR-Lex. [BiometricUpdate 2026-05; PlanetCrust] https://www.biometricupdate.com/202605/eu-pushes-ai-act-deadlines-for-high-risk-systems-including-biometrics ; https://www.planetcrust.com/eu-ai-act-delay-what-still-applies/
- Prohibited practices (e.g. untargeted scraping of facial images for databases) apply since Feb 2025, not delayed. [bgblur summary 2026, secondary - verify Art. 5] https://www.bgblur.com/blog/eu-ai-act-facial-recognition-scraping-ban-2026-us-companies-guide
- GDPR: face templates for identification are special-category data (Art. 9); location is personal data. https://eur-lex.europa.eu/eli/reg/2016/679/oj
- Claims that France/Germany/Netherlands consider banning Meta glasses and an EDPB review: single low-quality source - UNVERIFIED, keep off slides. https://economy.com.pk/smart-glasses-privacy-crisis-2026-regulation-compliance/
- Mitigations by vendors: recording LED (Specs), bystander face redaction (Android XR glasses). [TechCrunch 2026-06-16; Road to VR 2026-11-12, fetched]
- Speaker notes: Three questions for any LBS: what do you collect, who else can use it, can the person say no later.
- Media: https://artificialintelligenceact.eu ; Euronews fact-check (A2).

---
## SECTION F - Best-practice design guidelines

### Slide F1: Choose and register places like a safety engineer (Niantic Spatial VPS best practices, fetched)
- Well-lit, well-travelled public spaces, >=25 m2; distinct permanent features; avoid repetitive structures; avoid schools, places of worship, roads, parking lots.
- Account for seasons/weather; scan at different times of day and weather; re-scan periodically.
- Do not ask players to localise at night (unsafe too); avoid high-traffic spots where people don't want to be photographed.
- Verify crowdsourced location info; Wayspots go through Trust & Safety review, need pedestrian access, not private property.
- Source: https://nianticspatial.com/docs/nsdk/how-to/vps/vps_best_practices/ [fetched, page date not shown]; Niantic/Scopely location safety https://explore.scopely.com/safety/location-safety (not fetched)
- Speaker notes: The cheapest, most official guideline slide - read it as a checklist.
- Media: screenshot of the doc page.

### Slide F2: Onboarding, guidance, accessibility
- Short plain-language first-time instructions; hint images matching the camera view; "sweep slowly"; look up, not at the ground; treat partial localisation as progress. [Niantic VPS best practices, fetched]
- Test with people unfamiliar with AR localisation. [same, fetched]
- Apple HIG and ARCore design pages returned no usable content; generic points (no rapid movement, non-AR alternatives, explain camera permission) are from model knowledge, UNVERIFIED. Check https://developer.apple.com/design/human-interface-guidelines/augmented-reality and https://developers.google.com/ar/design before citing.
- Speaker notes: Offer a non-AR fallback (map/list) - accessibility and GPS-failure resilience in one move.
- Media: https://developers.google.com/ar/design

### Slide F3: Density, GPS accuracy, spoofing, battery
- Density: a 2019 study found PokeStop density >95x higher in core urban vs entirely rural counties; Niantic later added Wayspots in low-density areas (undated). [arXiv 1903.12041] https://www.alphaxiv.org/abs/1903.12041.md ; https://techradar.com/news/niantic-is-trying-to-improve-pokemon-go-for-players-outside-of-busy-cities . Implication (inference): rural = fewer, larger-radius, longer-lived content; urban = cap density.
- GPS: dual-frequency L1+L5 plus 3D-mapping-aided corrections help in urban canyons; Google claimed ~75% fewer wrong-side-of-street errors (2020, vendor claim, Pixel 5/4a). [Android Developers Blog 2020-12] https://android-developers.googleblog.com/2020/12/improving-urban-gps-accuracy-for-your.html
- Spoofing: Niantic bans it (account termination); a Lightship forum answer said no anti-spoofing library exists (possibly outdated); an app cannot authenticate OS-provided GPS. [Niantic Spatial community; Tripwire] https://community.nianticspatial.com/t/spoofing-protection/1566 ; https://www.tripwire.com/state-of-security/emerging-threats-posed-reality-gaming . Mitigations (server-side plausibility, VPS as proof-of-presence) are my inference.
- Battery: no sourced figure found - gap.
- Speaker notes: VPS doubling as proof-of-presence is an unsourced idea; flag it as such.
- Media: diagram from the Google GPS blog post.

### Slide F4: Privacy-by-design checklist
- Opt-in, purpose-limited, no background capture (Niantic's stated policy; GeekWire 2026-04-07, fetched).
- Don't ask players to photograph strangers; build hint images where people don't gather (Niantic VPS best practices, fetched).
- Hardware norms emerging: capture LED, bystander redaction, no training on camera visuals by default (C3/C4).
- Minimise: process on-device, coarse location, delete raw frames; EU: GDPR Art. 5/9 + AI Act prohibitions (E1) - recommendations are mine.
- Speaker notes: Close the best-practice section here; ties back to A2.
- Media: n/a

---
## SECTION G - Closing

### Slide G1: Where is it all going? (2026 edition)
- Positioning: GPS -> VPS everywhere (A1/A3).
- Maps: static tiles -> 3D, generative, conversational (A3/A4/B1).
- Devices: camera+audio AI glasses go mass-market (Meta; Android XR 10 Dec); display/AR still niche and pricey (Specs $2,195) (C1-C4).
- Data: the real fight is who owns, and who consents to, the world scan (E1).
- Speaker notes: End on: the map is now a model - who gets to train it?
- Media: device collage (check licences).

---
## Gaps to verify before the lecture
Google I/O 2026 primary sources (Astra / Maps glasses demo); Apple Maps 2026; Meta Orion/Artemis + glasses developer SDK; battery guidance; Apple HIG and ARCore design page text; Snap Specs real ship status; EUR-Lex text of Reg 2026/1744; Niantic "semantic understanding" release; Genie/Street View primary source.
