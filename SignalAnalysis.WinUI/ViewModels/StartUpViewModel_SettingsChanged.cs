using CommunityToolkit.Mvvm.ComponentModel;
using SignalAnalysis.Contracts.Services;

namespace SignalAnalysis.ViewModels;

public partial class StartUpViewModel : ObservableRecipient
{

    private void OnSettingsChanged(object? sender, SettingChangedEventArgs e)
    {
        if (e.PropertyName is not null &&
            _settingHandlers.TryGetValue(e.PropertyName, out var handler))
        {
            handler(e.NewValue, e.OldValue);
        }
    }

    private void OnShowBoxPlotChanged(object? newValue, object? oldValue)
    {
        if (newValue is bool showBoxPlot)
        {
            ShowBoxPlot = showBoxPlot;
        }
    }

    private void OnSelectedPlotPaletteChanged(object? newValue, object? oldValue)
    {
        if (newValue is string paletteName)
        {
            var palette = ScottPlot.Palette.GetPalettes().FirstOrDefault(p => p.Name == paletteName);
            if (palette is not null)
            {
                SelectedPlotPalette = palette;
            }
        }
    }

    private void OnPlotLineWidthChanged(object? newValue, object? oldValue)
    {
        if (newValue is double lineWidth)
        {
            PlotLineWidth = lineWidth;
        }
    }

    private void OnSelectedDerivativeIndexChanged(object? newValue, object? oldValue)
    {
        if (newValue is int derivativeIndex)
        {
            _selectedDerivativeIndex = derivativeIndex;
            _ = OnSelectedDerivativeMethodIndexAsync(0, derivativeIndex);
        }
    }

    private void OnSelectedIntegrationIndexChanged(object? newValue, object? oldValue)
    {
        if (newValue is int integrationIndex)
        {
            _selectedIntegrationIndex = integrationIndex;
        }
    }
}
