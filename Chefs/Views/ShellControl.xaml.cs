using Microsoft.UI;
using Microsoft.UI.Windowing;
using Windows.UI;

namespace Chefs.Views;

public sealed partial class ShellControl : UserControl, IContentControlProvider
{
	public ExtendedSplashScreen SplashScreen => Splash;
	public ShellControl()
	{
		this.InitializeComponent();

	}

	public ContentControl ContentControl => Splash;

	/// <summary>
	/// Extends the app into the window's title bar and uses <see cref="AppTitleBar"/> as the title bar,
	/// on platforms that allow it (Desktop on Windows and macOS, WinAppSDK). Elsewhere the title bar stays hidden.
	/// </summary>
	public void ConfigureTitleBar(Window window)
	{
		if (!AppWindowTitleBar.IsCustomizationSupported())
		{
			return;
		}

		AppTitleBar.Visibility = Visibility.Visible;
		window.ExtendsContentIntoTitleBar = true;
		window.SetTitleBar(AppTitleBar);

		// The minimize, maximize and close buttons don't follow the app's theme on their own,
		// so color them from the theme the app is actually showing, and again when it changes.
		UpdateCaptionButtonColors(window.AppWindow.TitleBar);
		ActualThemeChanged += (_, _) => UpdateCaptionButtonColors(window.AppWindow.TitleBar);
	}

	private void UpdateCaptionButtonColors(AppWindowTitleBar titleBar)
	{
		var isDark = ActualTheme == ElementTheme.Dark;
		titleBar.ButtonForegroundColor = isDark ? Colors.White : Colors.Black;
		titleBar.ButtonHoverForegroundColor = isDark ? Colors.White : Colors.Black;
		titleBar.ButtonHoverBackgroundColor = isDark ? Color.FromArgb(0x1A, 0xFF, 0xFF, 0xFF) : Color.FromArgb(0x1A, 0x00, 0x00, 0x00);
		titleBar.ButtonInactiveForegroundColor = isDark ? Color.FromArgb(0x99, 0xFF, 0xFF, 0xFF) : Color.FromArgb(0x99, 0x00, 0x00, 0x00);
	}

	// Uno 7 no longer ships Uno.UI.Extensions.FindFirstDescendant to the WinAppSDK head
	// (Uno.UI.Toolkit.dll became Uno.UI.Extras.dll), so walk the tree ourselves.
	public Frame? RootFrame => FindFirstDescendant<Frame>(Splash);

	private static T? FindFirstDescendant<T>(DependencyObject root) where T : DependencyObject
	{
		var count = VisualTreeHelper.GetChildrenCount(root);
		for (var i = 0; i < count; i++)
		{
			var child = VisualTreeHelper.GetChild(root, i);
			if (child is T match)
			{
				return match;
			}
			if (FindFirstDescendant<T>(child) is { } nested)
			{
				return nested;
			}
		}
		return null;
	}
}
