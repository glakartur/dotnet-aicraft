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
- **Execution profile:** Jeden pull request. Units U1–U6 w kolejności z sekcji Sequencing. Środowisko planowania nie ma `dotnet`, więc build, testy i pakowanie sprawdza CI na pull requeście (Verification Contract).
- **Stop conditions:** Zatrzymaj pracę i zadaj pytanie właścicielowi w wątku pull requestu, gdy: (1) narzędzie wymaga minimalnego pasma .NET 10 SDK (KTD6), bo to zmienia obietnicę z `README.md`; (2) `System.CommandLine` 3.0.0 wymaga zmiany opcji, nazw komend lub formatu wyjścia (R11, KTD7); (3) paczka nie może mieć obu frameworków pod jedną nazwą (R8).
- **Who finishes:** Agent implementuje i otwiera zmianę jako Draft. Właściciel sprawdza wynik CI i paczkę, a potem decyduje o merge i o wydaniu.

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

**Rozważone i niezbudowane**

- Plik `global.json` w repozytorium: niezbudowany (KTD4). Zmiana decyzji wymaga dowodu, że `Microsoft.Build.Locator` ignoruje `global.json` w katalogu testów.
- Testy migawkowe tekstu pomocy (`--help`) dla `System.CommandLine` 3.0.0: niezbudowane (KTD7). Istniejące testy komend sprawdzają opcje i format. Zmiana decyzji wymaga zmiany w API parsera, której te testy nie widzą.
- Własny filtr wersji SDK w `Program.cs` i `DaemonExecutable.cs`: niezbudowany (KTD3). Biblioteka już filtruje. Zmiana decyzji wymaga wersji `Microsoft.Build.Locator`, która zmienia domyślne zachowanie.

**Deferred to Follow-Up Work**

- Sprawdzić plik `aicraft-daemon` (apphost) w paczce. Paczka powstaje na `ubuntu-latest`, więc apphost jest plikiem dla Linux. `DaemonClient.ResolveDaemonLaunchCommand` w `src/DotnetAICraft.Core/Daemon/DaemonClient.cs` najpierw szuka pliku `aicraft-daemon` bez rozszerzenia. Na macOS może więc znaleźć plik dla Linux zamiast `aicraft-daemon.dll`. To jest problem sprzed tej zmiany i nie jest zweryfikowany. Ta praca go nie zmienia.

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

- Jak spakować daemon dla obu frameworków? Odpowiedź: KTD1.
- Czy `README.md` musi podawać minimalne pasmo .NET 10 SDK? Odpowiedź: KTD6. CI sprawdza najstarsze pasmo. Jeśli test nie przechodzi, decyzję o `README.md` podejmuje właściciel.
- Czy `System.CommandLine` 3.0.0 wymaga zmian w kodzie komend i w testach? Odpowiedź: KTD7. Zakres zmian jest znany dopiero po kompilacji (Deferred to Implementation).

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
- `Microsoft.Build.Locator` (`src/MSBuildLocator/DotNetSdkLocationHelper.cs` w repozytorium `microsoft/MSBuildLocator`, gałąź `main`): domyślnie (`AllowQueryAllRuntimeVersions = false`) pomija SDK, którego wersja major (lub minor przy tej samej major) jest większa niż `Environment.Version`. Podstawa dla KTD3.
- nuspec `Microsoft.CodeAnalysis.Workspaces.MSBuild` 5.12.0: grupa `net10.0` wymaga `Microsoft.Build.Framework` >= 18.7.1. Podstawa dla KTD6.
- Paczka `cyclonedx` 6.3.2: katalogi `tools/net8.0`, `tools/net9.0`, `tools/net10.0`. Działa z `rollForward: false` na runnerze z .NET 10.

---

## Planning Contract

**Product Contract preservation:** Product Contract unchanged. Zmiany: Goal Capsule ma pola wykonania, „Deferred to Planning” wskazuje KTD z odpowiedzią, Scope Boundaries ma listę „Rozważone i niezbudowane” i „Deferred to Follow-Up Work”, Sources ma trzy nowe źródła. Wymagania R1–R14 i Key Decisions nie zmieniają się.

### Key Technical Decisions

- KTD1. **Daemon trafia do paczki przez `TargetsForTfmSpecificContentInPackage`.** (`[A11]`) Target `IncludeAicraftDaemonInPackage` w `src/DotnetAICraft/DotnetAICraft.csproj` przestaje działać jako `BeforeTargets="GenerateNuspec"`. Dodajemy go do listy `TargetsForTfmSpecificContentInPackage`. NuGet uruchamia te targety w każdym wewnętrznym buildzie, więc `$(TargetFramework)` i `AicraftDaemonBuildDir` mają poprawną wartość dla każdego frameworku. Target zwraca elementy `TfmSpecificPackageFile` z `PackagePath` `tools/$(TargetFramework)/any/`. Ten sam mechanizm używa SDK dla `PackAsTool`. Targety `CopyAicraftDaemonToOutput` i `CopyAicraftDaemonToPublish` dostają warunek `'$(TargetFramework)' != ''`, bo przy dwóch frameworkach zewnętrzny build też uruchamia `Build`. Odrzucone opcje: pętla po frameworkach w zewnętrznym buildzie (lista frameworków w dwóch miejscach), dodanie daemona do katalogu publikacji (pakowanie narzędzia czyta listę elementów, a nie katalog). Governs R8.
- KTD2. **Wersje pakietów MSBuild zależą od frameworku przez warunkowe `ItemGroup`.** (`[A12]`) Każdy projekt z `Microsoft.Build.Framework` i `Microsoft.NET.StringTools` (Core, Daemon, Tests) ma dwa `ItemGroup` z warunkiem `'$(TargetFramework)' == 'net10.0'` i `'$(TargetFramework)' == 'net11.0'`. Atrybuty `ExcludeAssets="runtime"` i `PrivateAssets="all"` zostają. Odrzucona opcja: wspólny plik `Directory.Build.props` lub `Directory.Packages.props` (zmiana struktury, poza zakresem według Scope Boundaries). Governs R2, R5.
- KTD3. **R6 spełnia domyślne zachowanie `Microsoft.Build.Locator`, bez zmiany kodu rejestracji.** (`[A13]`) `QueryVisualStudioInstances()` bez opcji pomija SDK nowsze niż środowisko uruchomieniowe (Sources). Wersja `net10.0` nie widzi więc .NET 11 SDK, a `OrderByDescending(i => i.Version)` w `src/DotnetAICraft/Program.cs` i `src/AICraftDaemon/Daemon/DaemonExecutable.cs` wybiera najnowsze pasujące SDK. Nowy test sprawdza tę regułę na obu frameworkach. Odrzucone opcje: `AllowAllRuntimeVersions = true` (wersja `net10.0` rejestruje MSBuild z .NET 11, którego nie może załadować), własny filtr w kodzie (powtarza logikę biblioteki). Governs R6.
- KTD4. **Repozytorium nie dostaje pliku `global.json`.** (`[A14]`) Testy ładują rozwiązania z `tests/fixtures/` przez `MSBuildLocator`, a lokalizator rozwiązuje SDK według `global.json` w katalogu roboczym. Plik z wersją 11.x sprawia, że testy `net10.0` nie znajdują pasującego SDK. Gdy zainstalowane są oba SDK, `dotnet` domyślnie wybiera najnowsze, więc build używa .NET 11 SDK bez pliku. Odrzucona opcja: `global.json` z `11.0.100` i `rollForward: latestMajor` (czytelniejszy błąd na .NET 10 SDK, ale psuje testy `net10.0`). Governs R12, R13.
- KTD5. **CI sprawdza strukturę paczki po kroku `Pack`.** (`[A15]`) Nowy krok w `.github/workflows/ci.yml` czyta listę plików z `.nupkg` i kończy job błędem, gdy brakuje któregoś z wpisów: `tools/net10.0/any/dotnet-aicraft.dll`, `tools/net10.0/any/aicraft-daemon.dll`, `tools/net11.0/any/dotnet-aicraft.dll`, `tools/net11.0/any/aicraft-daemon.dll`. Krok działa na każdym systemie z macierzy (`shell: bash`). Bez tego kroku paczka bez daemona dla jednego frameworku trafia do użytkowników, a nikt tego wcześniej nie widzi. Odrzucone opcje: test xunit (pakowanie jest po testach), tylko ręczne sprawdzenie (regresja przechodzi niezauważona). Governs R8, R12.
- KTD6. **CI ma jeden dodatkowy job z najstarszym pasmem .NET 10 SDK.** (`[A16]`) Job na `ubuntu-latest` instaluje `10.0.100` i `11.x` i uruchamia restore, build i test. Roslyn 5.12.0 dla `net10.0` wymaga `Microsoft.Build.Framework` >= 18.7.1, a narzędzie ładuje MSBuild z zainstalowanego SDK (`ExcludeAssets="runtime"`). Starsze pasma .NET 10 SDK mogą mieć starszy MSBuild. Job sprawdza, czy zdanie „Requires .NET 10 SDK or later” jest nadal prawdziwe. Gdy job nie przechodzi, implementacja nie zmienia `README.md` sama: pytanie o minimalne pasmo idzie do właściciela (Stop conditions). Odrzucone opcje: brak sprawdzenia (obietnica bez dowodu), niższa wersja Roslyn (sprzeczna z R1). Governs R12, R13.
- KTD7. **`System.CommandLine` 3.0.0: zmieniamy tylko kod, który się nie kompiluje.** (`[A17]`) Opcje, nazwy komend, aliasy, wartości domyślne i format `text`/`json` zostają (R11). Istniejące testy w `tests/DotnetAICraft.Tests/Commands/` są dowodem, na obu frameworkach. Gdy zmiana API wymusza inną widoczną składnię lub inny wynik, praca zatrzymuje się (Stop conditions). Governs R3, R11.

### High-Level Technical Design

Pakowanie po zmianie (KTD1). Zewnętrzny build tylko rozdziela pracę. Pliki daemona dodaje każdy wewnętrzny build dla swojego frameworku.

```mermaid
flowchart TB
  P[dotnet pack DotnetAICraft.csproj] --> O[zewnętrzny build: TargetFrameworks = net10.0;net11.0]
  O --> I10[wewnętrzny build net10.0]
  O --> I11[wewnętrzny build net11.0]
  I10 --> T10[PackTool + IncludeAicraftDaemonInPackage]
  I11 --> T11[PackTool + IncludeAicraftDaemonInPackage]
  T10 --> F10[TfmSpecificPackageFile: tools/net10.0/any/*]
  T11 --> F11[TfmSpecificPackageFile: tools/net11.0/any/*]
  F10 --> N[GenerateNuspec: jeden plik dotnet-aicraft.nupkg]
  F11 --> N
  N --> V[CI: sprawdzenie struktury paczki KTD5]
```

Który framework i które SDK działa (R6, R9, KTD3):

| Komputer użytkownika | Framework po `dotnet tool install` | SDK, które rejestruje narzędzie |
|---|---|---|
| tylko .NET 10 SDK | `net10.0` | najnowsze .NET 10 SDK |
| .NET 10 SDK i .NET 11 SDK | `net11.0` | najnowsze .NET 11 SDK |
| tylko .NET 11 SDK | `net11.0` | najnowsze .NET 11 SDK |
| `dotnet tool install` uruchomione przez .NET 10 SDK (np. `global.json` w katalogu), oba SDK zainstalowane | `net10.0` | najnowsze .NET 10 SDK (lokalizator pomija .NET 11) |

### Assumptions

- `dotnet tool install` wybiera katalog `tools/<tfm>` według wersji SDK, które uruchamia instalację. Dowód: instalacja z lokalnej paczki w U2 (bramka „Instalacja z paczki” w Verification Contract).
- `actions/setup-dotnet@v4` instaluje kilka wersji z listy wielowierszowej w `dotnet-version` (np. `10.x` i `11.x`) i może zainstalować dokładną wersję `10.0.100`.
- Dodatkowy job z KTD6 nie ma istotnego kosztu: repozytorium jest publiczne, a job działa tylko na Linux.
- Wersje z tabeli „Docelowe wersje” są nadal najnowsze na dzień implementacji. Sprawdzono ponownie 2026-12-04: bez zmian. Implementacja sprawdza je jeszcze raz.

### Sequencing

U1 jest pierwszy, bo U2 i U3 potrzebują dwóch frameworków w projektach `src/`. U4 i U6 nie zależą od innych. U5 jest ostatni, bo krok z KTD5 sprawdza wynik U2.

```mermaid
flowchart TB
  U1 --> U2
  U1 --> U3
  U2 --> U5
  U3 --> U5
  U4 --> U5
  U6
```

### Risks & Dependencies

| Ryzyko | Skutek | Działanie |
|---|---|---|
| Starsze pasmo .NET 10 SDK ma MSBuild starszy niż 18.7.1 | `net10.0` nie ładuje rozwiązań na tym SDK | KTD6 wykrywa. Decyzję o `README.md` podejmuje właściciel. |
| `System.CommandLine` 3.0.0 ma inne API niż preview.7 | błędy kompilacji lub inna składnia CLI | KTD7. Testy komend na obu frameworkach. |
| Wersja `net11.0` kompiluje się z MSBuild 18.12.2, a w runtime ładuje MSBuild z SDK | `MissingMethodException`, gdy kod używa nowego API | Kod używa tylko `Microsoft.Build.Locator` (sprawdzone: `using Microsoft.Build` jest tylko w `Program.cs` i `DaemonExecutable.cs`). Ryzyko niskie. |
| Testy na dwóch frameworkach i trzech systemach | dłuższy czas CI | Akceptowane. Brak zmiany zakresu testów. |
| Paczka ma dwa zestawy bibliotek Roslyn | paczka jest około dwa razy większa | Akceptowane (R8). Limit nuget.org (250 MB) jest daleko. |

### System-Wide Impact

- **Użytkownicy narzędzia:** instalacja bez zmian. Użytkownik z .NET 11 dostaje wersję `net11.0`.
- **Kontrybutorzy:** budowanie wymaga .NET 11 SDK. Testy `net10.0` wymagają też .NET 10 SDK, a nie tylko runtime: lokalizator w procesie `net10.0` pomija .NET 11 SDK (KTD3), a testy ładują rozwiązania z `tests/fixtures/` przez MSBuild. `CONTRIBUTING.md` to mówi (R13).
- **Daemon:** każdy katalog `tools/<tfm>/any/` ma własny daemon. `DaemonClient` szuka daemona w `AppContext.BaseDirectory`, więc narzędzie zawsze uruchamia daemon z tego samego frameworku. Protokół daemona nie zmienia się.
- **Publikacja:** `publish.yml` zmienia tylko instalowane SDK (R10). Krok z listą podatnych pakietów już obsługuje wiele frameworków (pętla po `frameworks`).

### Deferred to Implementation

- Dokładne zmiany kodu dla `System.CommandLine` 3.0.0 (KTD7). Znane po pierwszej kompilacji.
- Dokładny skrypt kroku z KTD5 (np. `unzip -l` albo `python3 -m zipfile -l`). Musi działać na Linux, macOS i Windows.

---

## Implementation Units

### U1. Pakiety i dwa frameworki w projektach `src/`

**Goal:** Projekty `src/` budują się dla `net10.0` i `net11.0` z wersjami z tabeli „Docelowe wersje”.

**Requirements:** R1, R2, R3, R4, R5, R7, R11.

**Dependencies:** brak.

**Files:**
- `src/DotnetAICraft.Core/DotnetAICraft.Core.csproj`
- `src/AICraftDaemon/AICraftDaemon.csproj`
- `src/DotnetAICraft/DotnetAICraft.csproj`
- pliki `.cs` w `src/`, które nie kompilują się z `System.CommandLine` 3.0.0 (znane po kompilacji)

**Approach:**
1. W każdym projekcie zmień `TargetFramework` na `TargetFrameworks` z wartością `net10.0;net11.0`.
2. Podnieś Roslyn do 5.12.0 i `System.CommandLine` do 3.0.0 we wszystkich trzech projektach.
3. W Core i Daemon zastąp referencje `Microsoft.Build.Framework` i `Microsoft.NET.StringTools` dwoma warunkowymi `ItemGroup` (KTD2).
4. W `DotnetAICraft.csproj` podnieś `Microsoft.SourceLink.GitHub` do 11.0.100.
5. Napraw błędy kompilacji z `System.CommandLine` 3.0.0 bez zmiany składni CLI (KTD7).

**Patterns to follow:** commit `c15b195` (ten sam zestaw plików przy poprzednim podniesieniu wersji).

**Test scenarios:**
- Istniejące testy w `tests/DotnetAICraft.Tests/Commands/` (np. `FormatOptionTests`, `DaemonTimeoutOptionTests`, `RefsCommandTests`) przechodzą bez zmian asercji na `net10.0` i na `net11.0`. Covers R11.
- Nieznana wartość `--format` (np. `xml`) daje ten sam błąd parsera co przed zmianą (`FormatOptionTests`). Covers R11.

**Verification:** Restore i build rozwiązania kończą się bez błędów i bez ostrzeżeń NuGet o obniżeniu wersji (NU1605) dla obu frameworków. Katalogi `bin/Release/net10.0/` i `bin/Release/net11.0/` istnieją dla Core, Daemon i CLI.

### U2. Pakowanie daemona dla obu frameworków

**Goal:** Jedna paczka `dotnet-aicraft` ma narzędzie i daemon dla każdego frameworku.

**Requirements:** R8, R9.

**Dependencies:** U1.

**Files:**
- `src/DotnetAICraft/DotnetAICraft.csproj`

**Approach:**
1. Zarejestruj `IncludeAicraftDaemonInPackage` w `TargetsForTfmSpecificContentInPackage` zamiast `BeforeTargets="GenerateNuspec"` (KTD1).
2. Dodaj warunek `'$(TargetFramework)' != ''` do `CopyAicraftDaemonToOutput` i `CopyAicraftDaemonToPublish`.
3. Zostaw `ProjectReference` do daemona z `ReferenceOutputAssembly="false"`. NuGet wybiera pasujący framework daemona dla każdego wewnętrznego buildu.

**Execution note:** To jest zmiana pakowania. Dowodem jest lista plików w `.nupkg` i instalacja narzędzia z paczki, a nie test jednostkowy.

**Test scenarios:**
- Test expectation: none -- zmiana MSBuild bez logiki C#. Dowodem jest krok z KTD5 w U5 i ręczna instalacja z lokalnej paczki (Verification Contract).

**Verification:** `.nupkg` ma cztery wpisy z KTD5 oraz pliki `*.runtimeconfig.json` i `*.deps.json` daemona w obu katalogach. Nie ma wpisu `tools//any/`. Instalacja z lokalnego źródła i komenda `dotnet aicraft --help` działają.

### U3. Projekt testów na dwóch frameworkach i test rejestracji SDK

**Goal:** Testy działają na `net10.0` i `net11.0`, a nowy test sprawdza regułę wyboru SDK.

**Requirements:** R4, R5, R6, R12.

**Dependencies:** U1.

**Files:**
- `tests/DotnetAICraft.Tests/DotnetAICraft.Tests.csproj`
- `tests/DotnetAICraft.Tests/Roslyn/MsBuildRegistrationTests.cs` (nowy)

**Approach:**
1. Zmień `TargetFramework` na `TargetFrameworks` z wartością `net10.0;net11.0`.
2. Podnieś `Microsoft.NET.Test.Sdk` do 18.12.0, `xunit.runner.visualstudio` do 4.0.2 i Roslyn do 5.12.0. `xunit` zostaje 2.9.3.
3. Pakiety MSBuild przez warunkowe `ItemGroup` (KTD2).
4. Target `CopyAicraftDaemonArtifacts` dostaje warunek `'$(TargetFramework)' != ''`.
5. Dodaj test z KTD3.

**Patterns to follow:** rejestracja MSBuild w `tests/DotnetAICraft.Tests/Roslyn/WorkspaceLoaderTests.cs`.

**Test scenarios:**
- `QueryVisualStudioInstances()` bez opcji: każda zwrócona instancja ma `Version.Major` mniejsze lub równe `Environment.Version.Major`. Na `net10.0` z oboma SDK lista nie ma .NET 11 SDK. Covers R6.
- Instancja wybrana tak jak w `Program.cs` (najwyższa `Version`) ma `Version.Major` mniejsze lub równe `Environment.Version.Major` i jest najwyższą wersją z listy. Covers R6.
- Lista z `QueryVisualStudioInstances()` nie jest pusta na runnerze CI (oba SDK zainstalowane). Covers R12.

Ten test sprawdza regułę lokalizatora w procesie testów. Nie sprawdza zainstalowanego narzędzia z paczki. To robi U5.

**Verification:** Wynik testów pokazuje przebiegi dla `net10.0` i `net11.0`, a wszystkie testy przechodzą na obu.

### U4. Narzędzie CycloneDX w manifeście

**Goal:** Manifest narzędzi ma CycloneDX 6.3.2.

**Requirements:** R1.

**Dependencies:** brak.

**Files:**
- `.config/dotnet-tools.json`

**Approach:** Zmień `version` z 6.2.0 na 6.3.2. Komenda `dotnet-CycloneDX` i `rollForward: false` zostają (paczka 6.3.2 ma `tools/net10.0`, Sources).

**Test scenarios:**
- Test expectation: none -- zmiana wersji narzędzia. Dowodem jest krok SBOM w `publish.yml`.

**Verification:** `dotnet tool restore` instaluje 6.3.2. Komenda SBOM z `publish.yml` tworzy `bom.cdx.json` z komponentami obu frameworków.

### U5. Workflow CI i publikacji

**Goal:** CI i publikacja instalują oba SDK, testują oba frameworki i sprawdzają paczkę.

**Requirements:** R10, R12.

**Dependencies:** U2, U3, U4.

**Files:**
- `.github/workflows/ci.yml`
- `.github/workflows/publish.yml`

**Approach:**
1. W obu plikach `dotnet-version` ma dwie wersje: `10.x` i `11.x`.
2. W `ci.yml` dodaj krok sprawdzenia struktury paczki po `Pack` (KTD5).
3. W `ci.yml` dodaj job z najstarszym pasmem .NET 10 SDK (KTD6).
4. W `publish.yml` nic innego się nie zmienia: cel nuget.org, Trusted Publishing, `NUGET_USER`, SBOM (R10).
5. Wersje akcji zostają (Scope Boundaries).

**Patterns to follow:** istniejąca macierz `os` w `ci.yml`.

**Test scenarios:**
- Test expectation: none -- konfiguracja CI. Dowodem jest zielony przebieg CI na pull requeście dla trzech systemów i joba z KTD6.

**Verification:** CI na pull requeście przechodzi na Linux, macOS i Windows. Log kroku `Test` pokazuje oba frameworki. Krok z KTD5 przechodzi. Job z KTD6 przechodzi albo jego błąd jest w pytaniu do właściciela.

### U6. Dokumentacja

**Goal:** Dokumentacja opisuje wsparcie .NET 10 i .NET 11 oraz wymagania budowania.

**Requirements:** R13, R14.

**Dependencies:** brak.

**Files:**
- `README.md`
- `CONTRIBUTING.md`
- `CHANGELOG.md`

**Approach:**
1. `README.md`: zdanie „Requires .NET 10 SDK or later” zostaje. Dodaj, że paczka ma wersje dla .NET 10 i .NET 11, a `dotnet tool install` wybiera wersję sam.
2. `CONTRIBUTING.md`: w „Building from source” dodaj, że budowanie wymaga .NET 11 SDK, a testy `net10.0` wymagają też .NET 10 SDK (tak jak w CI: oba SDK).
3. `CHANGELOG.md`, sekcja `[Unreleased]`: „Added” dla `net11.0`, „Changed” dla podniesienia wersji pakietów (z `System.CommandLine` 3.0.0 stabilną) i wymagania .NET 11 SDK do budowania.

**Test scenarios:**
- Test expectation: none -- tylko dokumentacja.

**Verification:** Teksty są zgodne z R13 i R14. `README.md` nie obiecuje minimalnego pasma SDK, którego job z KTD6 nie potwierdził.

---

## Verification Contract

Środowisko planowania nie ma `dotnet`. Implementacja uruchamia poniższe komendy lokalnie, gdy `dotnet` jest dostępny. W przeciwnym razie dowodem jest CI na pull requeście.

| Bramka | Komenda lub dowód | Units |
|---|---|---|
| Restore i build | `dotnet restore dotnet-aicraft.sln` i `dotnet build dotnet-aicraft.sln -c Release --no-restore` | U1, U2, U3 |
| Testy na obu frameworkach | `dotnet test dotnet-aicraft.sln -c Release --no-build` (log pokazuje `net10.0` i `net11.0`) | U1, U3 |
| Paczka | `dotnet pack src/DotnetAICraft/DotnetAICraft.csproj -c Release --no-build --output ./nupkg` i krok z KTD5 | U2, U5 |
| Instalacja z paczki | `dotnet tool install -g --add-source ./nupkg dotnet-aicraft`, potem `dotnet aicraft --help` i jedna komenda na `tests/fixtures/` | U2 |
| Podatne pakiety | `dotnet list dotnet-aicraft.sln package --vulnerable --include-transitive` bez wyników | U1, U3 |
| SBOM | `dotnet tool restore` i komenda CycloneDX z `publish.yml` | U4 |
| CI | zielony `ci.yml` na pull requeście: trzy systemy i job z KTD6 | U5 |

---

## Definition of Done

- R1–R14 są spełnione, a każdy unit spełnia swoje pole Verification.
- CI na pull requeście jest zielone. Albo job z KTD6 ma błąd, a pytanie o minimalne pasmo SDK jest w otwartym wątku pull requestu.
- Paczka ma cztery wpisy z KTD5.
- Żaden test nie ma zmienionej asercji z powodu `System.CommandLine` 3.0.0 bez wpisu w pull requeście z przyczyną.
- Diff nie ma kodu z porzuconych prób, zakomentowanych referencji pakietów ani plików tymczasowych.
