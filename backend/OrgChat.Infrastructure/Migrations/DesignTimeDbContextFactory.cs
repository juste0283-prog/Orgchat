using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using OrgChat.Infrastructure.Data;

namespace OrgChat.Infrastructure.Migrations;

/// <summary>
/// Factory utilisé par les outils EF Core (dotnet ef) pour construire le DbContext
/// avec le provider PostgreSQL lors de la génération/applications des migrations.
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=orgchat;Username=postgres;Password=postgres");
        return new AppDbContext(optionsBuilder.Options);
    }
}
