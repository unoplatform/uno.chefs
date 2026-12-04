---
uid: Uno.Recipes.TitleBar
---

# Custom Title Bar on Desktop

## Problem

On desktop, the system title bar sits above the app as a separate strip that doesn't follow the app's theme or show its branding.

## Solution

Since Uno Platform 7, the WinUI `TitleBar` control works on Uno Platform targets. Chefs places one at the top of its shell and extends the app's content into the window's title bar area, on the platforms that allow it: Desktop on Windows and macOS, and WinAppSDK.

### 1. Add the `TitleBar` to the shell

The title bar starts collapsed, so it takes no space where the platform keeps its own title bar (WebAssembly, Android, iOS):

```xml
<Grid>
    <Grid.RowDefinitions>
        <RowDefinition Height="Auto" />
        <RowDefinition Height="*" />
    </Grid.RowDefinitions>

    <TitleBar x:Name="AppTitleBar"
              Title="Chefs"
              Background="{ThemeResource SurfaceBrush}"
              Visibility="Collapsed">
        <TitleBar.IconSource>
            <BitmapIconSource UriSource="ms-appx:///Assets/Icons/chefs_mark.png"
                              ShowAsMonochrome="False" />
        </TitleBar.IconSource>
    </TitleBar>

    <utu:ExtendedSplashScreen x:Name="Splash"
                              Grid.Row="1" />
</Grid>
```

### 2. Extend into the title bar where it's supported

`AppWindowTitleBar.IsCustomizationSupported()` tells whether the current platform lets the app draw its own title bar:

```csharp
public void ConfigureTitleBar(Window window)
{
    if (!AppWindowTitleBar.IsCustomizationSupported())
    {
        return;
    }

    AppTitleBar.Visibility = Visibility.Visible;
    window.ExtendsContentIntoTitleBar = true;
    window.SetTitleBar(AppTitleBar);

    UpdateCaptionButtonColors(window.AppWindow.TitleBar);
    ActualThemeChanged += (_, _) => UpdateCaptionButtonColors(window.AppWindow.TitleBar);
}
```

`App.OnLaunched` calls it once the shell is created:

```csharp
Shell = MainWindow.Content as ShellControl;
Shell?.ConfigureTitleBar(MainWindow);
```

### 3. Color the caption buttons from the app's theme

The minimize, maximize and close buttons are colored through `AppWindowTitleBar`. Chefs sets them from the theme the app is showing, and again whenever it changes:

```csharp
private void UpdateCaptionButtonColors(AppWindowTitleBar titleBar)
{
    var isDark = ActualTheme == ElementTheme.Dark;
    titleBar.ButtonForegroundColor = isDark ? Colors.White : Colors.Black;
    titleBar.ButtonHoverForegroundColor = isDark ? Colors.White : Colors.Black;
    titleBar.ButtonHoverBackgroundColor = isDark ? Color.FromArgb(0x1A, 0xFF, 0xFF, 0xFF) : Color.FromArgb(0x1A, 0x00, 0x00, 0x00);
    titleBar.ButtonInactiveForegroundColor = isDark ? Color.FromArgb(0x99, 0xFF, 0xFF, 0xFF) : Color.FromArgb(0x99, 0x00, 0x00, 0x00);
}
```

> [!IMPORTANT]
> On Desktop, Uno draws the caption buttons with `FontIcon`s that use the symbol font. An implicit `FontIcon` style that sets another `FontFamily` (for example an icon font of your own) also applies to them, and the buttons then show the wrong glyphs. Give your icon styles a key and apply them explicitly instead.

## Source Code

- [Shell Control (TitleBar)](https://github.com/unoplatform/uno.chefs/blob/99d4d0ad32f83805e0ca86cac33f42fecd993d9d/Chefs/Views/ShellControl.xaml)
- [Shell Control code-behind (ConfigureTitleBar)](https://github.com/unoplatform/uno.chefs/blob/99d4d0ad32f83805e0ca86cac33f42fecd993d9d/Chefs/Views/ShellControl.xaml.cs)
- [App.xaml.cs (calling ConfigureTitleBar)](https://github.com/unoplatform/uno.chefs/blob/99d4d0ad32f83805e0ca86cac33f42fecd993d9d/Chefs/App.xaml.cs)

## Documentation

- [Customizing the window border and title bar](xref:Uno.Features.WinUIWindow)
- [TitleBar (WinUI)](https://learn.microsoft.com/windows/apps/design/controls/title-bar)
