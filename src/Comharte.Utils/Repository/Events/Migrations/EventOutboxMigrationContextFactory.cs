namespace Comharte.Utils.Repository.Events.Migrations;

internal class EventOutboxMigrationContextFactory : IDesignTimeDbContextFactory<EventOutboxMigrationContext>
{
    public EventOutboxMigrationContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<EventOutboxMigrationContext>();

        // Use any valid connection string — this is only used at design time
        optionsBuilder.UseSqlServer("Server=.;Database=DesignTimeDb;Trusted_Connection=True;");

        return new EventOutboxMigrationContext(optionsBuilder.Options);
    }
}
