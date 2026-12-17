---
uid: Uno.Recipes.AppIcons
---

# App Icons and Splash Screen

## Problem

App icon requirements can vary between platforms, and it can be time-consuming to create and manage all the different sizes and formats.

## Solution

The Uno Resizetizer tool can generate all the required app icons and splash screens for you from a single asset each.

### Retaining image file names

When you create a new Uno Platform application, an **Icons** folder is automatically generated under the **Assets** directory. This folder contains two files named `icon.svg` and `icon_foreground.svg`. You can replace the images while retaining the file names and Uno Resisetizer will handle the rest.

### Using custom image file names

In Chefs, we use the Uno Platform SDK properties relating to `UnoIcon` and `UnoSplashScreen` to define our own file names for both the icon and splash screen when the current build is from the canary branch:

Given the following `.svg` files:

- [`icon_foreground_canary.svg`](https://github.com/unoplatform/uno.chefs/blob/19ace5c583ef4ef55f019589dd1eb07e43000de9/src/Chefs/Assets/Icons/icon_foreground_canary.svg)
- [`splash_screen_canary.svg`](https://github.com/unoplatform/uno.chefs/blob/19ace5c583ef4ef55f019589dd1eb07e43000de9/src/Chefs/Assets/Splash/splash_screen_canary.svg)

And in the project properties file:

```xml
<PropertyGroup>
    <UnoSplashScreenBackgroundColor Condition="'$(IsBrowserWasm)'=='true'">#F5F8FD</UnoSplashScreenBackgroundColor>
    <UnoSplashScreenBackgroundColor Condition="'$(IsBrowserWasm)'!='true'">#313033</UnoSplashScreenBackgroundColor>
    <UnoSplashScreenDarkBackgroundColor>#313033</UnoSplashScreenDarkBackgroundColor>
    <UnoSplashScreenAccentColor>#ED3F64</UnoSplashScreenAccentColor>
    <UnoSplashScreenDarkAccentColor>#FFA3B6</UnoSplashScreenDarkAccentColor>
    <UnoIconForegroundScale>0.5</UnoIconForegroundScale>
    <UnoSplashScreenBaseSize>350,300</UnoSplashScreenBaseSize>
    <UnoIconForegroundFile>Assets/Icons/icon_foreground_canary.svg</UnoIconForegroundFile>
    <UnoSplashScreenFile>Assets/Splash/splash_screen_canary.svg</UnoSplashScreenFile>
</PropertyGroup>
```

For more information on the different `UnoIcon` and `UnoSplashScreen` properties you can refer to the [documentation](xref:Uno.Resizetizer.GettingStarted#unoicon).

### Following the light and dark theme

Since Uno Platform 7, the splash screen can follow the system theme on WebAssembly. `UnoSplashScreenBackgroundColor` is used in the light theme, and `UnoSplashScreenDarkBackgroundColor` replaces it in the dark theme. The Chefs logo reads well on both, so the same image is used; a theme-specific image can be set with `UnoSplashScreenDarkFile`. `UnoSplashScreenAccentColor` and `UnoSplashScreenDarkAccentColor` color the loading progress bar.

> [!IMPORTANT]
> The other targets don't have a theme-aware splash screen yet: they ignore the `Dark` properties and always use `UnoSplashScreenBackgroundColor`. Chefs therefore sets the light background only on WebAssembly, and keeps its dark `#313033` background everywhere else, so dark-theme users don't see a light flash before the dark app.

> [!NOTE]
> `UnoSplashScreenColor` was removed in Uno Platform 7.0. Use `UnoSplashScreenBackgroundColor` instead.

#### App Icon

iOS|Android|Windows|WASM (PWA Icon)
-|-|-|-
![iOS Icon](../assets/ios-icon.png)|![Android Icon](../assets/android-icon.png)|![Windows Icon](../assets/windows-icon.png)|![WASM Icon](../assets/wasm-icon.png)

#### Splash screen

iOS|Android
-|-
![iOS Splash ScreeniOS Splash Screen](../assets/ios-splash.png)|![Android Splash Screen](../assets/android-splash.png)

#### Desktop

Windows|WASM
-|-
![Windows Splash Screen](../assets/windows-splash.png)|![WASM Splash Screen](../assets/wasm-splash.png)

## Source Code

- [`Chefs.csproj`](https://github.com/unoplatform/uno.chefs/blob/99d4d0ad32f83805e0ca86cac33f42fecd993d9d/Chefs/Chefs.csproj)

## Documentation

- [Uno Resizetizer documentation](xref:Uno.Resizetizer.GettingStarted)
