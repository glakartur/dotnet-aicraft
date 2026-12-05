---
title: "Microsoft.Build package versions must follow the target framework, not the newest SDK"
date: 2026-12-05
category: architecture-patterns
module: DotnetAICraft
problem_type: architecture_pattern
component: tooling
severity: medium
applies_when:
  - "Bumping Microsoft.Build.Framework or Microsoft.NET.StringTools"
  - "Adding or dropping a target framework in src/ or tests/ projects"
  - "Choosing a package version by reading which MSBuild the newest SDK ships"
tags: [msbuild, nuget, target-framework, net10, net11, packaging]
---

# Microsoft.Build package versions must follow the target framework, not the newest SDK

## Context

The library upgrade on PR #2 moved the tool to `net10.0` and `net11.0` in one package (plan: `docs/plans/2026-12-04-2257-chore-library-version-upgrade-plan.md`). The first plan decision (thread `[A3]`) picked `Microsoft.Build.Framework` 18.11.0 for both frameworks. The reasoning: the package must not be newer than the MSBuild in the latest .NET 10 SDK, because the daemon loads MSBuild from the installed SDK (`ExcludeAssets="runtime"`). Thread `[A8]` corrected it after the NuGet nuspec files were read. That reading is the only source for the claim below, as of 2026-12-04.

## Guidance

- The MSBuild SDK version does not choose the package version. The `lib` groups of the package do. 18.9.6 has a `net10.0` group. 18.10.1, 18.11.0 and 18.12.2 have `net11.0` and no `net10.0` group (nuspec check, plan section Sources).
- Keep one conditional `ItemGroup` per framework, as in `src/DotnetAICraft.Core/DotnetAICraft.Core.csproj`: 18.9.6 for `net10.0`, 18.12.2 for `net11.0`. Apply the same to `Microsoft.NET.StringTools`, and to the Daemon and Tests projects.
- Before bumping, read the nuspec dependency groups of the new version. Do not infer them from the SDK release notes.
- Do not use `Directory.Packages.props` or a shared `Directory.Build.props` to hide the split. The plan rejected that as a structure change.

## Why This Matters

A single version for both frameworks looks fine in a plan. It gives a wrong or unusable reference for one framework. The tool then fails on that framework only. Roslyn 5.12.0 needs `Microsoft.Build.Framework` >= 18.7.1 for `net10.0`, so 18.9.6 stays valid for it.

## When to Apply

- Any bump of a `Microsoft.Build.*` package.
- Any change of the `TargetFrameworks` list.
- Dropping `net10.0`: then one version remains and the conditions can go.

## Examples

Before (`[A3]`, rejected): `Microsoft.Build.Framework` 18.11.0 for both frameworks.

After: see the two conditional `ItemGroup` blocks in `src/DotnetAICraft.Core/DotnetAICraft.Core.csproj`.

Verification stays with a human (AI output). CI on PR #2 passed on Linux, macOS and Windows, and the `oldest-net10-sdk` job passed.
