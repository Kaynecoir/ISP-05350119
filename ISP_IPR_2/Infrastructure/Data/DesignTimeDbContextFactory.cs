using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ISP_IPR_2.Infrastructure.Data;

// Нужна только для dotnet ef migrations add — приложение её не использует
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseSqlite("Data Source=isp_ipr2.db");
        return new AppDbContext(optionsBuilder.Options);
    }
}