using CommunityToolkit.Maui.Behaviors;
using CommunityToolkit.Maui.Core;

namespace Issue.MAUI.Carousel.PagesAndPopups;

public partial class LocalPage : ContentPage
{
	public LocalPage()
    {
        BindingContext = new ViewModels.LocalPageViewModel();
        Behaviors.Add(new StatusBarBehavior
        {
            StatusBarColor = (Color)Application.Current.Resources["Primary"],
            StatusBarStyle = StatusBarStyle.LightContent
        });

        NavigationPage.SetHasNavigationBar(this, false);
        InitializeComponent();
	}

    protected override async void OnAppearing()
    {
        try
        {
            base.OnAppearing();
            var vm = (ViewModels.LocalPageViewModel)BindingContext;

            await vm.OnAppearingAsync();
        }
        catch (Exception e)
        {
            throw; // TODO handle exception
        }
    }
}