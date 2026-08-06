using MarathonTracker.MAUI.ViewModels;

namespace MarathonTracker.MAUI;

public partial class MainPage : ContentPage
{
    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
