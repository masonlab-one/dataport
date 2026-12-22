namespace MasonLab.DataPort;

/// <summary>The codes <see cref="ImportCheck"/> gives its <see cref="ImportRowError"/>s; each value equals its name.</summary>
public static class ImportErrorCodes
{
    /// <summary>A required column is not in the header.</summary>
    public const string MissingColumn = nameof(MissingColumn);

    /// <summary>A required cell is empty.</summary>
    public const string Required = nameof(Required);

    /// <summary>A Number or Money cell is not an invariant number.</summary>
    public const string NotANumber = nameof(NotANumber);

    /// <summary>A Date cell is not a <c>yyyy-MM-dd</c> day.</summary>
    public const string NotADate = nameof(NotADate);

    /// <summary>A DateTime cell is not a <c>yyyy-MM-dd HH:mm:ss</c> time.</summary>
    public const string NotADateTime = nameof(NotADateTime);

    /// <summary>A Boolean cell is not yes or no.</summary>
    public const string NotABoolean = nameof(NotABoolean);

    /// <summary>A cell is not one of its column's choices.</summary>
    public const string NotAChoice = nameof(NotAChoice);
}
