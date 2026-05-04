namespace Comharte.Utils.Repository.Events.Migrations;

//Add-Migration Init -Context EventOutboxMigrationContext -OutputDir Repository\Events\Migrations\History

public class EventOutboxMigrationContext : DbContext
{
    public EventOutboxMigrationContext(DbContextOptions<EventOutboxMigrationContext> options)
        : base(options)
    { }

    public DbSet<EventOutbox> EventOutbox { get; set; } = null!;

    public DbSet<EventOutboxFailure> EventOutboxFailure { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration<EventOutbox>(new EventOutboxMigrationContextEntityTypeConfiguration());
        modelBuilder.ApplyConfiguration<EventOutboxFailure>(new EventOutboxMigrationContextEntityTypeConfiguration());
    }
}