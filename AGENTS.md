# SignalAnalysis

## Project overview

SignalAnalysis is a desktop application for signal analysis. It supports descriptive
statistics, FFT, fractal dimension, entropy, numerical differentiation and integration.

## Repository structure

- `SignalAnalysis` is the original, operational WinForms application.
- `SignalAnalysis.UnitTest` contains the MSTest numerical tests and references the WinForms project.
- `SignalAnalysis.WinUI` is the partially migrated WinUI 3 application.
- `SignalAnalysis.WinUI.Template` is the WinUI 3 template project.
- `SignalAnalysis.Uno` is an early-stage Uno Platform project outside `SignalAnalysis.sln`.

## Migration objectives

- Preserve WinForms as the functional and numerical reference. Modify it only on explicit request.
- Complete the existing WinUI 3 migration. Reuse its implementation where appropriate and use
  MVVM with `CommunityToolkit.Mvvm`.
- Keep algorithms independent of UI frameworks. Plan for a platform-independent
  `SignalAnalysis.Core` library targeting `net10.0`. This project does not exist yet.
- After WinUI 3, target Windows and macOS desktops with Uno Platform. Mobile development
  is out of scope. Treat numerical optimization as separate future work.

## Numerical correctness

Preserve numerical behavior during migration. Compare results with the original implementation
and existing tests. Report discrepancies and separate defect fixes from migration changes.
Explain any algorithm changes and add regression tests when modifying numerical code.

## Codex Cloud environment

Only in the prepared Codex Cloud environment (Debian 13, Linux x86_64), activate the
installed SDK in the current shell. On other systems, use the local SDK configuration.

```bash
export DOTNET_ROOT=/workspace/.dotnet10
export DOTNET_CLI_HOME=/workspace/.signal-home
export DOTNET_CLI_TELEMETRY_OPTOUT=1
export PATH="$DOTNET_ROOT:$PATH"
dotnet --version
```

Expect `10.0.405` in Cloud. Report any mismatch. Do not automatically reinstall or upgrade the SDK.

## Build and test instructions

For the current numerical suite on Linux, run these commands from the repository root.

```bash
dotnet restore SignalAnalysis.UnitTest \
    -p:EnableWindowsTargeting=true

dotnet test SignalAnalysis.UnitTest \
    -p:EnableWindowsTargeting=true \
    -p:NoWarn=WFO1000 \
    -p:DisableTransitiveFrameworkReferences=true \
    --no-restore
```

Keep these temporary options local to this Linux procedure. Do not apply them to future
platform-independent Core projects.

- `EnableWindowsTargeting=true` permits restore and compilation of Windows targets on Linux.
- `NoWarn=WFO1000` suppresses the known WinForms designer serialization diagnostic for this build.
- `DisableTransitiveFrameworkReferences=true` keeps the WinForms project's Windows Desktop
  framework reference out of the test runtime configuration. The tests require only
  `Microsoft.NETCore.App`.

Never edit `runtimeconfig.json`, `deps.json` or other generated artifacts to force tests to pass.
Report build diagnostics separately from test failures. The known `MSB3277` warning concerns
conflicting versions of `System.Drawing.Common`. The historical baseline is 27 passing tests.
Report actual totals as the suite evolves.

## Windows validation

Use Visual Studio 2026 on Windows for full WinUI 3 builds and visual validation.
Passing Linux numerical tests does not validate the WinForms or WinUI 3 interfaces.
Avoid unnecessary graphical tools, mobile workloads and emulators.
GitHub Actions is optional in the current workflow.

## Development workflow

- Respect the requested scope. Use the existing checkout unless instructed otherwise.
- Keep changes focused and reviewable. Avoid unrelated refactoring and dependency upgrades.
- Skip automatic builds and tests for informational audits and documentation-only changes.
  Run relevant tests whenever numerical behavior may change or testing is explicitly requested.
- Report validation results and limitations accurately.
- Obtain explicit repository owner authorization before pushing directly to `master` or merging a pull request.
- Write repository documentation and code comments in English. Reply to the owner in Spanish
  unless asked otherwise.
