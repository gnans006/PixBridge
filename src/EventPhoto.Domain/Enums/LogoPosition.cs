namespace EventPhoto.Domain.Enums;

/// <summary>
/// Defines the position of the logo overlay on the watermarked image.
/// Applies to non-ribbon watermark styles. For <c>BottomRibbon</c>, the logo
/// is always anchored to the left of the ribbon text and this setting is ignored.
/// </summary>
public enum LogoPosition
{
    /// <summary>Top-left corner.</summary>
    TopLeft = 0,

    /// <summary>Horizontally centred along the top edge.</summary>
    TopCenter = 1,

    /// <summary>Top-right corner.</summary>
    TopRight = 2,

    /// <summary>Vertically centred on the left edge.</summary>
    MiddleLeft = 3,

    /// <summary>Dead centre of the image.</summary>
    Center = 4,

    /// <summary>Vertically centred on the right edge.</summary>
    MiddleRight = 5,

    /// <summary>Bottom-left corner.</summary>
    BottomLeft = 6,

    /// <summary>Horizontally centred along the bottom edge.</summary>
    BottomCenter = 7,

    /// <summary>Bottom-right corner (default).</summary>
    BottomRight = 8,
}
