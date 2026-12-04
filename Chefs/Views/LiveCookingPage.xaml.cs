using Windows.Media.Core;

namespace Chefs.Views;

public sealed partial class LiveCookingPage : Page
{
	public LiveCookingPage()
	{
		this.InitializeComponent();

		// Draw the check mark once each time the completion view appears (AutoPlay would loop it).
		CompletedView.RegisterPropertyChangedCallback(VisibilityProperty, (_, _) =>
		{
			if (CompletedView.Visibility == Visibility.Visible)
			{
				_ = CompletedAnimation.PlayAsync(fromProgress: 0, toProgress: 1, looped: false);
			}
		});
	}
}
