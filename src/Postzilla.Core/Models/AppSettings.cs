namespace Postzilla.Models;

/// <summary>Where the request tabs are shown: a strip along the top, or a vertical list (for lots of tabs) on either side.</summary>
public enum TabPosition { Top, Left, Right }

/// <summary>Window layout preferences, saved to settings.json.</summary>
public sealed class AppSettings
{
    public const double DefaultTabListWidth = 260;

    public TabPosition TabPosition { get; set; }
    /// <summary>Width of the vertical tab list when <see cref="TabPosition"/> is Left or Right.</summary>
    public double TabListWidth { get; set; } = DefaultTabListWidth;
}
