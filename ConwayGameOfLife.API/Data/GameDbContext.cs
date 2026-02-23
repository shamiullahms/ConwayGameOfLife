using ConwayGameOfLife.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ConwayGameOfLife.API.Data;

public class GameDbContext : DbContext
{
    public GameDbContext(DbContextOptions<GameDbContext> options) : base(options) { }

    public DbSet<BoardEntity> Boards => Set<BoardEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BoardEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.StateJson).IsRequired();
        });
    }
}
