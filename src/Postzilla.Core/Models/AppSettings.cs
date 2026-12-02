namespace Postzilla.Models;

/// <summary>Where the request tabs are shown: a strip along the top, a vertical list (for lots of tabs) on either side, or a list under the collections.</summary>
public enum TabPosition { Top, Left, Right, BelowCollections }

/// <summary>Window layout preferences, saved to settings.json.</summary>
public sealed class AppSettings
{
    public const double DefaultTabListWidth = 260;
    public const double DefaultTabListHeight = 360;

    public TabPosition TabPosition { get; set; }
    /// <summary>Width of the vertical tab list when <see cref="TabPosition"/> is Left or Right.</summary>
    public double TabListWidth { get; set; } = DefaultTabListWidth;
    /// <summary>Height of the tab list when <see cref="TabPosition"/> is BelowCollections.</summary>
    public double TabListHeight { get; set; } = DefaultTabListHeight;
}
