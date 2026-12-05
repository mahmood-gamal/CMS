namespace Cms.SharedKernel.Results;

/// <summary>A machine-readable error code with a human-readable message.</summary>
public sealed record Error(string Code, string Message)
{
    /// <summary>Represents the absence of an error.</summary>
    public static readonly Error None = new(string.Empty, string.Empty);
}
