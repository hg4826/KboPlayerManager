using Microsoft.EntityFrameworkCore;

namespace KboPlayerManager;

public class PlayerDb : DbContext {
    public DbSet<Player> Players { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {
        optionsBuilder.UseSqlite(DatabaseFile.ConnectionString);
    }
}
