---
title: Podniesienie wersji bibliotek - Plan
type: chore
date: 2026-12-04
topic: library-version-upgrade
artifact_contract: ce-unified-plan/v1
product_contract_source: ce-brainstorm
execution: code
---

# Podniesienie wersji bibliotek - Plan

## Goal Capsule

- **Objective:** Narzędzie `dotnet-aicraft` i jego daemon używają najnowszych stabilnych wersji bibliotek, które działają z .NET 10 SDK. Użytkownik z .NET 10 SDK instaluje i używa narzędzia tak jak teraz.
- **Means:** Zmiana wersji pakietów NuGet i narzędzia `dotnet` w manifeście `.config/dotnet-tools.json`.
- **Product authority:** Prośba właściciela repozytorium: „Podnieś wersję bibliotek użytych w projekcie”. Sesja była bez dialogu. Każdą niejasność rozstrzyga najbezpieczniejsze założenie z sekcji Key Decisions.
- **Open blockers:** Brak. Pytanie o osobną pracę na .NET 11 nie blokuje tej pracy (Scope Boundaries).

---

## Product Contract

### Summary

Podnosimy wersje wszystkich bezpośrednich zależności NuGet i narzędzia CycloneDX do najnowszych wersji stabilnych, które są zgodne z .NET 10. Docelowy framework (`net10.0`) i wymaganie „.NET 10 SDK or later” z `README.md` nie zmieniają się. Zachowanie komend CLI nie zmienia się.

### Problem Frame

Ostatnia aktualizacja pakietów była 2026-09-06 (commit `c15b195`). Od tego czasu wyszły nowe wersje Roslyn (5.12.0), MSBuild (18.10–18.12), stabilna wersja `System.CommandLine` 3.0.0 oraz .NET 11 (2026-11-10). Projekt nadal używa wersji preview `System.CommandLine` (`3.0.0-preview.7.26381.103`). Część nowych wersji jest związana z .NET 11 SDK. Bezmyślne „podnieś wszystko do najnowszej” zmieniłoby minimalne wymagane SDK, a to jest publiczna obietnica narzędzia.

### Key Decisions

- **Zakres to bezpośrednie zależności NuGet w projektach `src/` i `tests/` oraz narzędzie w `.config/dotnet-tools.json`.** Akcje GitHub Actions, docelowy framework i projekty w `tests/fixtures/` są poza zakresem. Słowo „biblioteki” w prośbie wskazuje na pakiety. Governs R1, R2.
- **Zostajemy na `net10.0` i na .NET 10 SDK.** Przejście na .NET 11 zmienia publiczne wymaganie z `README.md` i nie jest częścią prośby. Odrzucona opcja: `net11.0` i pakiety z linii 11.x. Governs R4, R5, R6.
- **Pakiety MSBuild nie mogą wymagać MSBuild nowszego niż w najnowszym .NET 10 SDK.** SDK 10.0.404 ma MSBuild 18.11, a `Microsoft.Build.Framework` 18.12.2 odpowiada VS 18.12 i .NET 11 SDK 11.0.100. Odrzucona opcja: 18.12.2, bo daemon ładuje MSBuild z zainstalowanego SDK (`ExcludeAssets="runtime"`). Governs R5.
- **`System.CommandLine` przechodzi z preview na stabilną wersję 3.0.0.** Ta sama główna wersja, a stabilna wersja usuwa zależność od preview w paczce narzędzia. Odrzucona opcja: zostać na preview.7. Governs R3.
- **Testy zostają na xunit v2.** `xunit` 2.9.3 to już najnowsza wersja v2. Migracja na `xunit.v3` to zmiana kodu testów, a nie podniesienie wersji. Odrzucona opcja: `xunit.v3` 4.0.4. Governs R1.
- **Tylko wersje stabilne.** Wersje preview i rc mają większe ryzyko i nie są potrzebne do celu. Governs R1.

### Requirements

**Wersje pakietów**

- R1. Każda bezpośrednia zależność NuGet i narzędzie CycloneDX ma najnowszą stabilną wersję, która spełnia R4–R6.
- R2. Ta sama biblioteka ma tę samą wersję we wszystkich projektach, w których występuje.
- R3. `System.CommandLine` ma stabilną wersję 3.0.0 we wszystkich projektach.

**Zgodność z .NET 10**

- R4. Wszystkie projekty nadal mają `TargetFramework` = `net10.0`.
- R5. `Microsoft.Build.Framework` i `Microsoft.NET.StringTools` mają wersję nie wyższą niż MSBuild w najnowszym .NET 10 SDK (18.11).
- R6. Pakiety, które mają osobne linie dla .NET 10 i .NET 11 (np. `Microsoft.SourceLink.GitHub`), zostają w linii 10.0.x.

**Zachowanie i weryfikacja**

- R7. Komendy CLI dają ten sam wynik co przed zmianą. Jeśli nowa wersja wymaga zmiany kodu, zmiana nie może zmienić opcji, nazw komend ani formatu `text` i `json`.
- R8. Workflow CI (`.github/workflows/ci.yml`) przechodzi na Linux, macOS i Windows: restore, build, test i pack.
- R9. `CHANGELOG.md` w sekcji `[Unreleased]` opisuje podniesienie wersji.

### Docelowe wersje (stan NuGet na 2026-12-04)

Tabela jest punktem startowym dla planu. Plan sprawdza wersje ponownie przed zmianą.

| Pakiet | Teraz | Cel | Uwagi |
|---|---|---|---|
| Microsoft.CodeAnalysis.CSharp | 5.9.0 | 5.12.0 | wymaga `Microsoft.Build.Framework` >= 18.7.1 |
| Microsoft.CodeAnalysis.Workspaces.MSBuild | 5.9.0 | 5.12.0 | ma grupę `net10.0` |
| Microsoft.CodeAnalysis.CSharp.Workspaces | 5.9.0 | 5.12.0 | |
| Microsoft.Build.Locator | 1.11.2 | 1.11.2 | już najnowsza |
| Microsoft.Build.Framework | 18.9.6 | 18.11.0 | nie 18.12.2 (R5) |
| Microsoft.NET.StringTools | 18.9.6 | 18.11.0 | nie 18.12.2 (R5) |
| System.CommandLine | 3.0.0-preview.7.26381.103 | 3.0.0 | R3 |
| Microsoft.SourceLink.GitHub | 10.0.400 | 10.0.404 | nie 11.0.100 (R6) |
| Microsoft.NET.Test.Sdk | 18.9.0 | 18.12.0 | |
| xunit | 2.9.3 | 2.9.3 | już najnowsza v2 |
| xunit.runner.visualstudio | 4.0.0 | 4.0.2 | |
| cyclonedx (dotnet tool) | 6.2.0 | 6.3.2 | |

### Scope Boundaries

- Przejście na `net11.0` lub .NET 11 SDK (MSBuild 18.12, SourceLink 11.x): poza zakresem. Czy to ma być osobna praca, decyduje właściciel. Rekomendacja: tak, jako osobny brainstorm, bo zmienia wymaganie SDK dla użytkowników.
- Migracja testów na `xunit.v3`: poza zakresem.
- Wersje akcji GitHub Actions (`actions/checkout@v4`, `actions/setup-dotnet@v4`, `actions/upload-artifact@v4`, `NuGet/login@v1`): poza zakresem.
- Centralne zarządzanie wersjami (`Directory.Packages.props`): poza zakresem. Ta zmiana nie jest potrzebna do celu.
- Zależności przechodnie (np. `Microsoft.Extensions.*`): nie dodajemy ich jawnie.
- Podniesienie wersji samego narzędzia (`<Version>0.1.0</Version>`): poza zakresem.

### Dependencies / Assumptions

- Środowisko tej sesji nie ma zainstalowanego `dotnet`. Weryfikację R7 i R8 robi CI na pull requeście albo lokalny build u właściciela.
- Założenie: wersja 18.11 MSBuild w .NET 10 SDK 10.0.404 pochodzi z metadanych wydań .NET (`vs-version: 18.11.4`). Plan potwierdza, że `Microsoft.Build.Framework` 18.11.0 jest właściwą wersją dla tej linii.
- Założenie: `System.CommandLine` 3.0.0 może mieć zmiany API względem preview.7. Plan sprawdza listę zmian i testy komend w `tests/DotnetAICraft.Tests/Commands/`.

### Outstanding Questions

**Resolve Before Planning**

- Brak.

**Deferred to Planning**

- Czy `README.md` musi podawać minimalne pasmo SDK (np. 10.0.400), skoro pakiety MSBuild 18.11 mogą go wymagać? Plan sprawdza to na najstarszym SDK .NET 10, które CI może zainstalować.
- Czy `System.CommandLine` 3.0.0 wymaga zmian w kodzie komend i w testach?

### Sources / Research

- `src/AICraftDaemon/AICraftDaemon.csproj`, `src/DotnetAICraft.Core/DotnetAICraft.Core.csproj`, `src/DotnetAICraft/DotnetAICraft.csproj`, `tests/DotnetAICraft.Tests/DotnetAICraft.Tests.csproj`: bieżące wersje pakietów.
- `.config/dotnet-tools.json`: CycloneDX 6.2.0, używany w `.github/workflows/publish.yml` do SBOM.
- `README.md`: „Requires .NET 10 SDK or later”.
- Commit `c15b195` („packages update”): poprzednie podniesienie wersji, ten sam zestaw plików.
- NuGet API (`api.nuget.org/v3-flatcontainer`) i metadane wydań .NET (`dotnetcli.blob.core.windows.net/dotnet/release-metadata`), stan na 2026-12-04: .NET 10 SDK 10.0.404 (VS 18.11), .NET 11 SDK 11.0.100 (VS 18.12).
