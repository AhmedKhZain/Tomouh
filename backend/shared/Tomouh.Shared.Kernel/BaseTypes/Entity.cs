namespace Tomouh.Shared.Kernel.BaseTypes;

/// <summary>
/// Abstract base class for all entities in the system.
/// Identifiers are always <see cref="Guid"/> values; entities no longer carry a generic id type.
/// Provides base properties like Id, CreatedAt, and CreatedBy.
/// </summary>
public abstract class BaseEntity : IEntity
{
    public virtual Guid Id { get; protected set; }
    public Guid? CreatedBy { get; protected set; }
    public DateTime CreatedAt { get; protected set; }
    public bool IsDeleted { get; protected set; }

    protected BaseEntity(Guid? createdBy = null)
    {
        CreatedBy = createdBy;
        CreatedAt = DateTime.UtcNow;
    }

    protected BaseEntity(Guid id, Guid? createdBy = null) : this(createdBy)
    {
        Id = id;
    }

    protected BaseEntity() { }

    /// <summary>
    /// Sets the creator if it has not been set yet.
    /// </summary>
    public void SetCreator(Guid creatorId)
    {
        if (CreatedBy is not null) return;
        CreatedBy = creatorId;
    }

    /// <summary>
    /// Determines whether the specified object is equal to the current entity based on entity type and key equality.
    /// </summary>
    public override bool Equals(object? obj)
    {
        if (obj is not BaseEntity other)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        if (GetType() != other.GetType())
            return false;

        if (Id == Guid.Empty || other.Id == Guid.Empty)
            return false;

        return Id == other.Id;
    }

    /// <summary>
    /// Serves as the default hash function using the entity identifier.
    /// </summary>
    public override int GetHashCode()
    {
        if (Id == Guid.Empty)
            return base.GetHashCode();

        return HashCode.Combine(GetType(), Id);
    }

    /// <summary>
    /// Compares two entity instances for equality using entity identity semantics.
    /// </summary>
    public static bool operator ==(BaseEntity? left, BaseEntity? right)
        => left is null ? right is null : left.Equals(right);

    /// <summary>
    /// Compares two entity instances for inequality using entity identity semantics.
    /// </summary>
    public static bool operator !=(BaseEntity? left, BaseEntity? right)
        => !(left == right);
}
