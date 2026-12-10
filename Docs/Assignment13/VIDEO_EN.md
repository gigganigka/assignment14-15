# 2–3 minute real MP4 outline

Record your actual game and your own English voice. This is a guide, not a claim that a video exists. Keep game audio from Assignment 12. Include a real side-by-side edit of two matched OFF/ON takes, not two different encounters. Identify a Safari build as Web.

| Time | Real footage | Suggested explanation to adapt |
| --- | --- | --- |
| 0:00–0:25 | Level 1 first Patroller, two matching OFF/ON takes side by side | “This is the same encounter with effects off and on. The level, enemy, camera and sound settings are the same. The FX button changes only visual feedback and hit stop.” |
| 0:25–0:55 | Hit, coin pickup, landing dust; briefly show jump/heal | “A hit gives sparks and a short white flash. A coin gets a small gold burst. Landing produces dust. Pickups never shake the camera.” |
| 0:55–1:15 | Actual death and real victory take, particle burst visible | “Death and win also have short particle bursts. Death feedback finishes while the death screen is open. Controls stay above the effects.” |
| 1:15–1:35 | Strong hit, then pause during/after it and Resume | “A strong hit freezes gameplay for about fifty milliseconds. Real time ends the freeze. Manual pause has higher priority, so finishing a hit stop cannot unpause the game.” |
| 1:35–1:55 | Real Shader Graph window, then material on live actor | “This is my Sprite Unlit Shader Graph. The texture and sprite tint go into Lerp. Flash Amount blends toward white. Original opacity bypasses the flash. A MaterialPropertyBlock changes the value without making a new material on every hit.” |
| 1:55–2:15 | Actual iPhone FPS screenshot and actual connected Profiler capture | “Here is the measured FPS on my phone with all effects on. This is the busy frame from the phone build. I limited particle counts and used quarter-resolution bloom with high-quality filtering off.” State the measured FPS and bottleneck shown in your capture. |
| 2:15–2:45 | Script map and Volume settings | “Gameplay requests feedback from JuiceSystem. JuiceTuning stores event settings. Particle Systems handle bursts, JuiceFlash controls the graph, and the camera adds a small offset after follow. JuiceClock owns time. The Volume adds bloom, color and vignette. The counter measures rendered frames over real time.” |

Five mandatory particle events: **hit, pickup, death, landing (or main move), win**. Every one must appear in actual footage. The optional jump, heal and arrival bursts do not replace missing proof of the five core events.

Use victory footage from your completed campaign. Label the matched takes BEFORE/OFF and AFTER/ON. Show the FPS measurement from the phone capture alongside the Profiler frame.

Be ready to explain the distinction between scaled and real time, why a flash preserves alpha, why pause outranks hit stop, how the camera avoids drift, how particles are bounded and reused, why overlay controls are unaffected, and which Profiler target actually produced your frame. Add your own final tuning decisions to DECISIONS.md after testing.
