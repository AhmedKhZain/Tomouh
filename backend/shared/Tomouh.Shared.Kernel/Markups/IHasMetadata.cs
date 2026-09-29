namespace Tomouh.Shared.Kernel.Markups;

public interface IHasMetadata
{
    object? MetadataObject { get; }
}

public interface IHasMetadata<out T> : IHasMetadata
{
    T Metadata { get; }
    object? IHasMetadata.MetadataObject => Metadata;
}
