using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace SignalAnalysis.Controls;

/// <summary>
/// Extends the WinUI title bar with configurable title text and icon sizes.
/// </summary>
/// <remarks>
/// The standard WinUI TitleBar applies the title font size inside its control
/// template and limits its icon through internal resources. This control
/// encapsulates both customizations while preserving the standard TitleBar
/// template, navigation controls, layout, and visual states.
/// </remarks>
public sealed class CustomTitleBar : Microsoft.UI.Xaml.Controls.TitleBar
{
    private const string TitleTextPartName = "PART_TitleText";
    private const string IconMaxWidthResourceKey = "TitleBarIconMaxWidth";
    private const string IconMaxHeightResourceKey = "TitleBarIconMaxHeight";

    private TextBlock? _titleTextBlock;

    #region TitleFontSize

    public static readonly DependencyProperty TitleFontSizeProperty =
        DependencyProperty.Register(
            nameof(TitleFontSize),
            typeof(double),
            typeof(CustomTitleBar),
            new PropertyMetadata(12.0, OnTitleFontSizeChanged));

    /// <summary>
    /// Gets or sets the font size of the integrated title text.
    /// </summary>
    public double TitleFontSize
    {
        get => (double)GetValue(TitleFontSizeProperty);
        set => SetValue(TitleFontSizeProperty, value);
    }

    #endregion TitleFontSize

    #region IconSize

    public static readonly DependencyProperty IconSizeProperty =
        DependencyProperty.Register(nameof(IconSize),
            typeof(double),
            typeof(CustomTitleBar),
            new PropertyMetadata(16.0, OnIconSizeChanged));

    /// <summary>
    /// Gets or sets the maximum width and height of the integrated title bar icon.
    /// </summary>
    public double IconSize
    {
        get => (double)GetValue(IconSizeProperty);
        set => SetValue(IconSizeProperty, value);
    }

    #endregion IconSize


    protected override void OnApplyTemplate()
    {
        // Define the icon resources before WinUI creates the internal
        // visual elements of the TitleBar template.
        ApplyIconSize();

        base.OnApplyTemplate();

        _titleTextBlock = GetTemplateChild(TitleTextPartName) as TextBlock;
        ApplyTitleFontSize();
    }

    private static void OnTitleFontSizeChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
    {
        var titleBar = (CustomTitleBar)dependencyObject;

        titleBar.ApplyTitleFontSize();
    }

    private void ApplyTitleFontSize()
    {
        if (_titleTextBlock is not null)
        {
            _titleTextBlock.FontSize = TitleFontSize;
        }
    }

    private static void OnIconSizeChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
    {
        var titleBar = (CustomTitleBar)dependencyObject;

        titleBar.ApplyIconSize();
    }

    private void ApplyIconSize()
    {
        Resources[IconMaxWidthResourceKey] = IconSize;
        Resources[IconMaxHeightResourceKey] = IconSize;
    }
}