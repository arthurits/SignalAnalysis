using CommunityToolkit.Mvvm.ComponentModel;
using SignalAnalysis.Enumerations;
using SignalAnalysis.Helpers;
using SignalAnalysis.Models;

namespace SignalAnalysis.ViewModels;

public partial class SettingsViewModel : ObservableRecipient
{

    [ObservableProperty]
    public partial string StrAppSettings { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrThemeHeader { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrThemeDescription { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrThemeOptions { get; set; } = string.Empty;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(WindowSizeDescription))]
    public partial string StrWindowSize { get; set; } = string.Empty;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(WindowPositionDescription))]
    public partial string StrWindowPosition { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrWindowPositionHeader { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrWindowPositionDescription { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrFilepathHeader { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrFilepathDescription { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrLanguageHeader { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrLanguageDescription { get; set; } = string.Empty;


    [ObservableProperty]
    public partial string StrNumericalAlgorithms { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrComputeDescriptiveStatisticsHeader { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrComputeDescriptiveStatisticsDescription { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrShowBoxPlotHeader { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrShowBoxPlotDescription { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrComputeDerivativeHeader { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrComputeDerivativeDescription { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrComputeDerivativeAlgorithmHeader { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrComputeDerivativeAlgorithmDescription { get; set; } = string.Empty;
    [ObservableProperty]
    public partial List<string> StrDifferentiationAlgorithms { get; set; } = [];
    [ObservableProperty]
    public partial string StrComputeIntegrationHeader { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrComputeIntegrationDescription { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrComputeIntegrationAlgorithmHeader { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrComputeIntegrationAlgorithmDescription { get; set; } = string.Empty;
    [ObservableProperty]
    public partial List<string> StrIntegrationAlgorithms { get; set; } = [];
    [ObservableProperty]
    public partial string StrComputeFractalDimensionHeader { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrComputeFractalDimensionDescription { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrComputeFourierTransformHeader { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrComputeFourierTransformDescription { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrComputeEntropyHeader { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrComputeEntropyDescription { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrEntropyThresholdHeader { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrEntropyThresholdDescription { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrEntropyDimensionHeader { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrEntropyDimensionDescription { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string StrPlotView { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrPlotLineWidthHeader { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrPlotLineWidthDescription { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrPlotPaletteHeader { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrPlotPaletteDescription { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrPlotLegendHeader { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrPlotLegendDescription { get; set; } = string.Empty;


    [ObservableProperty]
    public partial string StrResetButton { get; set; } = string.Empty;
    
    
    [ObservableProperty]
    public partial string StrActivate { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string StrDeactivate { get; set; } = string.Empty;



    private void OnLanguageChanged(object? sender, EventArgs e)
    {
        // Subtitles / section headers
        StrAppSettings = "StrAppSettings".GetLocalized("Settings");

        // Theme settings card
        StrThemeHeader = "StrThemeHeader".GetLocalized("Settings");
        StrThemeDescription = "StrThemeDescription".GetLocalized("Settings");
        StrThemeOptions = "StrThemeOptions".GetLocalized("Settings");

        // Populate the theme options in the ComboBox
        var theme = Theme;  // Store the current theme to re-assign after populating the ComboBox
        var comboItems = new List<ComboBoxData>();
        var themeNames = StrThemeOptions.Split(',');
        for (var i = 0; i < themeNames.Length; i++)
        {
            comboItems.Add(new ComboBoxData { DisplayName = themeNames[i], Value = i });
        }
        ColorModes?.Clear();
        foreach (var item in comboItems)
        {
            ColorModes?.Add(item);
        }
        Theme = theme; // Re-assign to trigger property change

        // Populate the derivative algorithms in the ComboBox

        // Populate the integration algorithms in the ComboBox

        // Window size and position settings card
        StrWindowPosition = "StrWindowPosition".GetLocalized("Settings");
        StrWindowPositionHeader = "StrWindowPositionHeader".GetLocalized("Settings");
        StrWindowPositionDescription = "StrWindowPositionDescription".GetLocalized("Settings");
        StrWindowSize = "StrWindowSize".GetLocalized("Settings");

        // Filepath settings card
        StrFilepathHeader = "StrFilepathHeader".GetLocalized("Settings");
        StrFilepathDescription = "StrFilepathDescription".GetLocalized("Settings");

        // Language settings card
        StrLanguageHeader = "StrLanguageHeader".GetLocalized("Settings");
        StrLanguageDescription = "StrLanguageDescription".GetLocalized("Settings");


        // Numerical algorithms settings cards
        StrNumericalAlgorithms = "StrNumericalAlgorithms".GetLocalized("Settings");
        StrComputeDescriptiveStatisticsHeader = "StrComputeDescriptiveStatisticsHeader".GetLocalized("Settings");
        StrComputeDescriptiveStatisticsDescription = "StrComputeDescriptiveStatisticsDescription".GetLocalized("Settings");
        StrShowBoxPlotHeader = "StrShowBoxPlotHeader".GetLocalized("Settings");
        StrShowBoxPlotDescription = "StrShowBoxPlotDescription".GetLocalized("Settings");
        StrComputeDerivativeHeader = "StrComputeDerivativeHeader".GetLocalized("Settings");
        StrComputeDerivativeDescription = "StrComputeDerivativeDescription".GetLocalized("Settings");
        StrComputeDerivativeAlgorithmHeader = "StrComputeDerivativeAlgorithmHeader".GetLocalized("Settings");
        StrComputeDerivativeAlgorithmDescription = "StrComputeDerivativeAlgorithmDescription".GetLocalized("Settings");
        StrDifferentiationAlgorithms = [.. "StrDifferentiationAlgorithms".GetLocalized("Numerical").Split(", ")];
        StrComputeIntegrationHeader = "StrComputeIntegrationHeader".GetLocalized("Settings");
        StrComputeIntegrationDescription = "StrComputeIntegrationDescription".GetLocalized("Settings");
        StrComputeIntegrationAlgorithmHeader = "StrComputeIntegrationAlgorithmHeader".GetLocalized("Settings");
        StrComputeIntegrationAlgorithmDescription = "StrComputeIntegrationAlgorithmDescription".GetLocalized("Settings");
        StrIntegrationAlgorithms = [.. "StrIntegrationAlgorithms".GetLocalized("Numerical").Split(", ")];
        StrComputeFractalDimensionHeader = "StrComputeFractalDimensionHeader".GetLocalized("Settings");
        StrComputeFractalDimensionDescription = "StrComputeFractalDimensionDescription".GetLocalized("Settings");
        StrComputeFourierTransformHeader = "StrComputeFourierTransformHeader".GetLocalized("Settings");
        StrComputeFourierTransformDescription = "StrComputeFourierTransformDescription".GetLocalized("Settings");
        StrComputeEntropyHeader = "StrComputeEntropyHeader".GetLocalized("Settings");
        StrComputeEntropyDescription = "StrComputeEntropyDescription".GetLocalized("Settings");
        StrEntropyThresholdHeader = "StrEntropyThresholdHeader".GetLocalized("Settings");
        StrEntropyThresholdDescription = "StrEntropyThresholdDescription".GetLocalized("Settings");
        StrEntropyDimensionHeader = "StrEntropyDimensionHeader".GetLocalized("Settings");
        StrEntropyDimensionDescription = "StrEntropyDimensionDescription".GetLocalized("Settings");

        // Plots view
        StrPlotView = "StrPlotView".GetLocalized("Settings");
        StrPlotLineWidthHeader = "StrPlotLineWidthHeader".GetLocalized("Settings");
        StrPlotLineWidthDescription = "StrPlotLineWidthDescription".GetLocalized("Settings");
        StrPlotPaletteHeader = "StrPlotPaletteHeader".GetLocalized("Settings");
        StrPlotPaletteDescription = "StrPlotPaletteDescription".GetLocalized("Settings");
        StrPlotLegendHeader = "StrPlotLegendHeader".GetLocalized("Settings");
        StrPlotLegendDescription = "StrPlotLegendDescription".GetLocalized("Settings");

        // Reset button
        StrResetButton = "StrResetButton".GetLocalized("Settings");

        // Activate/Deactivate buttons
        StrActivate = "StrActivate".GetLocalized("Settings");
        StrDeactivate = "StrDeactivate".GetLocalized("Settings");
    }
}
