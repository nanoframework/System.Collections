# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Repository overview

This is the **nanoFramework.System.Collections** library — a re-implementation of the `System.Collections` / `System.Collections.Generic` collection types for [.NET **nanoFramework**](https://nanoframework.net/), a stripped-down .NET runtime that runs directly on embedded microcontrollers (ESP32, STM32, etc.). It is NOT a normal .NET/.NET Standard project: it targets a custom, constrained CLR (`nanoCLR`) with its own project system, MSBuild tooling, and a `mscorlib` that only implements a subset of the BCL.

Key implication for any change: don't assume APIs from desktop `System.Collections` are available (LINQ, `Span<T>`, `IEqualityComparer<T>` generics customization, reflection-heavy patterns, etc. may not exist in nanoFramework's `mscorlib`). Always check `nanoFramework.System.Collections/Collections/**` for existing patterns before introducing a new API surface.

## Solution layout

- `nanoFramework.System.Collections.slnx` — main solution.
- `nanoFramework.System.Collections/` — the library project (`nanoFramework.System.Collections.csproj`, SDK-style using `nanoFramework.NET.Sdk`, `RootNamespace=System.Collections`, `NanoIsCoreLibrary=true`).
  - `Collections/` — non-generic types: `Hashtable` (+ `Hashtable.Bucket.cs`), `Queue`, `Stack`, `IDictionary`, `IDictionaryEnumerator`, `DictionaryEntry`.
  - `Collections/Generic/` — generic types: `Dictionary<TKey,TValue>`, `List<T>`, `KeyValuePair<TKey,TValue>`, `IDictionary<TKey,TValue>`, `IList<T>`, `IReadOnlyCollection<T>`, `IReadOnlyDictionary<TKey,TValue>`, `IReadOnlyList<T>`, debugger-view helpers.
- `Tests/` — one SDK-style `.csproj` test project per area, each producing an `NFUnitTest` assembly and referencing the library via `ProjectReference`:
  - `HashtableTests/`, `QueueTests/`, `StackTests/`, `GenericCollections/` (covers `Dictionary<TKey,TValue>` and `List<T>`).
  - Tests use `nanoFramework.TestFramework` (`[TestClass]`, `[TestMethod]`, `[Setup]`, `Assert.*` — MSTest-like API, not xUnit/NUnit).
- `packages/` — restored NuGet packages from the previous project system.
- `.github/workflows/pr-checks.yml` — GitHub Actions PR check (nf-tools `check-packages-updated-v2`): fails if referenced NuGet packages or `packages.lock.json` files are out of date.
- `version.json` — Nerdbank.GitVersioning config; version is derived from git height, do not hand-edit assembly versions.
- `azure-pipelines.yml` — CI entry point (Azure DevOps, using shared templates from `nanoframework/nf-tools`). Runs build, unit tests (via `.runsettings`), SonarCloud analysis, and NuGet publish.

## Prerequisites for local development

Building and testing requires the **.NET 10 SDK**. The projects use `nanoFramework.NET.Sdk` (pinned in each `.csproj`) and restore it, together with `nanoFramework.CoreLibrary` and `nanoFramework.Test.Sdk`, from NuGet. No Visual Studio extension is needed. Tests run on the nanoCLR emulator through the test adapter that comes with `nanoFramework.Test.Sdk`.

## Common commands

```powershell
# Restore, build and pack the library
dotnet build .\nanoFramework.System.Collections\nanoFramework.System.Collections.csproj -c Release
dotnet pack .\nanoFramework.System.Collections\nanoFramework.System.Collections.csproj -c Release

# Run all tests (Release: debug builds keep unused results, Release removes them)
dotnet test .\nanoFramework.System.Collections.slnx -c Release

# Run a single test project
dotnet test .\Tests\QueueTests\QueueTests.csproj -c Release
```

Solution-wide test settings live in [.runsettings](.runsettings) (`TargetFrameworkVersion` must be `net10.0`).

**Writing tests:** SDK-style Release builds (`/debug- /optimize+`) remove operations whose result is unused, such as `bool b = x is T;`, so an expected exception never happens. Always use the result (pass it to an `Assert` call) and run new tests with `-c Release`.

## Architecture notes

- **`Hashtable`** (`Collections/Hashtable.cs` + `Hashtable.Bucket.cs`) is a from-scratch, non-generic hashtable. Insert, lookup and remove are native (open addressing with double hashing, in nf-interpreter): keys are compared with the runtime's built-in equality, so unlike desktop .NET an `Equals` override on the key type isn't called; colliding hash codes are supported. Backed by a private `Bucket[]` array (`internal class Bucket { object _key; object _value; uint _hash; }`), sized via `InitialSize`/load factor, with a `_version` field for enumerator invalidation (fail-fast on concurrent modification). Like .NET it isn't thread safe: callers synchronize on `SyncRoot`.
- **`Queue`** and **`Stack`** mutators are native (nf-interpreter `CLR_RT_HeapBlock_Queue/Stack`) and increment `_version`; their enumerators (`VersionedArrayEnumerator`) fail fast on modification. Native code addresses their fields by index: keep the field order in sync with `nanoCLR_Runtime__HeapBlock.h`.
- **`Dictionary<TKey, TValue>`** (`Collections/Generic/Dictionary.cs`) mirrors the modern desktop BCL implementation's bucket/entries-with-free-list design (`_buckets`, `_entries`, `StartOfFreeList` encoding for the free chain, `_freeList`/`_freeCount`), including `KeyCollection`/`ValueCollection` nested views. Keys are constrained `where TKey : notnull`. This is a different, newer implementation strategy than `Hashtable` — don't assume the two share internals.
- **`List<T>`**, `Queue`, `Stack` follow standard growable-array patterns.
- Non-generic and generic collection interfaces are hand-rolled locally (`Collections/IDictionary.cs`, `Collections/Generic/IDictionary.cs`, etc.) or come from CoreLibrary (`IList<T>`, `IReadOnlyCollection<T>`, `IReadOnlyList<T>`) rather than coming from a full BCL — check whether an interface member you expect actually exists here before using it.
- `ThisAssembly` is excluded by `NBGV_EmitThisAssemblyClass=false`. Don't mark `DictionaryEntry` or `IDictionaryEnumerator` with `[ExcludeType]`: it removes the type from the PE (and from the native contract hash), which breaks the `Hashtable` API and changes the hash the nanoCLR expects. `[ExcludeType]` is also valid only on classes, structs and enums.
- Assembly is strong-named (`key.snk`, `SignAssembly=true`) and versioned via Nerdbank.GitVersioning (`version.json`) — don't hand-edit version/assembly-info files.

## CI/PR expectations

- Every project sets `RestorePackagesWithLockFile`; `packages.lock.json` files are generated by `dotnet restore` and must be committed in sync. Restore runs in locked mode on CI (`RestoreLockedMode` when `TF_BUILD`/`ContinuousIntegrationBuild` is set), so don't hand-edit lock files: restore locally and commit the result.
- The pipeline (`azure-pipelines.yml`) extends the shared `v2/class-lib-pipeline.yml` template from `nf-tools`. The package gets its `nfnc-<native contract hash>` tag from the SDK at pack time; check it's still present after SDK upgrades.
- Dependency updates arrive as automated PRs targeting the `.csproj` and `packages.lock.json` files (workflows `update-dependencies*.yml`, twice a week).
