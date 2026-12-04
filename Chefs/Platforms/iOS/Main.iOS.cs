using UIKit;
using Uno.UI.Hosting;

namespace Chefs.iOS;

public class EntryPoint
{
	// This is the main entry point of the application.
	public static void Main(string[] args)
	{
		App.InitializeLogging();
		var host = UnoPlatformHostBuilder.Create()
			.App(() => new App())
			.UseAppleUIKit()
			// iOS is AOT-compiled, so the host can't discover the Skottie Lottie renderer on its own.
			.LottieRenderer(Uno.UI.Composition.Skia.SkiaBackend.CreateLottieRenderer())
			.Build();

		host.Run();
	}
}
