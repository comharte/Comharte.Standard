namespace Comharte.Service.Infrastructure;

public static class AuditConfigurationExtensions
{
    public static void OwnsAudit<T>(this EntityTypeBuilder<T> builder)
        where T : class, IAuditableEntity
    {
        builder.OwnsOne(e => e.Audit, ec =>
        {
            ec.Property(p => p.IsDeleted).HasColumnName(nameof(Audit.IsDeleted));
            ec.Property(p => p.CreatedBy).HasColumnName(nameof(Audit.CreatedBy));
            ec.Property(p => p.CreatedAt).HasColumnName(nameof(Audit.CreatedAt));
            ec.Property(p => p.ModifiedBy).HasColumnName(nameof(Audit.ModifiedBy));
            ec.Property(p => p.ModifiedAt).HasColumnName(nameof(Audit.ModifiedAt));
        });
    }
}