# Changelog

## [Unreleased]

### Added
- `net11.0` target next to `net10.0`. One package holds a build and a daemon for each framework, and `dotnet tool install` picks the one that fits the machine.
- `hierarchy` command — type inheritance lineage, the counterpart to `impls`.
  Returns a nested tree of a type's base types (`--direction up`) or derived
  types (`--direction down`), transitively across all solution projects and
  generics-aware. `--direction` is required (`up`/`down`, no default);
  `--include-framework` extends `up` through BCL/framework bases up to `object`
  (omitted by default); `--max-depth` caps traversal (no cap by default, with
  truncated nodes always marked). Interface `down` lists derived interfaces only
  (implementing classes remain `impls`). JSON rides the `impls` envelope, with
  each match's `result` as the root tree node.
- `--format <text|json>` option on every command. `text` is the new default and
  uses a compiler/ripgrep-style hybrid (`file:line:col: context` for location
  lists; MSBuild-style `severity file:line:col [CODE]: message` for
  `diagnostics`; a rich block layout for `definition`). It is optimized for LLM
  consumption — significantly cheaper in tokens than pretty-printed JSON for
  the dominant list shape. `--format json` preserves the existing
  pretty-printed JSON schema 1:1 for scripting use.
- Hard ordering guarantee for `--debug` output: debug lines from the daemon
  are flushed to stderr **before** the stdout result, so result parsing is
  never interleaved with debug noise.

### Changed
- Updated NuGet packages to the latest stable versions, including stable `System.CommandLine` 3.0.0, Roslyn 5.12.0 and CycloneDX 6.3.2. `Microsoft.Build.Framework` stays on 18.9.6 for `net10.0`.
- Building from source needs the .NET 11 SDK.
- The daemon now detects added, deleted, renamed and moved `.cs` files (also
  directory moves) and updates the in-memory solution in one step per batch.
  Before, only edits of existing files were picked up, so `refs`, `symbols`,
  `unused` and `diagnostics` silently answered against a stale file set. New
  files whose owner project is not certain (legacy or nested projects, explicit
  `Compile` items, `Directory.Build.*` overrides), large batches and file-watcher
  errors trigger a full reload. `.slnx` and `Directory.Packages.props` changes now
  also trigger a reload, and a reload requested during a running reload is no
  longer dropped. `rename` right after a file-set change reloads first and returns
  `SOLUTION_LOADING` instead of applying changes to a diverged workspace.
- **Breaking (default stdout):** The default stdout format changed from
  pretty-printed JSON to the new `text` format described above. Scripts that
  parsed stdout as JSON must now pass `--format json` explicitly. The JSON
  schema itself is unchanged.
- **Breaking (output format):** File paths in command results are now emitted
  relative to the solution directory with forward-slash separators on all
  platforms. The absolute solution root is surfaced once per response: as a
  `SolutionRoot: <abs path>` header line in `--format text`, and as a top-level
  `solutionRoot` field in `--format json`. Affects `refs`, `impls`, `callers`,
  `symbols`, `diagnostics`, `definition`, `unused`, and `rename`. For commands
  whose JSON result was previously a top-level array (`refs`, `impls`,
  `diagnostics`), the array is now nested under `items` inside the envelope
  object. `rename` text output omits the `SolutionRoot:` header — its existing
  summary line stays as-is. Out-of-tree paths (different volume, generator
  output outside the solution tree) fall back to their absolute form with
  forward-slash normalization.
- `dotnet aicraft server start` is now a fast, idempotent ensure-running call.
  It no longer runs the daemon foreground process: instead it attaches to a
  running daemon (extending the idle deadline) or spawns one in the background
  and returns once it is ready. With `--idle-timeout` it applies the new
  value identically to `server reload --idle-timeout`. External scripts that
  relied on `server start` blocking until shutdown should switch to a
  long-lived monitoring loop or use the daemon's idle-timeout settings.
- Daemon auto-spawn (from query commands and `server start`) now invokes an
  internal hidden `server daemon` subcommand instead of `server start`. The
  `daemon` subcommand is intentionally undocumented and is for internal use
  only.

## [0.1.0] — unreleased

### Added
- `dotnet aicraft refs` — find all references to a symbol (by location or fully-qualified name)
- `dotnet aicraft rename` — safe cross-solution rename with `--dry-run` support
- `dotnet aicraft impls` — find implementations of interfaces and abstract members
- `dotnet aicraft callers` — call hierarchy (all callers of a method)
- `dotnet aicraft symbols` — search symbols by glob pattern
- `dotnet aicraft server start/stop/status/reload` — daemon lifecycle management
- Background daemon with Unix socket transport — solution loaded once, ~50ms responses
- Incremental file watching — `.cs` changes applied without full solution reload
- JSON output on stdout, logs on stderr — clean for agent consumption
- Cross-platform: Linux, macOS, Windows
- Session-scoped daemon idle auto-shutdown (default 60m) with `--idle-timeout` override (`off` or positive duration with `m|h`, e.g. `5m`, `1h`)
- Strict idle-timeout validation with non-mutating error behavior on invalid input
