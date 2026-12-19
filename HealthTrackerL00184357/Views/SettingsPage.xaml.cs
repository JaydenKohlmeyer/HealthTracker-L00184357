using HealthTrackerL00184357.ViewModels;

namespace HealthTrackerL00184357.Views;

public partial class SettingsPage : ContentPage
{
    public SettingsPage(SettingsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}