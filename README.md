# COINBOUND — Assignment 13: Juice Pass

Unity **6000.6.2f1 / URP 17.6.0**. Continues the complete [Assignment 12](https://github.com/gigganigka/assignment12) project, including sound, data-driven levels, JSON saves, keyboard/touch controls, jump fixes and remaining HP across levels.

## Student verification — 2026-12-03

> I personally checked the game after the fixes. Everything works.

The project author confirmed this manual playtest on 2026-12-03.

## Open and play

Scenery Fix 2: visible grass/brown soil, stone platforms and an existing cloudy pixel-sky sprite, rendered with the standard URP Sprite-Unlit material. Extract and open the new Coinbound_Assignment13_SceneryFix2 folder. Boss proportions match the original scene; attacks and arena geometry are preserved. See [scenery and startup notes](Docs/SCENERY_AND_STARTUP.md). The level layout, jump balance and saved progress remain compatible. Unity Remote plays game sound on the computer; use a Web build in Safari to check sound on the iPhone itself.

1. Extract the complete ZIP and add the folder containing Assets, Packages and ProjectSettings in Unity Hub. Let Unity restore packages and import Shader Graph.
2. Open `Assets/mainmenu.unity`, press Play and NEW RUN. A/D or arrows move; Space/W/Up jump; X shoots. On iPhone use MOVE, JUMP and FIRE. Click the Game view before using the keyboard.
3. Run **Tools > Assignment 13 > 1. Check Juice Assets and Time Safety**. In Play Mode run **4. Audit Live Juice**. Open the actual graph/profile using menu items 2 and 3.
4. The measured FPS strip and **FX: ON/OFF** button are touch accessible. This switch changes all Assignment 13 visual effects together, including particles, flash, shake, hit stop and the Volume. It preserves audio, level data, HP and saves. There is no automatic downgrade that silently turns effects off.

## Implemented criteria

| Criterion | Implementation | Where |
| --- | --- | --- |
| 5+ particle events | Hit, pickup, death, landing, win, jump, heal and next-level arrival | JuiceSystem + real gameplay hooks |
| Short fading bursts | 6–28 particles per event, 0.20–0.45 s lifetime, size/alpha decay | JuiceTuning.asset; Particle System modules |
| Used Shader Graph | Sprite Unlit graph: sprite texture × sprite tint, Lerp to white using _FlashAmount, original alpha bypasses flash | HitFlash.shadergraph → HitFlash.mat → player/enemies/boss |
| No new material on each hit | Shared graph material and one cached MaterialPropertyBlock per actor | JuiceFlash.cs |
| URP Volume | Bloom threshold 1.2/intensity 0.35, quarter resolution, HQ off; contrast +10/saturation +7; vignette 0.16 | JuiceVolumeProfile.asset |
| Strong-hit shake | 0.065 world units over 0.18 s, decaying offset after camera follow | JuiceCameraShake.cs |
| Hit stop | 0.05 s real-time expiry, capped 0.06 s; manual pause/background suspension outrank it | JuiceClock + HitStopState |
| Comparison | One switch, visible ON/OFF label, deterministic first Patroller for two matched real takes | Assignment13UI; video guide |
| FPS evidence support | Actual frames / unscaled elapsed time, refreshed twice a second | JuiceFpsCounter.cs |
| Profiler support | Development Web build with ConnectWithProfiler for the Windows + iPhone workflow | Tools > Assignment 13 > 5 |

Effects use a mint/gold/soft orange palette matching Coinbound. Coins/hearts/jumps do not trigger camera shake or hit stop. Strong feedback belongs to player damage, enemy defeats and boss impacts. A maximum of eight reusable particle systems holds at most 256 live particles; when saturated, a cosmetic burst is dropped instead of allocating another system. Standard particles freeze with gameplay. Player-death particles and the final flash finish using real time so they do not remain frozen indefinitely behind the death screen.

HUD and touch controls remain in a ScreenSpaceOverlay canvas: camera shake and post-processing do not move or recolor them. The win scene's background uses a separate camera canvas below particles, so the win burst is actually visible above the sky while the victory card stays in front. Warning colors and existing attack cues remain.

## Safe time ownership

`JuiceClock` is the only writer of Time.timeScale. Its pure `HitStopState` tracks manual pause, app suspension and one bounded hit stop. A realtime tick expires the stop; a new hit cannot extend it indefinitely. Pause/scene transitions/FX OFF cancel the owned stop. OnDisable cancels it without unpausing a legitimate manual pause. Focus return also preserves manual pause. No WaitForSeconds coroutine can deadlock while timeScale is zero.

A held thumb remains stored through hit stop; hard pause/death still reset controls. The cosmetic particle RNG is separate from gameplay RNG. Removing shake offsets in Update and adding a fresh offset after CameraFollow.LateUpdate prevents drift. The switch clears active particles/flashes/shake and releases its owned freeze before returning to ordinary play.

## Script map

```mermaid
flowchart TD
  G[Health, pickups, landing and level events] --> J[JuiceSystem and JuiceTuning]
  J --> P[Bounded Particle Systems]
  J --> F[JuiceFlash and Shader Graph]
  J --> C[Shake and JuiceClock]
  U[Touch FX switch] --> J
  J --> V[URP Volume]
```

- Gameplay owns HP, pickup acceptance and enemy state; it requests feedback only after an actual event. Effects do not deal damage or grant progress.
- `JuiceSystem` owns burst reuse and Volume/camera integration. `JuiceTuning` contains editable event counts, colors, timing, materials and profile references.
- `JuiceFlash` changes _FlashAmount through a property block. The original opacity is wired independently of the flash so transparent sprite pixels stay transparent. Sprite tint is multiplied explicitly before Lerp; target automatic tint is disabled to avoid applying tint twice.
- `JuiceCameraShake` applies a small camera offset after follow; `JuiceClock` owns global time while `HitStopState` can be tested without touching a real save or game clock.
- `Assignment13UI` creates the comparison control; `JuiceFpsCounter` measures actual rendering rate. Save/audio systems from Assignment 12 remain independent.

## Source and asset provenance

New particles are procedural Particle Systems; the particle shader and graph-generation logic were authored for this task with Codex assistance. No new downloaded textures, sound samples or VFX assets were added. `Tools/generate_juice_graph.py` reproduces the included graph; `Tools/generate_juice_assets.py` reproduces metadata/shared materials/tuning while preserving existing GUIDs. Unity's own serialization examples/source were consulted to check field layout; sample graphs, textures and subgraphs are not bundled.

Existing art: [Docs/ASSET_SOURCES.md](Docs/ASSET_SOURCES.md). The existing audio/license table is retained below. AI use and actual-date decisions: [AI_LOG.md](AI_LOG.md), [DECISIONS.md](DECISIONS.md). The student has confirmed successful manual gameplay testing. FPS measurements and final tuning notes can be attached to the submission.

## Validation and deliverables

**Manual playtest completed by the student:** “I personally checked the game after the fixes. Everything works.” Confirmation received on 2026-12-03.

Automated asset/source checks are recorded in [VALIDATION](Docs/Assignment13/VALIDATION.md) and [CHECK_RESULTS](Docs/Assignment13/CHECK_RESULTS.txt). The student's manual playtest and automated source checks are recorded separately.

Submission attachments: repository link and DECISIONS.md, phone gameplay recording, FPS/Profiler screenshots, and a 2–3 minute English narrated MP4 showing matched OFF/ON footage, five events, Shader Graph and the script map.

Windows + iPhone route and testing: [START_RU](Docs/Assignment13/START_RU.md). Video outline: [VIDEO_EN](Docs/Assignment13/VIDEO_EN.md). Profiler instructions: [PROFILER_RU](Docs/Assignment13/PROFILER_RU.md). Unity Remote/Device Simulator runs are not phone performance proof. A signed native iOS app still requires Xcode/macOS and signing; the Safari route is a Web build and should be identified as such.

Technical references: [URP Shader Graph](https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@17.0/manual/ShaderGraph.html), [Unity Graphics source](https://github.com/Unity-Technologies/Graphics), [Web build settings](https://docs.unity3d.com/6000.0/Documentation/Manual/web-build-settings.html), [application profiling](https://docs.unity3d.com/6000.0/Documentation/Manual/profiler-profiling-applications.html).

## Every sound and track: source and license

**All audio currently shipped in this project is original procedural synthesis produced for this task with Codex assistance. No downloaded recordings, commercial songs or third-party samples are used.** Reproducible source: [`Tools/generate_audio.py`](Tools/generate_audio.py), Python 3 + NumPy, fixed random seed. The generated audio, note sequences and synthesis recipe are dedicated to **[CC0-1.0](https://creativecommons.org/publicdomain/zero/1.0/)** to the extent rights exist; see [AUDIO_LICENSE](AUDIO_LICENSE.md). Attribution is optional under that dedication; this table preserves provenance for grading. This dedication covers audio, not the pre-existing game art or Unity packages.

All canonical files below are in `Assets/Resources/GameAudio/`. Every row has the same source (the generator above) and license (CC0-1.0).

| File | Event / role | Source technique |
| --- | --- | --- |
| jump.wav | Successful jump | Rising oscillator sweep |
| hurt.wav | Player receives damage | Falling sweep + seeded noise |
| coin.wav | Coin collected | Two-note bell |
| heal.wav | Heart collected | Three-note bell |
| shoot.wav | Player fires | Short falling sweep |
| patroller_windup.wav | Patroller begins WindUp | Three rising warning notes |
| shooter_windup.wav | Shooter enters Aim | Two high notes separated by a gap |
| charger_windup.wav | Charger begins WindUp | Low rising buzz |
| boss_fan_windup.wav | Boss fan warning | Four rising notes |
| boss_rain_windup.wav | Boss rain warning | Alternating high pattern |
| enemy_shot.wav | Shooter / boss releases projectiles | Sweep + noise |
| enemy_strike.wav | Melee strike / charge release | Low noise sweep |
| enemy_hit.wav | Enemy / boss damaged | Short impact sweep |
| enemy_death.wav | Enemy / boss destroyed | Descending notes |
| death.wav | Player dies | Long falling sweep |
| ui_click.wav | Menu, pause and settings button | Short bell |
| win.wav | Campaign victory | Four ascending notes |
| lose.wav | Loss result | Four descending notes |
| level_clear.wav | Next-level exit | Three ascending notes |
| menu_music.wav | Menu + win screen, original 16 s loop | Sparse bell melody and soft arpeggios |
| level_music.wav | Gameplay, different original 16 s loop | Faster bell sequence, bass and synthesized percussion |
| menu_music_lowpass.wav | Web pause copy of menu theme | Same composition, two-pole lowpass at 1600 Hz |
| level_music_lowpass.wav | Web pause copy of level theme | Same composition, two-pole lowpass at 1600 Hz |
| music.wav | Compatibility alias | Exact copy of level_music.wav |

Legacy `Assets/Audio/{jump,coin,hurt,shoot,win}.wav` are exact copies of the identically named canonical files; `boss_hit.wav` copies enemy_hit.wav and `music.wav` copies level_music.wav. They have the same generated source and CC0 dedication. Existing .meta GUIDs are kept so old scene references remain valid. There is no unknown-provenance old audio left in those files.

Pre-existing art provenance: [Docs/ASSET_SOURCES.md](Docs/ASSET_SOURCES.md). No new art was added for this assignment.
