using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using ScottPlot;
using ScottPlot.Plottables;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace SignalAnalysis.Controls;

public partial class BoxPlotData : ObservableObject
{
    [ObservableProperty]
    public partial double Position { get; set; }

    [ObservableProperty]
    public partial double BoxMin { get; set; }

    [ObservableProperty]
    public partial double BoxMax { get; set; }

    [ObservableProperty]
    public partial double WhiskerMin { get; set; }

    [ObservableProperty]
    public partial double WhiskerMax { get; set; }

    [ObservableProperty]
    public partial double BoxMiddle { get; set; }
}

public sealed partial class BoxPlotView : UserControl
{
    #region BoxPlotData DependencyProperty
    public static readonly DependencyProperty BoxProperty =
        DependencyProperty.Register(
            nameof(Box),
            typeof(BoxPlotData),
            typeof(BoxPlotView),
            new PropertyMetadata(null, OnBoxChanged));

    public BoxPlotData? Box
    {
        get => (BoxPlotData?)GetValue(BoxProperty);
        set => SetValue(BoxProperty, value);
    }
    #endregion

    #region Titles DependencyProperties

    public static readonly DependencyProperty PlotTitleProperty =
        DependencyProperty.Register(
            nameof(PlotTitle),
            typeof(string),
            typeof(ScatterPlotView),
            new PropertyMetadata(string.Empty, OnTitlesChanged));

    public static readonly DependencyProperty XAxisTitleProperty =
        DependencyProperty.Register(
            nameof(XAxisTitle),
            typeof(string),
            typeof(ScatterPlotView),
            new PropertyMetadata(string.Empty, OnTitlesChanged));

    public static readonly DependencyProperty YAxisTitleProperty =
        DependencyProperty.Register(
            nameof(YAxisTitle),
            typeof(string),
            typeof(ScatterPlotView),
            new PropertyMetadata(string.Empty, OnTitlesChanged));

    public string PlotTitle
    {
        get => (string)GetValue(PlotTitleProperty);
        set => SetValue(PlotTitleProperty, value);
    }

    public string XAxisTitle
    {
        get => (string)GetValue(XAxisTitleProperty);
        set => SetValue(XAxisTitleProperty, value);
    }

    public string YAxisTitle
    {
        get => (string)GetValue(YAxisTitleProperty);
        set => SetValue(YAxisTitleProperty, value);
    }

    #endregion

    #region PlotPalette DependencyProperty
    public static readonly DependencyProperty PlotPaletteProperty =
        DependencyProperty.Register(
            nameof(PlotPalette),
            typeof(IPalette),
            typeof(ScatterPlotView),
            new PropertyMetadata(new ScottPlot.Palettes.Nord(), OnPaletteChanged));

    public IPalette PlotPalette
    {
        get => (IPalette)GetValue(PlotPaletteProperty);
        set => SetValue(PlotPaletteProperty, value);
    }
    #endregion

    // Public method for the parent view to add the visual host and bind the Plot created here to the specific ScottPlot WinUI host.
    public Plot GetPlot() => _plot;

    // Internal property to hold the reference to the ScottPlot host control, which is used to call Refresh() when needed.
    // This should be set by the parent view after adding the host control to the visual tree.
    private readonly ScottPlot.WinUI.WinUIPlot _plotHost;
    private readonly Plot _plot;

    private BoxPlot? _boxPlot;

    public BoxPlotView()
    {
        InitializeComponent();

        // Create the ScottPlot Plot and Scatter plottable, and set up the host control for WinUI.
        _plotHost = new();
        _plot = _plotHost.Plot;

        // Insert the ScottPlot host control into the visual tree of this UserControl.
        // In this case, we assume there is a Grid named "RootGrid" in the XAML where we want to place the plot.
        RootGrid.Children.Add(_plotHost);
    }

    #region BoxPlotData handling
    private static void OnBoxChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var ctrl = (BoxPlotView)d;
        ctrl.ApplyBoxPlotData();
    }

    private void ApplyBoxPlotData()
    {
        if (Box is null)
            return;
        
        _plot.Clear();
        _boxPlot = _plot.Add.Box( new()
        {
            Position = Box.Position,
            BoxMin = Box.BoxMin,
            BoxMax = Box.BoxMax,
            WhiskerMin = Box.WhiskerMin,
            WhiskerMax = Box.WhiskerMax,
            BoxMiddle = Box.BoxMiddle
        });
        _plot.Axes.AutoScale();
        _plotHost.Refresh();
    }
    #endregion

    #region Titles handling
    private static void OnTitlesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var ctrl = (BoxPlotView)d;
        ctrl.ApplyTitles();
    }

    private void ApplyTitles()
    {
        _plot.Axes.Title.Label.Text = PlotTitle ?? string.Empty;
        _plot.Axes.Bottom.Label.Text = XAxisTitle ?? string.Empty;
        _plot.Axes.Left.Label.Text = YAxisTitle ?? string.Empty;

        _plotHost.Refresh();
    }

    #endregion

    #region Palette handling
    private static void OnPaletteChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var ctrl = (BoxPlotView)d;

        if (e.NewValue is IPalette newPalette)
        {
            ctrl.ApplyPalette(newPalette);
        }
        return;
    }

    private void ApplyPalette(IPalette newPalette)
    {
        // Update the plot's palette reference so that it can be used for assigning colors to new series in the future.
        _plot.Add.Palette = newPalette;

        if (_boxPlot is not null)
        {
            var color = newPalette.GetColor(0); // Assuming a single box for now; adjust index as needed for multiple boxes.
            _boxPlot.FillColor = color;
            //_boxPlot.LineColor = color.Lighten(0.5f);
        }

        // Update the colors of all existing Scatter plottables based on the new palette.
        // We need to loop through the series and find the corresponding Scatter for each one to apply the correct color.
        //_seriesMap.Values.ToList().ForEach(handle =>
        //{
        //    //int seriesIndex = Series!.IndexOf(_seriesMap.First(kvp => kvp.Value.Scatter == handle.Scatter).Key);
        //    //var color = newPalette.GetColor(seriesIndex);
        //    var color = newPalette.GetColor(0);
        //    handle.Scatter.LineColor = color;
        //    if (handle.Scatter.Axes.YAxis == _plot.Axes.Right)
        //    {
        //        handle.Scatter.LineColor = color.Lighten(0.5f);

        //        // Update the color of the right Y-axis frame to match the color of the left Y-axis series, for better visual association.
        //        _plot.Axes.Right.FrameLineStyle.Color = new Color(color.ARGB);
        //    }
        //    else if (handle.Scatter.Axes.YAxis == _plot.Axes.Left)
        //    {
        //        handle.Scatter.LineColor = color;

        //        // Update the color of the left Y-axis frame to match the color of the left Y-axis series, for better visual association.
        //        _plot.Axes.Left.FrameLineStyle.Color = new Color(color.ARGB);
        //    }
        //});

        // Alternative approach if we want to loop directly through the Scatter plottables without using the _seriesMap
        // (but we would need to find the corresponding series for each scatter to get the correct color index):
        //_plot.GetPlottables().OfType<Scatter>().ToList().ForEach(scatter =>
        //{
        //    scatter.LineColor = newPalette.GetColor(Series!.IndexOf(_seriesMap.First(kvp => kvp.Value.Scatter == scatter).Key));

        //    int seriesIndex = Series!.IndexOf(_seriesMap.First(kvp => kvp.Value.Scatter == scatter).Key);
        //    var color = newPalette.GetColor(seriesIndex);
        //    scatter.LineColor = color;
        //    if (scatter.Axes.YAxis == _plot.Axes.Right)
        //        scatter.LineColor = color.Lighten(0.5f);
        //});

        // Finally, refresh the plot to apply the new colors.
        _plotHost.Refresh();
    }

    #endregion
}
