---
uid: Uno.Recipes.Lottie
---

# Playing a Lottie Animation

## Problem

A static image doesn't celebrate much when the user finishes a recipe. Hand-coding an equivalent animation with storyboards would be long and hard to tweak.

## Solution

`AnimatedVisualPlayer` plays [Lottie](https://airbnb.io/lottie/) animations. On Uno Platform targets, `LottieVisualSource` is built in and rendered by Skottie, part of the Skia renderer. Chefs plays a short check-mark animation when the last step of a recipe is done.

### 1. Add the animation

The animation is a JSON file in the app's assets, `Assets/Animations/completed.json`. Files under `Assets` are included as content by default, so no project change is needed for it.

### 2. Reference the Lottie package on Windows

On WinAppSDK, `LottieVisualSource` comes from the Community Toolkit, so the Windows target framework references it:

```xml
<ItemGroup Condition="$(TargetFramework.Contains('windows10'))">
    <PackageReference Include="CommunityToolkit.WinUI.Lottie" />
</ItemGroup>
```

### 3. Show it with `AnimatedVisualPlayer`

```xml
xmlns:muxc="using:Microsoft.UI.Xaml.Controls"
xmlns:lottie="using:CommunityToolkit.WinUI.Lottie"
```

```xml
<muxc:AnimatedVisualPlayer x:Name="CompletedAnimation"
                           AutomationProperties.Name="Completed"
                           AutoPlay="False"
                           Width="72"
                           Height="72">
    <lottie:LottieVisualSource UriSource="ms-appx:///Assets/Animations/completed.json" />
    <muxc:AnimatedVisualPlayer.FallbackContent>
        <DataTemplate>
            <Viewbox>
                <SymbolIcon Foreground="{ThemeResource PrimaryBrush}"
                            Symbol="Accept" />
            </Viewbox>
        </DataTemplate>
    </muxc:AnimatedVisualPlayer.FallbackContent>
</muxc:AnimatedVisualPlayer>
```

`FallbackContent` is shown instead if the animation can't be loaded or no Lottie renderer is available, so the user never sees an empty space.

### 4. Play it once, each time the view appears

`AutoPlay` loops the animation, so Chefs plays it once from code whenever the completion view becomes visible:

```csharp
CompletedView.RegisterPropertyChangedCallback(VisibilityProperty, (_, _) =>
{
    if (CompletedView.Visibility == Visibility.Visible)
    {
        _ = CompletedAnimation.PlayAsync(fromProgress: 0, toProgress: 1, looped: false);
    }
});
```

### 5. Register the renderer on iOS

iOS is AOT-compiled, so the host can't discover the Skottie renderer by itself. Register it explicitly:

```csharp
var host = UnoPlatformHostBuilder.Create()
    .App(() => new App())
    .UseAppleUIKit()
    .LottieRenderer(Uno.UI.Composition.Skia.SkiaBackend.CreateLottieRenderer())
    .Build();
```

## Source Code

- [Live Cooking Page (AnimatedVisualPlayer)](https://github.com/unoplatform/uno.chefs/blob/99d4d0ad32f83805e0ca86cac33f42fecd993d9d/Chefs/Views/LiveCookingPage.xaml)
- [Live Cooking Page code-behind (playing the animation)](https://github.com/unoplatform/uno.chefs/blob/99d4d0ad32f83805e0ca86cac33f42fecd993d9d/Chefs/Views/LiveCookingPage.xaml.cs)
- [completed.json](https://github.com/unoplatform/uno.chefs/blob/99d4d0ad32f83805e0ca86cac33f42fecd993d9d/Chefs/Assets/Animations/completed.json)
- [iOS entry point (Lottie renderer)](https://github.com/unoplatform/uno.chefs/blob/99d4d0ad32f83805e0ca86cac33f42fecd993d9d/Chefs/Platforms/iOS/Main.iOS.cs)

## Documentation

- [Lottie for Uno Platform](xref:Uno.Features.Lottie)
