namespace SmartStock.Application.Common;

public sealed class IdentityOperationResult
{
    private IdentityOperationResult(bool succeeded, IReadOnlyList<string> errors)
    {
        Succeeded = succeeded;
        Errors = errors;
    }

    public bool Succeeded { get; }

    public IReadOnlyList<string> Errors { get; }

    public static IdentityOperationResult Success() => new(true, []);

    public static IdentityOperationResult Failed(IEnumerable<string> errors) =>
        new(false, errors.ToList());
}
