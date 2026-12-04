# Review of all course texts and changed slides: Gemini 4 Neon

Date: 2026-12-04. Model: **Gemini 4 Neon** (`gemini-4-neon-high`, Antigravity CLI, read-only brief). Reviewed: field guide HTML, student guide, setup guide, semester plan, deck slides buildit/showcase/workshop/setup/relichunt/play/stack/arcore/geospatial.
What Claude applied is listed at the end.

---

1. **[Course/deck/slides/setup.html](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/deck/slides/setup.html#L11)**
   - Current: `ARCore Extensions, added by git URL`
   - Problem: Contradicts its own speaker notes ("embedded in the demo project") and will trigger the `UnityEditor.iOS` compile error in 1.57.0 on machines without iOS Build Support.
   - Replacement: `ARCore Extensions 1.57.0 (embedded and patched in GeospatialDemo/)`

2. **[Course/deck/slides/arcore.html](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/deck/slides/arcore.html#L2-L7)**
   - Current: `Our main stack: Geospatial in four steps.` / `github.com/google-ar/arcore-unity-extensions.git#arf6` / `3 · Android first` / `4 · iOS: test first`
   - Problem: Package Manager requires `https://`; adding by git URL fails to compile without iOS Build Support (unmentioned on the slide); cards 3 and 4 are platform warnings, not setup steps.
   - Replacement: Lede: `Our main stack: four things to know before building.` Card 1: `Demo embeds a patched 1.57.0 package. For a new project, add https://github.com/google-ar/arcore-unity-extensions.git#arf6 (needs iOS Build Support or patch).`

3. **[Course/2026-geospatial-guide.html](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/2026-geospatial-guide.html#L1-L2)**
   - Current: `<title>Geo Monsters Field Guide</title>` (no `<!DOCTYPE html>`, `charset`, or `viewport`)
   - Problem: If opened directly in a browser or on a phone (as line 139 instructs), UTF-8 characters (`·`, `→`, `–`) can garble and the mobile `@media` layout will not scale properly (check whether a build step wraps this fragment).
   - Replacement: Wrap the file in a full HTML5 shell starting with `<!DOCTYPE html><html lang="en"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1"><title>Geo Monsters Field Guide</title>…`

4. **[Course/2026-geospatial-setup-guide.md](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/2026-geospatial-setup-guide.md#L149-L174)**
   - Current: `# Part D: Google Cloud and the ARCore API key` (line 149) followed by `# Part C: how the demo works` (line 174)
   - Problem: Line 9 introduces them in order A, B, C, D, but Part D appears before Part C, confusing students scrolling through the guide.
   - Replacement: Move the entire `# Part D: Google Cloud and the ARCore API key` section below `# Part C: how the demo works` so headings follow A → B → C → D while keeping all "Part D" links valid.

5. **[Course/2026-geospatial-setup-guide.md](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/2026-geospatial-setup-guide.md#L160-L164)**
   - Current: `Set an environment variable, then restart Unity Hub:` `[Environment]::SetEnvironmentVariable(...)` … `If Unity Hub was already running when you set the variable, the script still finds it` … `(or use the batch command, which does both)`
   - Problem: Three traps: (a) the snippet only works in Windows PowerShell (fails in Command Prompt and macOS/Linux; same issue in [Course/2026-geospatial-guide.html](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/2026-geospatial-guide.html#L378)); (b) line 160 says to restart Unity Hub while line 164 says you do not need to; (c) "the batch command" is never documented.
   - Replacement: Label the snippet `Windows PowerShell:` (and add a macOS/Linux note, e.g. `export GEOMONSTERS_ARCORE_API_KEY="PASTE-KEY-HERE"` in your shell profile and launch Unity Hub from that shell — check whether the script reads macOS env vars), remove the contradictory "restart Unity Hub" on Windows, and delete `(or use the batch command, which does both)`.

6. **[Course/2026-geospatial-setup-guide.md](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/2026-geospatial-setup-guide.md#L64)**
   - Current: `You can also use *File → Build Profiles → Build And Run*.`
   - Problem: Menu step `3. Build APK` clears the API key from `ProjectSettings/ARCoreExtensionsProjectSettings.json` after building, whereas *Build And Run* leaves the shared key on disk where a student can accidentally commit it.
   - Replacement: `Use *Geo Monsters → 3. Build APK* so the script clears the API key again after building. If you use *File → Build Profiles → Build And Run*, clear the key in ARCore Extensions settings before committing.`

7. **[Course/2026-geospatial-setup-guide.md](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/2026-geospatial-setup-guide.md#L62)**
   - Current: `& "C:\Program Files\Unity\Hub\Editor\6000.5.4f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe" install -r GeospatialDemo\Builds\GeoMonsters.apk`
   - Problem: Step 1 leaves the terminal in the parent directory of `SCLocationCourse/`, so `GeospatialDemo\Builds\GeoMonsters.apk` fails with file-not-found. Likewise, [Course/2026-geospatial-guide.html](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/2026-geospatial-guide.html#L335) and [Course/2026-geospatial-student-guide.md](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/2026-geospatial-student-guide.md#L128) run `adb install -r GeoMonsters.apk` without saying where to get the APK or that `adb` is not on `PATH` by default.
   - Replacement: In `setup-guide.md`, use `SCLocationCourse\GeospatialDemo\Builds\GeoMonsters.apk` (or add `cd SCLocationCourse` first). In both student guides, state: `Download GeoMonsters.apk from the course page (or use GeospatialDemo/Builds/GeoMonsters.apk after building), then copy it to your phone and tap to install—or run adb install -r GeoMonsters.apk if adb is on your PATH.`

8. **[Course/deck/slides/arcore.html](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/deck/slides/arcore.html#L10)**
   - Current: `Geospatial Creator (editor tool) is optional; I would use it as a demo.`
   - Problem: Directly contradicts [Course/2026-geospatial-setup-guide.md](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/2026-geospatial-setup-guide.md#L29) and [Course/2026-geospatial-guide.html](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/2026-geospatial-guide.html#L420), which say Geospatial Creator is blocked in Austria (403 on Google 3D Tiles for EEA-billed projects).
   - Replacement: `Geospatial Creator (Google's editor tool) is currently blocked in Austria because Google 3D Tiles return 403 for EEA-billed projects; skip it or show a recorded video.`

9. **[Course/deck/slides/geospatial.html](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/deck/slides/geospatial.html#L16)**
   - Current: `In June 2026 Google announced an early preview of the Geospatial API for Android XR glasses via ARCore for Jetpack XR; the blog does not mention Unity.`
   - Problem: Contradicts the Android XR card right above it on line 12 (`Unity on Galaxy XR and XREAL Aura. AI glasses: Jetpack XR only`) and [Course/2026-geospatial-setup-guide.md](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/2026-geospatial-setup-guide.md#L239-L243).
   - Replacement: `Google brought the same Geospatial service to Android XR: Samsung Galaxy XR and XREAL Aura support it in Unity via OpenXR and Android XR Extensions, while displayless AI glasses use Kotlin and ARCore for Jetpack XR only.`

10. **[Course/2026-ws-semester-plan.md](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/2026-ws-semester-plan.md#L36)**
    - Current: `Open the starter. Mock provider in the editor, then a phone build. Place one object at a lat/long chosen on campus (Mock → GPS → Geospatial). Walk outside and check that it lands.`
    - Problem: Contradicts the detailed 90-minute schedule on lines 42–51 (pairs use pre-tested phones with Geo Monsters, run EARTH and PLACE on a ground landmark, then do a 20-minute code edit indoors—no phone build in the first 60 minutes).
    - Replacement: `Pairs use pre-tested phones with Geo Monsters: editor mock (10 min), EARTH indoors and outdoors (30 min), PLACE Terrain anchor + restart/restore (20 min), one-line code edit (20 min), and short pair reports (10 min).`

11. **[Course/deck/slides/buildit.html](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/deck/slides/buildit.html#L20)**
    - Current: `The next slides are the demo app with its seven tabs, the session plan, the setup checklist, the Relic Hunt follow-up project, apps to try, and the take-home messages. The workshop itself runs in separate sessions.`
    - Problem: "runs in separate sessions" contradicts [Course/deck/slides/workshop.html](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/deck/slides/workshop.html#L4) ("one 4–5 h block") and [Course/2026-ws-semester-plan.md](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/2026-ws-semester-plan.md#L1). Also lists 6 slides after `buildit`, whereas the eyebrows are `Build it · 1 of 5` to `5 of 5` (check whether the take-home slide is Part 9 or a separate closing section).
    - Replacement: `The next five slides cover the demo app, the workshop schedule, the setup checklist, the optional Relic Hunt project, and apps to try; we then close with take-home messages. The hands-on workshop runs right after this deck in the same 4–5 hour block.`

12. **[Course/2026-geospatial-guide.html](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/2026-geospatial-guide.html#L344)**
    - Current: `<p class="eyebrow violet">Lecturer and curious students</p>`
    - Problem: [Course/deck/slides/workshop.html](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/deck/slides/workshop.html#L17) and [Course/2026-ws-semester-plan.md](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/2026-ws-semester-plan.md#L34) require *all* students to install Unity 6000.5.4f1 + Android and clone `ws2026` as pre-class homework; this eyebrow tells students to skip the section.
    - Replacement: `<p class="eyebrow violet">Pre-class homework &amp; building from Unity</p>`

13. **[Course/2026-geospatial-setup-guide.md](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/2026-geospatial-setup-guide.md#L65)**
    - Current: `Walk until monsters are within about 80 m, tap **AR VIEW**, and point the phone at buildings until the debug panel shows \`Earth: Enabled / Tracking\`.`
    - Problem: Does not tell the reader to open the **MONSTERS** tab (where `AR VIEW` lives), never explains how to open the debug panel (the **i** button, top right), and conflicts with the student guides, which instruct students to start in **EARTH**.
    - Replacement: `Start in the **EARTH** tab and point at buildings until the status shows **Good** or **Excellent** (tap **i**, top right, to check \`Earth: Enabled / Tracking\` in the debug panel). Then switch to **MONSTERS**, walk within 80 m of a monster, and tap **AR VIEW**.`

14. **[Course/2026-geospatial-setup-guide.md](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/2026-geospatial-setup-guide.md#L108-L142)**
    - Current: Part B5 (`Optional Features → Geospatial: ✔`), Part B8 (`Geospatial Mode: Enabled`, `Streetscape Geometry Mode: Enabled`), and Part B9.6 (`MonstersMode, EarthMode, PlaceMode, StreetscapeMode, SemanticsMode, CloudAnchorsMode, RecordMode`)
    - Problem: Enabling Cloud Anchors in Project Settings is buried in B9.7 even though leaving it off breaks the build (per `guide.html` line 355); B9.6 lists tabs in a different order than the seven-tab order everywhere else (`EARTH, PLACE, MONSTERS, STREETSCAPE, SEMANTICS, RECORD, CLOUD` — check whether component order sets the UI tab order, and check whether B8 also needs `Semantic Mode: Enabled`).
    - Replacement: Move `Optional Features → Cloud Anchors: ✔` into B5 and `Cloud Anchor Mode: Enabled` (plus `Semantic Mode: Enabled`, if required) into B8, and match the tab list order in B9.6 to the actual app tab order.

15. **[Course/deck/slides/showcase.html](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/deck/slides/showcase.html#L10-L13)**
    - Current: `Show` on `MONSTERS` and `Backup` on `RECORD` (with no legend on the slide)
    - Problem: Tab role labels disagree across files: MONSTERS is `Show` here and `Show only` in [Course/2026-ws-semester-plan.md](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/2026-ws-semester-plan.md#L42), but `SHOW, THEN PLAY` in both student guides; RECORD is `Backup` here, `Lecturer backup` in the plan, `SHOW · LECTURER BACKUP` in HTML, and `Show; lecturer's backup` in Markdown. Also, students looking at the slide cannot tell what `Core` vs `Show` means.
    - Replacement: Add a legend to the lede (`Core: together · Show: demo · Backup: rain/no-VPS fallback · Extra: at home`) and align MONSTERS (`Show`) and RECORD (`Backup`) identically across `showcase.html`, `guide.html`, `student-guide.md`, and `2026-ws-semester-plan.md`.

16. **[Course/deck/slides/geospatial.html](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/deck/slides/geospatial.html#L5)**
    - Current: `<h3>Earth anchors</h3>`
    - Problem: Every other file and the app buttons call the three anchor types **WGS84**, **Terrain**, and **Rooftop**—never "Earth anchors". Students will not immediately connect "Earth anchors" to the `WGS84` button.
    - Replacement: `<h3>WGS84 &amp; Terrain anchors</h3>` (and replace `Earth anchors` with `WGS84 anchors` in the speaker notes on line 16).

17. **[Course/2026-geospatial-student-guide.md](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/2026-geospatial-student-guide.md#L125-L133)**
    - Current: `## Install and run` (steps 1–4, ending with the `i` button note)
    - Problem: [Course/2026-ws-semester-plan.md](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/2026-ws-semester-plan.md#L42-L46) directs students to this file and starts minutes 0–10 with the Editor mock, but the Editor mock controls (W/S, A/D, Q/E) are missing here (present in `guide.html` and `setup-guide.md`). EARTH also omits the traffic light and `COPY` / `GOOGLE MAPS` buttons shown in `guide.html`.
    - Replacement: Add under `Install and run`: `**Editor test without a phone:** press Play in Unity. A mock location puts you at Karlsplatz, Vienna: W/S walks, A/D moves sideways, Q/E turns. AR does not run in the editor, but the map, spawning and UI do.` Sync the EARTH bullets with `guide.html`.

18. **[Course/deck/slides/stack.html](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/deck/slides/stack.html#L2-L8)**
    - Current: `<h2>The recommended stack</h2>` / `<h3>Unity 6.3 LTS or 6.5</h3>`
    - Problem: [Course/2026-geospatial-setup-guide.md](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/2026-geospatial-setup-guide.md#L39) warns that Unity lists 6.5 as out of support, so recommending `6.3 LTS or 6.5` as equals is misleading; also, the slide is meant to be read bottom-to-top (per speaker notes), which is not signalled on the slide.
    - Replacement: Title: `<h2>The recommended stack (bottom to top)</h2>`; bottom card: `<h3>Unity 6.3 LTS (demo uses 6000.5.4f1)</h3>` with caption `6.3 LTS supported to Dec 2027 · 6.5 is pre-installed for our demo`.

19. **[Course/deck/slides/play.html](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/deck/slides/play.html#L4-L19)**
    - Current: `<h2>Play and prototype</h2>` / `Still live, nominations ended` / `one about density`
    - Problem: The slide has nothing about prototyping; "density" alone is ambiguous for ESL students; "nominations ended" is Ingress insider jargon.
    - Replacement: Title: `<h2>Homework: try two location apps</h2>`; Ingress caption: `Still live; players can no longer submit new locations`; bottom prompt: `For each app, note one thing about GPS error, one about safety and one about content density (how many spots appear nearby).`

20. **[Course/deck/slides/setup.html](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/deck/slides/setup.html#L4-L22)**
    - Current: `<h2>Setup checklist</h2>` and `<div class="pills"><p class="pill violet">Mock</p><p class="pill violet">GPS + compass</p><p class="pill violet">Geospatial</p></div>`
    - Problem: The title does not specify what the checklist covers, and placing the three `IGeoProvider` pills inside the `iPhone and fallback` card with no heading makes them look iPhone-only.
    - Replacement: Title: `<h2>Setup checklist: Android first, iPhone fallback</h2>`; add `<p class="label" style="margin-top:8px">Three position providers (both platforms)</p>` above the pills.

21. **[Course/deck/slides/workshop.html](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/deck/slides/workshop.html#L9-L20)**
    - Current: Left column timestamps `0:00`, `0:10`, `0:20`, `0:40`, `1:00`, `1:20`; right column jumps from `Lecture · 75 min` straight to `Scan and splat · 45 min`
    - Problem: Splitting the chronological sequence across columns makes it unclear when the 90-minute block happens, and `0:00`–`1:20` reads like wall-clock time instead of elapsed minutes inside the 90-minute block.
    - Replacement: Label left timestamps `0–10 min`, `10–20 min`, `20–40 min`, `40–60 min`, `60–80 min`, `80–90 min`, and insert a compact amber card on the right between `Lecture` and `Scan and splat`: `Hands-on: Geospatial · 90 min (detailed on left)`.

22. **[Course/deck/slides/relichunt.html](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/deck/slides/relichunt.html#L3-L4)**
    - Current: `<p class="eyebrow">Build it · 4 of 5 · Follow-up project</p>` / `<h2>Mini-project: Relic Hunt</h2>`
    - Problem: The extra `· Follow-up project` breaks the `Build it · N of 5` eyebrow pattern; "Follow-up project" and "Mini-project" name the same thing differently; and [Course/2026-ws-semester-plan.md](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/2026-ws-semester-plan.md#L55) says `3–5 relics` while this slide says `3 relics`.
    - Replacement: `<p class="eyebrow">Build it · 4 of 5</p>` and `<h2>Follow-up project: Relic Hunt</h2>` (and change `3–5 relics` to `3 relics` in `2026-ws-semester-plan.md`).

23. **[Course/2026-geospatial-guide.html](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/2026-geospatial-guide.html#L175-L339)**
    - Current: `Every pose comes with an error estimate` (L175), `rates the fix` (L204), `more detailed LOD2` (L250), `A/D strafes` (L339) — plus `yaw ±2.0°` in [Course/2026-geospatial-setup-guide.md](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/2026-geospatial-setup-guide.md#L215)
    - Problem: Unexplained jargon and ESL traps: `pose` is never defined; `fix` means "position lock" here but "repair" in `setup-guide.md`; `LOD2` is not expanded; `strafes` is gaming slang; `yaw` breaks one-term-per-concept (`heading` is used everywhere else).
    - Replacement: Write `Every pose (position and facing direction)`, `rates the position lock` (or define `fix (position lock)` once), `detailed buildings with roof shapes (LOD2)`, `A/D moves sideways`, and `heading (yaw) ±2.0°` in `setup-guide.md` (apply the same edits in `student-guide.md`).

24. **[Course/2026-geospatial-guide.html](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/2026-geospatial-guide.html#L174)**
    - Current: `gets to about 1 m outdoors` (and [Course/2026-geospatial-student-guide.md](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/2026-geospatial-student-guide.md#L61): `Tap **TERRAIN / ROOFTOP / WGS84**`, `#L72`: `Turn **DEPTH: ON**`)
    - Problem: [Course/2026-geospatial-setup-guide.md](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/2026-geospatial-setup-guide.md#L19) states `Typically about 1–5 m`—promising `about 1 m` makes students think a 2–3 m lock is broken. Also, `Tap TERRAIN / ROOFTOP / WGS84` looks like one button while `guide.html` shows three separate pills (check actual UI), and `Turn DEPTH: ON` is awkward phrasing for toggling the `DEPTH` button.
    - Replacement: Use `typically about 1–5 m outdoors` in both student guides; write `Tap **DEPTH** so it reads **DEPTH: ON**`; and clarify whether `TERRAIN`, `ROOFTOP`, and `WGS84` are three separate buttons or one cycling button.

25. **[Course/2026-geospatial-guide.html](file:///Z:/Teaching/SpatialComputing%20WS23-24/SCLocationCourse/Course/2026-geospatial-guide.html#L346-L427)**
    - Current: `<a href="2026-geospatial-setup-guide.md">full setup guide</a>`, `First phone test running now`, and `Wording drafted with Gemini 4 Neon, teaching order reviewed with GPT-6.2 Sol`
    - Problem: A direct `.md` link from an HTML page opens raw Markdown or triggers a download in browsers; "First phone test running now" and "Unverified" rows look like unfinished internal notes to students; and AI-drafting credits (also in `student-guide.md` line 4, referencing `research/`) belong in lecturer docs, not a student field guide.
    - Replacement: Link to the rendered GitHub URL (or an HTML version) of the setup guide; replace `#status` with a concise `Known limits` box once the phone test finishes; trim the footer to course metadata and repo paths.

**Overall:** The core narrative, plain-English concepts, and seven-tab structure are strong and well suited for ESL master students. The main risks are setup traps (the unpatched git URL, PowerShell-only API key instructions, `Build And Run` leaving the key on disk, and the out-of-order Part D) plus a handful of stale contradictions left over from recent edits (Geospatial Creator in Austria, Android XR speaker notes, the 90-minute plan summary, and tab role labels). Fixing those before class will prevent major lab delays.

---

## Applied by Claude (Opus 5.5), 2026-12-04

Checked against the code before applying. Applied: 1, 2, 3, 4, 5 (no macOS check of the script beyond `Environment.GetEnvironmentVariable`, which reads the process env), 6, 7, 8, 9, 10, 11, 12, 13, 14 (Semantic Mode stays Disabled: the tab enables it at runtime; B9.6 keeps the real component order, which is the app's tab order), 15 (one label set: Core / Show / Backup / Extra), 16, 17, 18 (without "bottom to top" in the title), 19 (caption and prompt; title kept), 20, 21 (minute marks and numbered blocks instead of an extra card), 22, 23, 24 (the anchor type is one cycling button in MONSTERS and PLACE, confirmed in `MonstersMode.cs` and `PlaceMode.cs`), 25 (GitHub link for the setup guide, model credits removed from the field guide footer; the status table stays because the lecturer uses it).
