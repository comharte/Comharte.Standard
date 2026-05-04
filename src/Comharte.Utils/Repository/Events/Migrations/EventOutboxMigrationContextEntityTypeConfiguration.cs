namespace Comharte.Utils.Repository.Events.Migrations;

internal class EventOutboxMigrationContextEntityTypeConfiguration
    : IEntityTypeConfiguration<EventOutbox>
    , IEntityTypeConfiguration<EventOutboxFailure>
{
    public void Configure(EntityTypeBuilder<EventOutbox> builder)
    {
        builder.ToTable(nameof(EventOutbox));

        builder.HasKey(e => e.Id);

        builder.HasIndex(e => new { e.ProcessId, e.ProcessStatusRef });

        builder.Property(x => x.CorrelationId)
            .HasMaxLength(60);

        builder.Property(e => e.Payload)
            .HasConversion(new ValueConverter<BinaryData, byte[]>(
                v => v.ToArray(),
                v => new BinaryData(v)));

        builder.Property(e => e.Metadata)
              .HasConversion(new ValueConverter<BinaryData?, byte[]?>(
                  v => v == null ? null : v.ToArray(),
                  v => v == null ? null : new BinaryData(v)));
    }

    public void Configure(EntityTypeBuilder<EventOutboxFailure> builder)
    {
        builder.ToTable(nameof(EventOutboxFailure));
        builder.HasKey(e => e.Id);
        builder.HasIndex(e => e.OutboxId);
        builder.Property(x => x.PathDetails)
            .HasMaxLength(256);
    }
}
