using IdentityProvider.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace IdentityProvider.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<BootstrapState> BootstrapStates => Set<BootstrapState>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<BootstrapState>(entity =>
        {
            entity.HasKey(state => state.Key);
            entity.Property(state => state.Key).HasMaxLength(100);
            entity.Property(state => state.CompletedAt).HasColumnType("timestamp with time zone");
        });
    }
}

public sealed class BootstrapState
{
    public string Key { get; set; } = string.Empty;
    public bool Completed { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
}
