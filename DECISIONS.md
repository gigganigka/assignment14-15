# Release Sprint decision log

These are actual decisions from 2026-12-10. They are not a recreated two-week history. The previous assignment log is in Docs/Release/PREVIOUS_DECISIONS.md.

- 2026-12-10: User clarified Windows + iPhone Unity Remote. Added a visibly labelled Editor-only ad simulator; native GMA/UMP runs only in actual Android/iOS builds. Remote is not presented as a native performance/ad test.
- 2026-12-10: Chose one shared 180-second fullscreen cooldown. Reward credit is recorded only by the earned callback, then consumed once after the ad closes. Early close has no reward.
- 2026-12-10: Pooled player bullets with 24-object prewarm, reset on activation and guarded Release on hit/timeout. Added a Development-only baseline toggle for comparable Profiler captures.
- 2026-12-10: Used a JSON string table for runtime-generated UI and verified Kazakh glyph coverage in Open Sans. Added kk/ru/en persistence and a public privacy page using the contact email supplied by the author.
- 2026-12-10: Found no Unity installation/toolchain in the preparation environment. Kept build/device/video evidence marked pending instead of inventing results. Pure C# checks cover logical rules only.
