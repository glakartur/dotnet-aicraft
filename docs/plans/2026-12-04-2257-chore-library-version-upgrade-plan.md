---
title: Podniesienie wersji bibliotek i wsparcie .NET 10 oraz .NET 11 - Plan
type: chore
date: 2026-12-04
topic: library-version-upgrade
artifact_contract: ce-unified-plan/v1
product_contract_source: ce-brainstorm
execution: code
---

# Podniesienie wersji bibliotek i wsparcie .NET 10 oraz .NET 11 - Plan

## Goal Capsule

- **Objective:** Narzędzie `dotnet-aicraft` i jego daemon używają najnowszych stabilnych wersji bibliotek i działają jednocześnie na .NET 10 i na .NET 11. Użytkownik z .NET 10 SDK instaluje i używa narzędzia tak jak teraz. Użytkownik z .NET 11 dostaje wersję zbudowaną dla .NET 11.
- **Means:** Zmiana wersji pakietów NuGet i narzędzia `dotnet` w manifeście `.config/dotnet-tools.json`. Drugi docelowy framework `net11.0` obok `net10.0` we wszystkich projektach. Instalacja obu SDK w CI i w workflow publikacji.
- **Product authority:** Prośba właściciela repozytorium: „Podnieś wersję bibliotek użytych w projekcie”. Odpowiedź właściciela w wątku `[Q1]` (2026-12-04): „chciałbym wspierać w tym samym czasie dotnet 10 i 11 (także na buildzie wysyłanym do gitlab package stora”. Odpowiedź właściciela w wątku `[Q2]` (2026-12-04): „chodziło o paczkę nuget wysyłaną z poziomu ci/cd na nuget”. Celem publikacji jest więc nuget.org przez `.github/workflows/publish.yml`, a nie GitLab. Sesja była bez dialogu. Każdą inną niejasność rozstrzyga najbezpieczniejsze założenie z sekcji Key Decisions.
- **Open blockers:** Brak. Pytanie `[Q2]` o publikację ma odpowiedź właściciela (patrz Key Decisions).

---

## Product Contract

### Summary

Podnosimy wersje wszystkich bezpośrednich zależności NuGet i narzędzia CycloneDX do najnowszych wersji stabilnych. Projekty mają dwa docelowe frameworki: `net10.0` i `net11.0`. Jedna paczka narzędzia ma pliki dla obu frameworków. Wymaganie „.NET 10 SDK or later” z `README.md` nadal jest prawdziwe. Zachowanie komend CLI nie zmienia się.

### Problem Frame

Ostatnia aktualizacja pakietów była 2026-09-06 (commit `c15b195`). Od tego czasu wyszły nowe wersje Roslyn (5.12.0), MSBuild (18.10–18.12), stabilna wersja `System.CommandLine` 3.0.0 oraz .NET 11 (2026-11-10). Projekt nadal używa wersji preview `System.CommandLine` (`3.0.0-preview.7.26381.103`).

Pakiety MSBuild od wersji 18.10 mają zasoby `lib` tylko dla `net11.0` (oraz `netstandard2.0` i `net472`). Wersja 18.9.6 to ostatnia z zasobami dla `net10.0`. Daemon ładuje MSBuild z zainstalowanego SDK (`ExcludeAssets="runtime"`). Jedna wersja pakietów MSBuild nie pasuje więc do obu frameworków. Właściciel chce wspierać .NET 10 i .NET 11 jednocześnie, także w paczce, którą publikuje.

### Key Decisions

- **Zakres to bezpośrednie zależności NuGet w projektach `src/` i `tests/`, narzędzie w `.config/dotnet-tools.json` oraz docelowe frameworki.** Wersje akcji GitHub Actions i projekty w `tests/fixtures/` są poza zakresem. Wersje SDK instalowane w workflow (`dotnet-version`) są w zakresie, bo budowanie `net11.0` wymaga .NET 11 SDK. Governs R1, R2, R12.
- **Projekty mają dwa docelowe frameworki: `net10.0` i `net11.0`.** To decyzja właściciela w wątku `[Q1]`. Zastępuje wcześniejszą decyzję `[A2]` („zostajemy na `net10.0`”). Odrzucone opcje: tylko `net10.0` (właściciel chce .NET 11), tylko `net11.0` (użytkownicy .NET 10 tracą wsparcie). Governs R4, R8, R9.
- **Projekt testów też ma oba frameworki** (`[A7]`). Testy sprawdzają każdą wersję narzędzia na jej frameworku. Odrzucone opcje: testy tylko na `net10.0` (wersja `net11.0` bez testów), osobny projekt testów dla `net11.0` (podwójna struktura bez zysku). Governs R4, R12.
- **Pakiety MSBuild mają osobne wersje dla każdego frameworku** (`[A8]`). Dla `net10.0` zostaje 18.9.6, bo to ostatnia wersja z zasobami `net10.0`. Dla `net11.0` jest 18.12.2. Ta decyzja poprawia `[A3]`: wersja 18.11.0 z `[A3]` nie ma zasobów `net10.0`, a jej zasoby `net11.0` pasują do MSBuild z .NET 11. Odrzucone opcje: 18.11.0 dla obu (błąd z `[A3]`), 18.12.2 dla obu (ten sam problem dla `net10.0`), 18.9.6 dla obu (`net11.0` bez nowszego API). Governs R5.
- **Budowanie repozytorium wymaga .NET 11 SDK** (`[A9]`). Kompilacja `net11.0` nie działa na .NET 10 SDK. CI i workflow publikacji instalują .NET 10 i .NET 11, bo testy `net10.0` potrzebują środowiska .NET 10. `Microsoft.SourceLink.GitHub` działa tylko podczas budowania, więc przechodzi na 11.0.100. Ta decyzja zastępuje dawne wymaganie „SourceLink zostaje w linii 10.0.x”. Odrzucona opcja: SourceLink 10.0.404 (linia dla .NET 10 SDK, którego budowanie już nie używa). Użytkownik narzędzia nadal potrzebuje tylko .NET 10 SDK lub nowszego. Governs R7, R12, R13.
- **Jedna paczka `dotnet-aicraft` ma pliki dla obu frameworków** (`[A10]`). `dotnet tool install` wybiera najnowszy framework, który działa na komputerze użytkownika. Nazwa paczki, komenda i schemat wersji nie zmieniają się. Odrzucone opcje: dwie paczki o różnych nazwach (zmiana publicznej nazwy), osobne wersje paczki dla każdego frameworku (użytkownik musi wybrać sam). Governs R8, R9, R10.
- **`System.CommandLine` przechodzi z preview na stabilną wersję 3.0.0.** Ta sama główna wersja, a stabilna wersja usuwa zależność od preview w paczce narzędzia. Wersja 3.0.0 ma zasoby `net10.0`, więc działa dla obu frameworków. Odrzucona opcja: zostać na preview.7. Governs R3.
- **Testy zostają na xunit v2.** `xunit` 2.9.3 to już najnowsza wersja v2. Migracja na `xunit.v3` to zmiana kodu testów, a nie podniesienie wersji. Odrzucona opcja: `xunit.v3` 4.0.4. Governs R1.
- **Paczka z oboma frameworkami trafia do nuget.org przez istniejący workflow publikacji** (`[Q2]`). Właściciel potwierdził, że „gitlab package store” z `[Q1]` oznaczał paczkę NuGet, którą CI/CD wysyła do nuget.org. Cel publikacji, Trusted Publishing i sekret `NUGET_USER` nie zmieniają się. GitLab Package Registry nie jest celem tej pracy. Governs R10.
- **Tylko wersje stabilne.** Wersje preview i rc mają większe ryzyko i nie są potrzebne do celu. Governs R1.

### Requirements

**Wersje pakietów**

- R1. Każda bezpośrednia zależność NuGet i narzędzie CycloneDX ma najnowszą stabilną wersję, która spełnia R5 i R7.
- R2. Ta sama biblioteka ma tę samą wersję we wszystkich projektach dla tego samego docelowego frameworku.
- R3. `System.CommandLine` ma stabilną wersję 3.0.0 we wszystkich projektach.

**Docelowe frameworki**

- R4. Wszystkie projekty w `src/` i projekt `tests/DotnetAICraft.Tests` mają dwa docelowe frameworki: `net10.0` i `net11.0`.
- R5. Dla `net10.0` pakiety `Microsoft.Build.Framework` i `Microsoft.NET.StringTools` mają najnowszą stabilną wersję z zasobami `lib` dla `net10.0` (dziś 18.9.6). Dla `net11.0` mają najnowszą stabilną wersję (dziś 18.12.2).
- R6. Każda wersja narzędzia i daemona rejestruje najnowszy zainstalowany SDK, którego MSBuild działa na jej środowisku uruchomieniowym. Na komputerze tylko z .NET 10 SDK narzędzie działa tak jak teraz.
- R7. `Microsoft.SourceLink.GitHub` ma najnowszą stabilną wersję, która działa z .NET 11 SDK (dziś 11.0.100).

**Paczka i publikacja**

- R8. Paczka `dotnet-aicraft` ma jedną nazwę i jedną wersję dla obu frameworków. Ma katalogi `tools/net10.0/any/` i `tools/net11.0/any/`. Każdy katalog ma `dotnet-aicraft` i `aicraft-daemon` zbudowane dla tego frameworku.
- R9. `dotnet tool install` na komputerze tylko z .NET 10 instaluje wersję `net10.0`. Na komputerze z .NET 11 instaluje wersję `net11.0`.
- R10. Workflow publikacji (`.github/workflows/publish.yml`) instaluje .NET 10 SDK i .NET 11 SDK, buduje i testuje oba frameworki i publikuje jedną paczkę z R8 do nuget.org, tak jak teraz (`[Q2]`).

**Zachowanie i weryfikacja**

- R11. Komendy CLI dają ten sam wynik co przed zmianą na obu frameworkach. Jeśli nowa wersja wymaga zmiany kodu, zmiana nie może zmienić opcji, nazw komend ani formatu `text` i `json`.
- R12. Workflow CI (`.github/workflows/ci.yml`) instaluje .NET 10 SDK i .NET 11 SDK i przechodzi na Linux, macOS i Windows: restore, build, test dla obu frameworków i pack.
- R13. `README.md` mówi, że narzędzie działa z .NET 10 i z .NET 11. `CONTRIBUTING.md` mówi, że budowanie wymaga .NET 11 SDK.
- R14. `CHANGELOG.md` w sekcji `[Unreleased]` opisuje podniesienie wersji i dodanie `net11.0`.

### Docelowe wersje (stan NuGet na 2026-12-04)

Tabela jest punktem startowym dla planu. Plan sprawdza wersje ponownie przed zmianą.

| Pakiet | Teraz | Cel | Uwagi |
|---|---|---|---|
| Microsoft.CodeAnalysis.CSharp | 5.9.0 | 5.12.0 | wymaga `Microsoft.Build.Framework` >= 18.7.1 |
| Microsoft.CodeAnalysis.Workspaces.MSBuild | 5.9.0 | 5.12.0 | ma grupę `net10.0`; `net11.0` używa tej grupy |
| Microsoft.CodeAnalysis.CSharp.Workspaces | 5.9.0 | 5.12.0 | |
| Microsoft.Build.Locator | 1.11.2 | 1.11.2 | już najnowsza |
| Microsoft.Build.Framework | 18.9.6 | `net10.0`: 18.9.6; `net11.0`: 18.12.2 | 18.10+ nie ma zasobów `net10.0` (R5) |
| Microsoft.NET.StringTools | 18.9.6 | `net10.0`: 18.9.6; `net11.0`: 18.12.2 | jak wyżej (R5) |
| System.CommandLine | 3.0.0-preview.7.26381.103 | 3.0.0 | R3 |
| Microsoft.SourceLink.GitHub | 10.0.400 | 11.0.100 | budowanie na .NET 11 SDK (R7) |
| Microsoft.NET.Test.Sdk | 18.9.0 | 18.12.0 | |
| xunit | 2.9.3 | 2.9.3 | już najnowsza v2 |
| xunit.runner.visualstudio | 4.0.0 | 4.0.2 | |
| cyclonedx (dotnet tool) | 6.2.0 | 6.3.2 | |

### Scope Boundaries

- Usunięcie wsparcia `net10.0` lub wymaganie .NET 11 od użytkowników narzędzia: poza zakresem.
- Wersje preview .NET 12 i `net12.0`: poza zakresem.
- Migracja testów na `xunit.v3`: poza zakresem.
- Wersje akcji GitHub Actions (`actions/checkout@v4`, `actions/setup-dotnet@v4`, `actions/upload-artifact@v4`, `NuGet/login@v1`): poza zakresem. Zmiana parametru `dotnet-version` jest w zakresie (R10, R12).
- Centralne zarządzanie wersjami (`Directory.Packages.props`): poza zakresem. Ta zmiana nie jest potrzebna do celu.
- Zależności przechodnie (np. `Microsoft.Extensions.*`): nie dodajemy ich jawnie.
- Podniesienie wersji samego narzędzia (`<Version>0.1.0</Version>`): poza zakresem.
- Nowy cel publikacji (np. GitLab Package Registry): poza zakresem. Paczka trafia tylko do nuget.org (`[Q2]`).

### Dependencies / Assumptions

- Środowisko tej sesji nie ma zainstalowanego `dotnet`. Weryfikację R6, R9, R11 i R12 robi CI na pull requeście albo lokalny build u właściciela.
- Fakt (nuspec z NuGet, 2026-12-04): `Microsoft.Build.Framework` i `Microsoft.NET.StringTools` 18.9.6 mają grupę `net10.0`. Wersje 18.10.1, 18.11.0 i 18.12.2 mają grupę `net11.0` i nie mają `net10.0`.
- Założenie: `Microsoft.Build.Locator` 1.11.2 domyślnie pomija SDK, które wymaga nowszego środowiska uruchomieniowego niż bieżące. Wtedy wersja `net10.0` nie rejestruje .NET 11 SDK. Plan to sprawdza (R6).
- Założenie: `System.CommandLine` 3.0.0 może mieć zmiany API względem preview.7. Plan sprawdza listę zmian i testy komend w `tests/DotnetAICraft.Tests/Commands/`.
- Fakt: `.github/workflows/publish.yml` publikuje tylko do nuget.org (Trusted Publishing, `NuGet/login@v1`). To jest cel publikacji, o który chodziło właścicielowi (`[Q2]`).

### Outstanding Questions

**Resolve Before Planning**

- Brak. `[Q2]` ma odpowiedź: paczka trafia do nuget.org przez `.github/workflows/publish.yml` (Key Decisions, R10).

**Deferred to Planning**

- Jak spakować daemon dla obu frameworków? Target `IncludeAicraftDaemonInPackage` w `src/DotnetAICraft/DotnetAICraft.csproj` używa `$(TargetFramework)`, a przy dwóch frameworkach pakowanie biegnie w zewnętrznym buildzie bez tej właściwości.
- Czy `README.md` musi podawać minimalne pasmo .NET 10 SDK, skoro wersja `net10.0` używa MSBuild 18.9.6? Plan sprawdza to na najstarszym .NET 10 SDK, które CI może zainstalować.
- Czy `System.CommandLine` 3.0.0 wymaga zmian w kodzie komend i w testach?

### Sources / Research

- `src/AICraftDaemon/AICraftDaemon.csproj`, `src/DotnetAICraft.Core/DotnetAICraft.Core.csproj`, `src/DotnetAICraft/DotnetAICraft.csproj`, `tests/DotnetAICraft.Tests/DotnetAICraft.Tests.csproj`: bieżące wersje pakietów i `TargetFramework`.
- `src/DotnetAICraft/Program.cs` i `src/AICraftDaemon/Daemon/DaemonExecutable.cs`: rejestracja najnowszego SDK przez `MSBuildLocator.QueryVisualStudioInstances()`.
- `.config/dotnet-tools.json`: CycloneDX 6.2.0, używany w `.github/workflows/publish.yml` do SBOM.
- `.github/workflows/ci.yml` i `.github/workflows/publish.yml`: `dotnet-version: '10.x'`, publikacja tylko do nuget.org.
- `README.md`: „Requires .NET 10 SDK or later”.
- Commit `c15b195` („packages update”): poprzednie podniesienie wersji, ten sam zestaw plików.
- Wątek `[Q1]` w PR #2: decyzja właściciela o wsparciu .NET 10 i .NET 11.
- Wątek `[Q2]` w PR #2: odpowiedź właściciela, że celem publikacji jest nuget.org przez CI/CD.
- NuGet API (`api.nuget.org/v3-flatcontainer`, pliki nuspec) i metadane wydań .NET (`dotnetcli.blob.core.windows.net/dotnet/release-metadata`), stan na 2026-12-04: .NET 10 SDK 10.0.404, .NET 11 SDK 11.0.100 (2026-11-10).
