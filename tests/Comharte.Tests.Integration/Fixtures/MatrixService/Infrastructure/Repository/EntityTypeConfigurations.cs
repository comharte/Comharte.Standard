namespace Comharte.Tests.Integration.Fixtures.MatrixService.Infrastructure.Repository;

internal class EntityTypeConfigurations
    : IEntityTypeConfiguration<ZionWarehouse>,
      IEntityTypeConfiguration<ZionWarehouseZone>
{
    public void Configure(EntityTypeBuilder<ZionWarehouse> builder)
    {
        builder.ToTable(nameof(ZionWarehouse))
            .HasKey(e => e.Id);

        builder.Property(e => e.Status)
            .HasConversion(e => e.GlobalId, globalId => Enumeration.Single<ZionWarehouseStatus>(globalId));

        builder.OwnsAudit();

        var navigation = builder.Metadata.FindNavigation(nameof(ZionWarehouse.Zones));
        navigation?.SetPropertyAccessMode(PropertyAccessMode.Field);

        builder.HasDefaultSelector(e => e.Include(e => e.Zones));

        builder.HasMany(e => e.Zones)
            .WithOne()
            .HasForeignKey(ec => ec.ZionWarehouseId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    public void Configure(EntityTypeBuilder<ZionWarehouseZone> builder)
    {
        builder.ToTable(nameof(ZionWarehouseZone))
            .HasKey(e => e.Id);

        builder.Property(e => e.Type)
            .HasConversion(prop => prop.GlobalId, globalId => Enumeration.Single<ZionWarehouseZoneType>(globalId));

        builder.OwnsAudit();
    }
}