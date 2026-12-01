using ISP_IPR_2.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;
using MauiApplication = Microsoft.Maui.Controls.Application;

namespace ISP_IPR_2.App;

public partial class App : MauiApplication
{
	public App()
	{
		InitializeComponent();
	}

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new NavigationPage(new MainPage()));
    }

    protected override async void OnStart()
    {
        base.OnStart();
        using var scope = IPlatformApplication.Current!.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await SeedData.InitializeAsync(context);
    }
}