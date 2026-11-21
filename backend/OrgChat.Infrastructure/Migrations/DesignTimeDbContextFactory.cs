using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using OrgChat.Infrastructure.Data;

namespace OrgChat.Infrastructure.Migrations;

/// <summary>
/// Factory utilisée par les outils EF Core (dotnet ef). Le provider par défaut est
/// PostgreSQL (migrations/snapshot de référence). Définir ORGCHAT_DESIGN_PROVIDER=sqlite
/// pour évaluer le modèle SQLite. Aucun identifiant réel n'est intégré : la chaîne
/// de connexion peut être fournie via ORGCHAT_DESIGN_CONNECTION.
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var provider = Environment.GetEnvironmentVariable("ORGCHAT_DESIGN_PROVIDER") ?? "npgsql";
        var connection = Environment.GetEnvironmentVariable("ORGCHAT_DESIGN_CONNECTION");

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        if (provider.Equals("sqlite", StringComparison.OrdinalIgnoreCase))
        {
            optionsBuilder.UseSqlite(connection ?? "Data Source=OrgChat.db");
        }
        else
        {
            optionsBuilder.UseNpgsql(connection ??
                "Host=localhost;Port=5432;Database=orgchat;Username=orgchat");
        }

        return new AppDbContext(optionsBuilder.Options);
    }
}
