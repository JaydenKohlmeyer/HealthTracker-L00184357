using System.ComponentModel;
using HealthTrackerL00184357.Drawables;
using HealthTrackerL00184357.ViewModels;

namespace HealthTrackerL00184357.Views;

public partial class StatisticsPage : ContentPage
{
    private readonly StatisticsViewModel _viewModel;

    public StatisticsPage(StatisticsViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
        _viewModel.PropertyChanged += OnViewModelPropertyChanged;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadCommand.ExecuteAsync(null);
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(StatisticsViewModel.Trends))
        {
            UpdateCharts();
        }
    }

    private void UpdateCharts()
    {
        var trends = _viewModel.Trends;
        if (trends is null)
        {
            return;
        }

        StepsChart.Drawable = new BarChartDrawable
        {
            Data = trends.Steps,
            BarColor = Color.FromArgb("#1B6B50")
        };

        MinutesChart.Drawable = new BarChartDrawable
        {
            Data = trends.Minutes,
            BarColor = Color.FromArgb("#4FA37E")
        };

        WeightChart.Drawable = new LineChartDrawable { Data = trends.Weight };
    }
}