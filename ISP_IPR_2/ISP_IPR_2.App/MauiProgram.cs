using ISP_IPR_2.Application.Interfaces;
using ISP_IPR_2.Infrastructure.Data;
using ISP_IPR_2.Infrastructure.Data.Repositories;
using ISP_IPR_2.Application.Authors.Queries; // Нужно для получения Assembly
using ISP_IPR_2.App.ViewModels; // Добавь этот using
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ISP_IPR_2.App;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>()
               .ConfigureFonts(fonts => { /* ... */ });

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "isp_ipr2.db");
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite($"Data Source={dbPath}"));

        builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
        builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        builder.Services.AddMediatR(cfg =>
       cfg.RegisterServicesFromAssembly(typeof(GetAuthorsListQuery).Assembly));
        builder.Services.AddTransient<AuthorListViewModel>();
        builder.Services.AddTransient<AuthorDetailViewModel>();
        builder.Services.AddTransient<BookEditViewModel>();
        builder.Services.AddTransient<AuthorEditViewModel>();
        builder.Services.AddTransient<AuthorDetailPage>();
        builder.Services.AddTransient<BookEditPage>();
        builder.Services.AddTransient<AuthorEditPage>();


#if DEBUG
        builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
