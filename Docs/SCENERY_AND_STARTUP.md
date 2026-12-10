# Scenery Fix 2 — 2026-12-03

Extract this ZIP into a new folder. In Unity Hub add **Coinbound_Assignment13_SceneryFix2**, the folder containing Assets, Packages and ProjectSettings, and use Unity 6000.6.2f1. Open Assets/mainmenu.unity, press Play and NEW RUN or CONTINUE. Do not open the old extracted copy accidentally. Existing saved progress remains compatible.

This revision replaces the earlier custom mesh/shader scenery with ordinary SpriteRenderers using URP's shipped Sprite-Unlit-Default material. Resources/Scenery/Theme.asset directly references that package material and the actual sprites, so there is no Shader.Find-only dependency. Four recycled copies of the project's cloudy pixel-sky tile cover the camera in portrait and landscape. The sky follows the camera with a small horizontal parallax and remains visible with FX OFF. It does not need a Global Light 2D.

Grass, brown soil and stone platform art reuse Assets/Sprites/tile_0022.png, tile_0004.png and tile_0042.png, respectively. The imports use point filtering, Full Rect, no compression and 30 pixels per world unit. The original Resources/Mobile/Ground.png is also replaced with real grass/soil art; its GUID and sub-sprite ID are retained and its sprite rectangle now matches the 18x18 texture. Older callers therefore no longer display the pale 24x24 cyan placeholder. Resources/Mobile/Sky.png now contains the existing cloud art too.

The scenery is initialized by the campaign controller and also registered for the original level1, level2 and bosslevel scenes. Initialization is idempotent. Original scene terrain keeps its geometry and receives the same unlit material. No new physics surfaces are created by the scenery. Ground/platform collider sizes, gaps, one-way behavior, jumps, saves and HP carry-over are preserved.

The boss uses the same original blue sprite, attacks, timings, stats and arena layout. Campaign boss proportions now match the original bosslevel scene and 24x23 sprite: 2.4 by 2.3 world units, centered at y=1.15 so its feet remain on the floor. Its campaign x position remains 28. The authored Assets/bosslevel.unity is unchanged.

## Check in Unity

- Tools > Coinbound > Check Scenery Assets checks real imported sprite bounds, point/Full Rect settings, shader support, corrected legacy resource and boss proportions.
- During a level, Tools > Coinbound > Check Live Background and Ground checks active background sprites, camera coverage, unlit opaque terrain and visible art on solid colliders. Also inspect the actual Game view, platform edges and level/boss transitions.
- Console prints **COINBOUND SCENERY FIX 2** when the new scenery loads. This identifies the updated copy without adding development text to the game HUD.

Offline syntax, reference, source and mathematical-coverage checks are included in Tools. They do not run Unity, compile shaders, render a real screenshot or measure phone performance. The student has confirmed successful personal gameplay testing: “I personally checked the game after the fixes. Everything works.”

## Retained startup/audio fixes

Play defaults to mainmenu when launched from an unrelated scene. Tools > Coinbound provides an open-scene debugging option. Runtime UI construction finishes before replacing the old interface. Unity Remote plays game audio on the computer; use an actual Web build in Safari or an installed iOS build to test the iPhone speaker. The Web template retains a START WITH SOUND button after loading to obtain a fresh audio-unlock gesture without overwriting saved volume levels. See existing Web build instructions and Tools/serve_web.py for LAN hosting.
