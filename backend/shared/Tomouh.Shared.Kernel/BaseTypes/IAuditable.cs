namespace Tomouh.Shared.Kernel.BaseTypes;

/// <summary>
/// Defines the audit information shared by every auditable entity.
/// Identifiers are always <see cref="Guid"/> values.
/// </summary>
public interface IAuditable : IEntity
{
    DateTime? LastUpdate { get; }
    Guid? CreatedBy { get; }
}
