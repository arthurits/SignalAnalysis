using CommunityToolkit.Mvvm.ComponentModel;
using SignalAnalysis.Contracts.Services;
using SignalAnalysis.Models;

namespace SignalAnalysis.ViewModels;

public partial class StartUpViewModel : ObservableRecipient
{

    private void OnSettingsChanged(object? sender, SettingChangedEventArgs e)
    {
        // Handle settings changes here
        // For example, you can reload settings or update UI elements based on the new settings
        //_appSettings = _settingsService.GetValues;

        // You can also raise property changed notifications if needed
        switch (e.PropertyName)
        {
            case nameof(AppSettings.ShowBoxPlot):
                ShowBoxPlot = (bool)(e.NewValue ?? false);
                break;
        }
    }
}
