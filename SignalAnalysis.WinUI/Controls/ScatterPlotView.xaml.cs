using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using ScottPlot;
using ScottPlot.Plottables;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace SignalAnalysis.Controls;


public partial class ScatterSeries : ObservableObject
{
    [ObservableProperty]
    public partial ObservableCollection<double>? Xs { get; set; }

    [ObservableProperty]
    public partial ObservableCollection<double>? Ys { get; set; }

    // Optional property to hold points as tuples, which can be more convenient for some data sources. If this property is set, it takes precedence over Xs and Ys.
    [ObservableProperty]
    public partial ObservableCollection<(double X, double Y)>? Points { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to display data using a secondary Y-axis.
    /// </summary>
    /// <remarks>Set this property to <see langword="true"/> to plot data on a secondary Y-axis, which can be
    /// useful when displaying multiple data series with different value ranges on the same chart.</remarks>
    [ObservableProperty]
    public partial bool UseSecondaryYAxis { get; set; } = false;
}


internal sealed class ScatterHandle
{
    public List<double> Xs { get; } = [];
    public List<double> Ys { get; } = [];
    public Scatter Scatter { get; }

    public ScatterHandle(List<double> xs, List<double> ys, Scatter scatter)
    {
        Xs = xs;
        Ys = ys;
        Scatter = scatter;
    }
}



public sealed partial class ScatterPlotView : UserControl
{
    #region Series DependencyProperty
    public static readonly DependencyProperty SeriesProperty =
        DependencyProperty.Register(
            nameof(Series),
            typeof(ObservableCollection<ScatterSeries>),
            typeof(ScatterPlotView),
            new PropertyMetadata(null, OnSeriesChanged));

    public ObservableCollection<ScatterSeries>? Series
    {
        get => (ObservableCollection<ScatterSeries>?)GetValue(SeriesProperty);
        set => SetValue(SeriesProperty, value);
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

    public static readonly DependencyProperty YAxisSecondaryTitleProperty =
        DependencyProperty.Register(
            nameof(YAxisSecondaryTitle),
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

    public string YAxisSecondaryTitle
    {
        get => (string)GetValue(YAxisSecondaryTitleProperty);
        set => SetValue(YAxisSecondaryTitleProperty, value);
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

    #region LineWidth DependencyProperties
    public static readonly DependencyProperty PlotLineWidthProperty =
        DependencyProperty.Register(
            nameof(PlotLineWidth),
            typeof(double),
            typeof(ScatterPlotView),
            new PropertyMetadata(1, OnPlotLineWidthChanged));

    public double PlotLineWidth
    {
        get => (double)GetValue(PlotLineWidthProperty);
        set => SetValue(PlotLineWidthProperty, value);
    }
    #endregion
    
    // Método público para que la vista que contiene este control pueda añadir el host visual
    // y enlazar el Plot creado aquí al host concreto de ScottPlot WinUI.
    public Plot GetPlot() => _plot;

    // Internal property to hold the reference to the ScottPlot host control, which is used to call Refresh() when needed.
    // This should be set by the parent view after adding the host control to the visual tree.
    //private readonly Lock _sync = new();
    //private readonly DebounceDispatcher _debouncer;
    private readonly ScottPlot.WinUI.WinUIPlot _plotHost;
    private readonly Plot _plot;
    //private readonly Scatter _scatter;

    // Relación 1:1 Serie ↔ Scatter
    //private readonly Dictionary<ScatterSeries, ScottPlot.Plottables.Scatter> _scatters = [];    // This is valid for ScottPlot version 5.0.0 and later, where Scatter is a plottable type that can be updated with new data.
    private readonly Dictionary<ScatterSeries, ScatterHandle> _seriesMap = [];

    public ScatterPlotView()
    {
        InitializeComponent();

        //_debouncer = new DebounceDispatcher(DispatcherQueue.GetForCurrentThread(), TimeSpan.FromMilliseconds(80));

        // Create the ScottPlot Plot and Scatter plottable, and set up the host control for WinUI.
        _plotHost = new();
        _plot = _plotHost.Plot;
        //_scatter = _plot.Add.Scatter(_xsList, _ysList);

        // Insert the ScottPlot host control into the visual tree of this UserControl.
        // In this case, we assume there is a Grid named "RootGrid" in the XAML where we want to place the plot.
        RootGrid.Children.Add(_plotHost);
        //WinUIPlotHost = _winUIPlot;
    }


    #region Series data handling

    private static void OnSeriesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var ctrl = (ScatterPlotView)d;

        if (e.OldValue is ObservableCollection<ScatterSeries> oldSeries)
            oldSeries.CollectionChanged -= ctrl.Series_CollectionChanged;

        if (e.NewValue is ObservableCollection<ScatterSeries> newSeries)
            newSeries.CollectionChanged += ctrl.Series_CollectionChanged;

        ctrl.RebuildAllSeries();
    }

    private void Series_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        RebuildAllSeries();
    }

    #endregion

    #region Rebuild / Update logic

    private void RebuildAllSeries()
    {
        _plot.Clear();
        //_scatters.Clear();

        if (Series is null)
            return;

        foreach (var serie in Series)
        {
            serie.PropertyChanged -= OnSeriePropertyChanged;
            serie.PropertyChanged += OnSeriePropertyChanged;
            AddOrUpdateSeries(serie);
        }

        _plot.Axes.AutoScale();
        _plotHost.Refresh();
    }

    private void OnSeriePropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is not ScatterSeries serie)
            return;

        if (e.PropertyName is not nameof(ScatterSeries.Xs)
                and not nameof(ScatterSeries.Ys)
                and not nameof(ScatterSeries.Points))
            return;

        AddOrUpdateSeries(serie);
        _plot.Axes.AutoScale();
        _plotHost.Refresh();
    }

    private void AddOrUpdateSeries(ScatterSeries serie)
    {
        if (!TryGetData(serie, out var xs, out var ys))
            return;

        if (!_seriesMap.TryGetValue(serie, out var handle))
        {
            // Create data lists for the new series so that they can be updated later without needing to replace the entire plottable.
            var xsList = new List<double>(xs);
            var ysList = new List<double>(ys);
            var scatter = _plot.Add.Scatter(xsList, ysList);

            // Asign the scatter to the appropriate Y-axis based on the UseSecondaryYAxis property of the series.
            scatter.Axes.YAxis = serie.UseSecondaryYAxis
                ? _plot.Axes.Right
                : _plot.Axes.Left;

            // Apply style
            ApplyDefaultStyle(scatter, serie);


            // Store the Scatter plottable and its associated data lists in the handle, so that we can update them later when the series changes.
            handle = new ScatterHandle(xsList, ysList, scatter);
            _seriesMap[serie] = handle;
        }
        else
        {
            // Modify the existing data lists for the Scatter plottable associated with this series.
            // This is the only way to update in ScottPlot version 4.x. In version 5.0 and later, we can directly use the .Update() method.
            handle.Xs.Clear();
            handle.Ys.Clear();

            handle.Xs.AddRange(xs);
            handle.Ys.AddRange(ys);

            // Reassing the scatter to the appropriate Y-axis in case the UseSecondaryYAxis property has changed.
            handle.Scatter.Axes.YAxis = serie.UseSecondaryYAxis
                ? _plot.Axes.Right
                : _plot.Axes.Left;
        }
    }


    private void ApplyDefaultStyle(Scatter scatter, ScatterSeries serie)
    {
        int seriesIndex = Series!.IndexOf(serie);
        //var color = _plot.Palette.GetColor(seriesIndex);
        var color = _plot.Add.Palette.GetColor(seriesIndex);
        
        scatter.LineColor = color;
        scatter.MarkerSize = 0;

        if (serie.UseSecondaryYAxis)
        {
            scatter.LineWidth = (float)PlotLineWidth;
            scatter.LinePattern = LinePattern.Solid;
            scatter.LineColor = color.Lighten(0.5f);
        }
        else
        {
            scatter.LineWidth = (float)PlotLineWidth;
            scatter.LinePattern = LinePattern.Solid;
        }
    }


    private static bool TryGetData(ScatterSeries serie, out IEnumerable<double> xs, out IEnumerable<double> ys
)
    {
        xs = [];
        ys = [];

        // PRIORIDAD 1: Points
        if (serie.Points is not null && serie.Points.Count > 0)
        {
            xs = serie.Points.Select(p => p.X);
            ys = serie.Points.Select(p => p.Y);
            return true;
        }

        // PRIORIDAD 2: Xs + Ys
        if (serie.Xs is null || serie.Ys is null)
            return false;

        int count = Math.Min(serie.Xs.Count, serie.Ys.Count);
        if (count == 0)
            return false;

        xs = serie.Xs.Take(count);
        ys = serie.Ys.Take(count);
        return true;
    }

    #endregion

    #region Titles handling
    private static void OnTitlesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var ctrl = (ScatterPlotView)d;
        ctrl.ApplyTitles();
    }

    private void ApplyTitles()
    {
        _plot.Axes.Title.Label.Text = PlotTitle ?? string.Empty;
        _plot.Axes.Bottom.Label.Text = XAxisTitle ?? string.Empty;
        _plot.Axes.Left.Label.Text = YAxisTitle ?? string.Empty;
        _plot.Axes.Right.Label.Text = YAxisSecondaryTitle ?? string.Empty;

        _plotHost.Refresh();
    }

    #endregion

    #region Palette handling
    private static void OnPaletteChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var ctrl = (ScatterPlotView)d;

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

        // Update the colors of all existing Scatter plottables based on the new palette.
        // We need to loop through the series and find the corresponding Scatter for each one to apply the correct color.
        _seriesMap.Values.ToList().ForEach(handle =>
        {
            int seriesIndex = Series!.IndexOf(_seriesMap.First(kvp => kvp.Value.Scatter == handle.Scatter).Key);
            var color = newPalette.GetColor(seriesIndex);
            handle.Scatter.LineColor = color;
            if (handle.Scatter.Axes.YAxis == _plot.Axes.Right)
            {
                handle.Scatter.LineColor = color.Lighten(0.5f);
                
                // Update the color of the right Y-axis frame to match the color of the left Y-axis series, for better visual association.
                _plot.Axes.Right.FrameLineStyle.Color = new Color(color.ARGB);
            }
            else if(handle.Scatter.Axes.YAxis == _plot.Axes.Left)
            {
                handle.Scatter.LineColor = color;
                
                // Update the color of the left Y-axis frame to match the color of the left Y-axis series, for better visual association.
                _plot.Axes.Left.FrameLineStyle.Color = new Color(color.ARGB);
            }
        });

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

    #region Series style handling
    private static void OnPlotLineWidthChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var ctrl = (ScatterPlotView)d;
        ctrl.ApplyLineWidth((double)e.NewValue);
    }

    private void ApplyLineWidth(double newLineWidth)
    {
        // Update the line width of all existing Scatter plottables based on the new LineWidth property value.
        _seriesMap.Values.ToList().ForEach(handle =>
        {
            handle.Scatter.LineWidth = (float)newLineWidth;
        });

        // Finally, refresh the plot to apply the new line widths.
        _plotHost.Refresh();
    }
    #endregion

}
