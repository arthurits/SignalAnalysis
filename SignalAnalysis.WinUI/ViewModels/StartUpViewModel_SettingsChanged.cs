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
            handler(e.NewValue);
        }
    }

    private void OnShowBoxPlotChanged(object? newValue)
    {
        if (newValue is bool showBoxPlot)
        {
            ShowBoxPlot = showBoxPlot;
        }
    }
}
