namespace Tomouh.Shared.Kernel.ResultOf;

public interface IResultOf
{
    Error? Error { get; }
    bool IsFailure { get; }
    bool IsDone { get; }
}
public interface IResultOf<out TValue> : IResultOf
{
    TValue Value { get; }
}
