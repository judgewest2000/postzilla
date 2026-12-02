using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Postzilla.Models;
using Windows.UI;
using Windows.UI.Text;

namespace Postzilla.Views;

/// <summary>View-model for one request in the vertical tab list; mirrors a <see cref="TabViewItem"/> in the (strip-hidden) TabView.</summary>
public sealed class TabListEntry : ObservableObject
{
    private string _title = "";
    private string _method = "";
    private string _url = "";
    private string _toolTip = "";
    private Color? _color;
    private bool _isSelected;
    private bool _isDirty;
    private string _collectionName = "";
    private string _name = "";
    private string _editName = "";
    private bool _isEditingName;
    private bool _isHovered;

    public TabListEntry(TabViewItem tab, RequestEditor editor)
    {
        Tab = tab;
        Editor = editor;
    }

    public TabViewItem Tab { get; }
    public RequestEditor Editor { get; }

    public string Title { get => _title; set => SetProperty(ref _title, value); }
    public string ToolTip { get => _toolTip; set => SetProperty(ref _toolTip, value); }

    public string Method
    {
        get => _method;
        set
        {
            if (SetProperty(ref _method, value)) OnPropertyChanged(nameof(MethodBrush));
        }
    }

    public string Url
    {
        get => _url;
        set
        {
            if (SetProperty(ref _url, value)) OnPropertyChanged(nameof(Detail));
        }
    }

    public string Detail => _url.Length > 0 ? _url : "(no URL)";

    /// <summary>The collection the request is saved in; empty (and the line hidden) for unsaved drafts.</summary>
    public string CollectionName
    {
        get => _collectionName;
        set
        {
            if (SetProperty(ref _collectionName, value)) OnPropertyChanged(nameof(CollectionVisibility));
        }
    }

    public Visibility CollectionVisibility => _collectionName.Length > 0 ? Visibility.Visible : Visibility.Collapsed;

    /// <summary>The user's own label for this tab (see <see cref="RequestEditor.TabName"/>); shown as the top line when set.</summary>
    public string Name
    {
        get => _name;
        set
        {
            if (!SetProperty(ref _name, value)) return;
            OnPropertyChanged(nameof(NameVisibility));
            OnPropertyChanged(nameof(RenameToolTip));
            OnPropertyChanged(nameof(RenameButtonVisibility));
            OnPropertyChanged(nameof(TitleWeight));
        }
    }

    /// <summary>True while the inline name box is showing.</summary>
    public bool IsEditingName
    {
        get => _isEditingName;
        set
        {
            if (SetProperty(ref _isEditingName, value)) OnPropertyChanged(nameof(NameVisibility));
        }
    }

    /// <summary>The text in the inline name box; only applied to <see cref="RequestEditor.TabName"/> on Enter or losing focus.</summary>
    public string EditName { get => _editName; set => SetProperty(ref _editName, value); }

    public bool IsHovered
    {
        get => _isHovered;
        set
        {
            if (SetProperty(ref _isHovered, value)) OnPropertyChanged(nameof(RenameButtonVisibility));
        }
    }

    public Visibility NameVisibility => _name.Length > 0 && !_isEditingName ? Visibility.Visible : Visibility.Collapsed;
    public Visibility RenameButtonVisibility => _isHovered || _name.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
    public string RenameToolTip => _name.Length > 0 ? "Change name" : "Set name";

    public bool IsDirty
    {
        get => _isDirty;
        set
        {
            if (SetProperty(ref _isDirty, value)) OnPropertyChanged(nameof(DirtyVisibility));
        }
    }

    /// <summary>The collection/folder colour, or null when the request has none.</summary>
    public Color? Color
    {
        get => _color;
        set
        {
            if (!SetProperty(ref _color, value)) return;
            OnPropertyChanged(nameof(Swatch));
            OnPropertyChanged(nameof(DirtyBrush));
            OnPropertyChanged(nameof(Background));
        }
    }

    /// <summary>The row's own colour tint would hide the ListView's selection highlight, so the selected row is tinted more strongly.</summary>
    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (!SetProperty(ref _isSelected, value)) return;
            OnPropertyChanged(nameof(Background));
        }
    }

    public Brush MethodBrush => TreeEntry.MethodBrushFor(_method);
    public Brush Swatch => new SolidColorBrush(_color ?? Colors.Transparent);
    public Visibility DirtyVisibility => _isDirty ? Visibility.Visible : Visibility.Collapsed;

    public Brush DirtyBrush => _color is { } c
        ? new SolidColorBrush(c)
        : (Brush)Application.Current.Resources["AccentTextFillColorPrimaryBrush"];

    public Brush Background => new SolidColorBrush(BackgroundColor());

    /// <summary>The request title is the bold top line, unless the tab has a name, which then takes that place.</summary>
    public FontWeight TitleWeight => _name.Length > 0 ? FontWeights.Normal : FontWeights.Bold;

    private Color BackgroundColor()
    {
        if (_color is { } c) return ColorPalette.WithAlpha(c, _isSelected ? (byte)0x70 : (byte)0x24);
        return _isSelected ? ColorPalette.WithAlpha(ColorPalette.Accent, ColorPalette.AccentSelectedAlpha) : Colors.Transparent;
    }
}
