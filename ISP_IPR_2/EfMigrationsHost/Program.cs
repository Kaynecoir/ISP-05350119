using ISP_IPR_2.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

// Этот код нужен ТОЛЬКО для dotnet ef, приложение его не использует
var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
// Путь к БД для этапа разработки (будет создан в папке EfMigrationsHost)
optionsBuilder.UseSqlite("Data Source=isp_ipr2_dev.db");

// Создаём контекст, чтобы инструменты EF его "увидели"
using var context = new AppDbContext(optionsBuilder.Options);
Console.WriteLine("DbContext успешно создан для миграций.");