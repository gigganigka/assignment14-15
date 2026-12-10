# Pure logic checks

Run from this directory: `dotnet run --project Validation.csproj` (SDK .NET 8).

These files snapshot ReleaseAdPolicy, HitStopState, RunProgress, SaveData and ReleaseLanguage from Assets. Stubs.cs replaces Unity and TMP APIs solely to execute policy/state/string rules. It does not compile or execute the Unity project. Refresh the snapshots if you change their originals. results.txt records the actual preparation run (30 passes).
