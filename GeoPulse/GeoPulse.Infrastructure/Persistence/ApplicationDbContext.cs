using GeoPulse.Application.Common.Interfaces;
using GeoPulse.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GeoPulse.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<GeofenceZone> GeofenceZones => Set<GeofenceZone>();
    public DbSet<AlertRule> AlertRules => Set<AlertRule>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        base.OnModelCreating(builder);
    }
}