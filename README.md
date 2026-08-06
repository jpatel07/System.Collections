# System.Collections — Standalone Study Project

This repo is a **study copy** of the `System.Collections` library from
[dotnet/runtime](https://github.com/dotnet/runtime) — the actual source code Microsoft ships as
part of .NET (`List<T>`'s siblings: `LinkedList<T>`, `OrderedDictionary<TKey,TValue>`,
`PriorityQueue<TElement,TPriority>`, `SortedDictionary<TKey,TValue>`, `SortedList<TKey,TValue>`,
`SortedSet<T>`, `Stack<T>`, `BitArray`, and `StructuralComparisons`).

It exists to let you **read, build, run, debug, and test the real implementation** of these types
without cloning or building the entire `dotnet/runtime` repo (multi-GB, native toolchains, a
pinned SDK, and the full Arcade build system).

## What "standalone" means here

The original download was just the `src/libraries/System.Collections` folder pulled out of the
monorepo, which on its own doesn't build — it relies on shared build infrastructure (`eng/`,
root `Directory.Build.props`, a `System.Private.CoreLib` project reference, an internal
Arcade test SDK, etc.) that only exists inside the full repo.

This project was rewired to build against your **installed .NET SDK's own compiled framework**
instead of building that infrastructure from source:

- `src/System.Collections.csproj` — the actual implementation. Builds as a normal SDK-style
  class library (`net10.0`), with a handful of small shared helper files (`HashHelpers`,
  `BitHelper`, etc.) vendored in from CoreLib since they were link-referenced, not included.
- `ref/System.Collections.csproj` — the public API surface (reference assembly stubs).
- `tests/System.Collections.Tests.csproj` — the real upstream xUnit test suite for the types
  above (27,000+ tests), running against the vendored source with the standard `xunit` NuGet
  packages instead of the internal Arcade test harness.
- `StudyApp/StudyApp.csproj` — a tiny runnable console project referencing the vendored source,
  useful as a scratchpad for setting breakpoints and stepping through the real algorithms.

Because the vendored assembly is *also* named `System.Collections` — same as the one already
built into your SDK — every project that references it does so with an
[assembly alias](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/extern-alias)
(`extern alias study;`), so `study::System.Collections.Generic.SortedSet<T>` unambiguously means
*this* source, not the SDK's compiled copy. You'll see that alias throughout `tests/`.

**Not included:** `List<T>`, `Dictionary<TKey,TValue>`, `HashSet<T>`, and `Queue<T>` aren't part
of this library at all — they're implemented in `System.Private.CoreLib` for bootstrapping
reasons and were never part of this download.

## Building and running

```sh
dotnet build System.Collections.slnx     # builds everything: src, ref, tests, StudyApp
dotnet test tests/System.Collections.Tests.csproj
dotnet run --project StudyApp/StudyApp.csproj
```

## Source and license

The code here is Microsoft's, taken verbatim (aside from the small adaptations noted above and
marked `STUDY-PROJECT NOTE` in comments) from the [dotnet/runtime](https://github.com/dotnet/runtime)
repository, licensed under the **MIT License** — see [`LICENSE.TXT`](LICENSE.TXT). MIT is
permissive and free to use, study, modify, and share; this repo carries no license beyond that.

This is an unofficial, personal study copy — not affiliated with or endorsed by Microsoft or the
.NET Foundation. For the authoritative, up-to-date source, see the
[dotnet/runtime repository](https://github.com/dotnet/runtime) directly.
