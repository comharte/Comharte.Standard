namespace Comharte.Service.Domain;

public class Audit
{
    public bool IsDeleted { get; private set; }
    public string CreatedBy { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; } = DateTime.MinValue;
    public string ModifiedBy { get; private set; } = string.Empty;
    public DateTime ModifiedAt { get; private set; } = DateTime.MinValue;

    public void OnCreate(string createdBy, DateTime createdAt)
    {
        CreatedBy = createdBy;
        CreatedAt = createdAt;
        ModifiedBy = createdBy;
        ModifiedAt = createdAt;
    }

    public void OnModify(string modifiedBy, DateTime modifiedAt)
    {
        ModifiedBy = modifiedBy;
        ModifiedAt = modifiedAt;
    }

    public void OnDelete(string modifiedBy, DateTime modifiedAt)
    {
        IsDeleted = true;
        ModifiedBy = modifiedBy;
        ModifiedAt = modifiedAt;
    }
}