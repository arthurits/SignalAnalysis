using CommunityToolkit.Mvvm.ComponentModel;

namespace SignalAnalysis.ViewModels;

public partial class StartUpViewModel : ObservableRecipient
{

    private void OnSettingsChanged(object? sender, EventArgs e)
    {
        // Handle settings changes here
        // For example, you can reload settings or update UI elements based on the new settings
        //_appSettings = _settingsService.GetValues;
        
        // You can also raise property changed notifications if needed
    }
}
