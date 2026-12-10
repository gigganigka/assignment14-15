# Validation — 2026-12-03

## Student manual playtest

> I personally checked the game after the fixes. Everything works.

The project author provided this confirmation on 2026-12-03. Manual gameplay testing is recorded as completed, with a successful result.

## Automated source and asset checks

The preparation checks passed: project/GUID consistency and C# syntax for Editor, Windows, Web and iOS; data-driven campaign and save wiring; audio/mixer assets; Shader Graph nodes, alpha path and material references; URP effects; particle budgets; time/input integration; startup and Web audio-unlock code; and scenery art/viewport coverage.

The scenery fix also preserves the previous level geometry, boss art and attacks while restoring the original boss proportions. See CHECK_RESULTS.txt for the check summary.

Automated source checks cover files and syntax. The student performed the manual gameplay verification. The Editor's Tools > Assignment 13 and Tools > Coinbound commands remain available for repeat checks after further changes.

## Submission materials

Attach the gameplay video and requested FPS/Profiler screenshots to the submission. Quantitative performance values belong to those captures; this report records the student's confirmation that the game works.

Earlier preparation notes describe the state before the student's final playtest. This current verification record supersedes those earlier pending-playtest notes.
