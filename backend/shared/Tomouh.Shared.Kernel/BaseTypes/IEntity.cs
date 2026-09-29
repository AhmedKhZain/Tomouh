namespace Tomouh.Shared.Kernel.BaseTypes;

/// <summary>
/// Non-generic access contract for entities. Every entity in the system is identified by a
/// <see cref="Guid"/>; there is no longer a generic identifier type.
/// </summary>
public interface IEntity
{
    /// <summary>
    /// Gets the unique identifier of the entity.
    /// </summary>
    Guid Id { get; }

    /// <summary>
    /// Gets the date and time when the entity was created.
    /// </summary>
    DateTime CreatedAt { get; }

    /// <summary>
    /// Tells whether the entity is deleted.
    /// </summary>
    bool IsDeleted { get; }
}
