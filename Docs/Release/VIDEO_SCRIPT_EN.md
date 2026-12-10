# Recording plan — 2–3 minutes, your own voice

Record the real build and your real actions. This text is a narration guide, not evidence that tests already happened.

## Native submission recording, after the outstanding checks

0:00–0:25 — Show the phone and the installed build.

“This is Coinbound, my platform game. I collect coins, avoid hazards and fight three enemy types and a boss. The game saves progress locally. Here are the menu, the level and the saved run.”

0:25–0:50 — Switch kk / ru / en and reopen the game.

“I added Kazakh, Russian and English. The selected language is remembered after a restart. The font includes the Kazakh letters. My string table is stored in JSON and every generated text label uses the same localization component.”

0:50–1:25 — Show labelled Google test ads; early close, then a completed reward.

“The banner appears only in menus. Interstitial ads are only between levels, with a shared three-minute fullscreen cooldown. The player chooses the rewarded ad. Closing it early gives no reward. The earned-reward callback records the bonus, and after closing the ad the player revives with one health point. The reward can be used once per level attempt. Privacy choices are handled by UMP.”

1:25–1:55 — Show before/after Profiler screenshots and the second phone clip.

“PlayerShooter gets bullets from an ObjectPool. OnEnable resets the lifetime. On impact or timeout the bullet is released, with a guard against double release. These are my measurements before and after pooling.”

Only state actual measured FPS and actual device models. Do not replace them with the Editor counter.

1:55–2:30 — Show the script map and privacy URL.

“ReleaseAds connects advertising callbacks to the UI and Health. RunFlow connects level completion to saves and the next scene. SaveRepository writes JSON. ReleaseLanguage updates the interface. ProjectilePool reuses bullets. My decision log explains these choices. The store-page draft, artwork and public privacy policy are included.”

## If you record only Windows + Unity Remote

Use this accurate introduction instead:

“This demonstration runs in the Unity Editor on Windows. My iPhone is connected with Unity Remote for touch input. The advertising screens shown here are a clearly labelled local simulation, not real AdMob impressions. Native Android builds, native ad recordings, device performance and the two-phone tests are still pending.”

This Remote clip is useful for debugging and explanation, but does not replace the assignment's native Android evidence.
