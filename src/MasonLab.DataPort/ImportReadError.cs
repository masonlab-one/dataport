namespace MasonLab.DataPort;

/// <summary>Why a file could not be read.</summary>
public enum ImportReadError
{
    /// <summary>The file holds no header, or a header and no data rows.</summary>
    Empty = 0,

    /// <summary>The file holds more data rows than <see cref="ImportLimits.MaxRows"/>.</summary>
    TooManyRows = 1,

    /// <summary>The file is larger than <see cref="ImportLimits.MaxBytes"/>.</summary>
    TooLarge = 2,

    /// <summary>The workbook would expand past <see cref="ImportLimits.MaxExpandedBytes"/> or <see cref="ImportLimits.MaxExpansionRatio"/>.</summary>
    ExpandsTooFar = 3,

    /// <summary>The file is broken or is not the format its name says.</summary>
    Unreadable = 4,

    /// <summary>No reader handles the file's extension.</summary>
    UnsupportedFormat = 5,
}
