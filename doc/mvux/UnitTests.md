---
uid: Uno.Recipes.MvuxUnitTests
---

# Unit Testing MVUX Models

> **UnoFeatures:** `MVUX` (add to `<UnoFeatures>` in your `.csproj`).

## Problem

Model logic, such as which filters are active or what Reset clears, is only checked by clicking through the app. A single-project app targets platforms like Android and WebAssembly, which a regular test project can't reference.

## Solution

`Chefs.Tests` is an NUnit project that tests the MVUX models directly, on a platform-neutral target of the app.

### 1. Give the app a platform-neutral target

As in the Uno Platform templates with unit tests, `Chefs.csproj` lists `net10.0` next to its platform targets. A test project targeting `net10.0` can then reference the app:

```xml
<TargetFrameworks>
    net10.0-android;
    net10.0-ios;
    net10.0-windows10.0.19041;
    net10.0-desktop;
    net10.0-browserwasm;
    net10.0;
</TargetFrameworks>
```

That target never runs as an app, so Chefs skips the start-up code that loads the native text-shaping library, which it doesn't ship:

```xml
<PropertyGroup Condition="'$(TargetFramework)' == 'net10.0'">
    <SkipIcuDataInitializerGenerator>true</SkipIcuDataInitializerGenerator>
</PropertyGroup>
<ItemGroup Condition="'$(TargetFramework)' == 'net10.0'">
    <CompilerVisibleProperty Include="SkipIcuDataInitializerGenerator" />
</ItemGroup>
```

### 2. Reference the app from the test project

```xml
<Project Sdk="Microsoft.NET.Sdk">
    <PropertyGroup>
        <TargetFramework>net10.0</TargetFramework>
        <IsTestProject>true</IsTestProject>
    </PropertyGroup>
    <ItemGroup>
        <ProjectReference Include="..\Chefs\Chefs.csproj" />
    </ItemGroup>
</Project>
```

Run the tests with `TargetFrameworkOverride` so that only the app's `net10.0` target is restored and built, and no mobile workloads are needed:

```bash
dotnet test Chefs.Tests/Chefs.Tests.csproj -p:TargetFrameworkOverride=net10.0
```

### 3. Test the model

Create the model, change its states, and `await` its feeds to read their current value. Dependencies the tested members don't use can be left out:

```csharp
[Test]
public async Task When_ResetFilters_Then_FilterCleared()
{
    var model = new SearchModel(
        new SearchFilter(Difficulty: Difficulty.Beginner, Serves: 2),
        navigator: null!,
        recipeService: null!,
        messenger: new WeakReferenceMessenger());

    await model.ResetFilters();

    Assert.That(await model.Filter, Is.EqualTo(new SearchFilter()));
    Assert.That(await model.HasFilter, Is.False);
}
```

> [!NOTE]
> Test the model (`SearchModel`), not the generated view-model (`SearchViewModel`): the view-model looks for a UI dispatcher when it is created, which the platform-neutral target doesn't have. The same applies to the view-model mocks that `Uno.HotTesting.Reactive` generates, which are meant for previews and UI tests in the running app.

> [!WARNING]
> The `net10.0` target compiles against the *reference* assemblies of Uno and its WinRT APIs, which is what the `UNOB0025` build warning reports. Keep the tested code to plain .NET and MVUX: a test that reaches a WinUI, WinRT or other Uno API throws at runtime.

If you build Chefs through `crosstargeting_override.props`, keep its `net10.0` line, or `Chefs.Tests` can't restore as part of `Chefs.sln`.

## Source Code

- [Chefs.Tests](https://github.com/unoplatform/uno.chefs/tree/99d4d0ad32f83805e0ca86cac33f42fecd993d9d/Chefs.Tests)
- [Chefs.csproj (net10.0 target)](https://github.com/unoplatform/uno.chefs/blob/99d4d0ad32f83805e0ca86cac33f42fecd993d9d/Chefs/Chefs.csproj)

## Documentation

- [MVUX Overview](xref:Uno.Extensions.Mvux.Overview)
