namespace Tomouh.Shared.Kernel.BaseTypes;

/// <summary>
/// Extends <see cref="BaseEntity"/> to add audit tracking for update operations.
/// </summary>
public abstract class AuditableEntity : BaseEntity, IAuditable
{
    public DateTime? LastUpdate { get; protected set; }

    protected AuditableEntity(Guid id, Guid? createdBy = null) : base(id, createdBy) { }
    protected AuditableEntity(Guid? createdBy = null) : base(createdBy) { }
    protected AuditableEntity() : base() { }

    /// <summary>
    /// Updates the LastUpdate timestamp to the current UTC time.
    /// </summary>
    public void MarkUpdated()
    {
        LastUpdate = DateTime.UtcNow;
    }
}
