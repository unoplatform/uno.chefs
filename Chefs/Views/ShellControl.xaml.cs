namespace Chefs.Views;

public sealed partial class ShellControl : UserControl, IContentControlProvider
{
	public ExtendedSplashScreen SplashScreen => Splash;
	public ShellControl()
	{
		this.InitializeComponent();

	}

	public ContentControl ContentControl => Splash;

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
