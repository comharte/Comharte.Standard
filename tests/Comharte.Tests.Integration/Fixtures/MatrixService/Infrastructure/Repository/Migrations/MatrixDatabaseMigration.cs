namespace Comharte.Tests.Integration.Fixtures.MatrixService.Infrastructure.Repository.Migrations;

//Add-Migration Init -Context MatrixDatabaseMigrationContext -OutputDir Fixtures\MatrixService\Infrastructure\Repository\Migrations\History

public class MatrixDatabaseMigrationContext : DbContext
{
    public MatrixDatabaseMigrationContext(DbContextOptions<MatrixDatabaseMigrationContext> options)
        : base(options)
    { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(this.GetType().Assembly);
    }
}

internal class MatrixDatabaseContextFactory : IDesignTimeDbContextFactory<MatrixDatabaseMigrationContext>
{
    public MatrixDatabaseMigrationContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<MatrixDatabaseMigrationContext>();

        // Use any valid connection string — this is only used at design time
        optionsBuilder.UseSqlServer("Server=.;Database=DesignTimeDb;Trusted_Connection=True;");

        return new MatrixDatabaseMigrationContext(optionsBuilder.Options);
    }
}