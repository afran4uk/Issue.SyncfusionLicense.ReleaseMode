using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Issue.MAUI.Carousel.PagesAndPopups;

namespace Issue.MAUI.Carousel.ViewModels
{
    public partial class MainPageViewModel : ObservableObject
    {
        private readonly LoadingManager _loadingManager;

        public MainPageViewModel(LoadingManager loadingManager)
        {
            _loadingManager = loadingManager;
        }

        [RelayCommand]
        private async Task Navigate()
        {
            await using (await _loadingManager.ShowAsync())
            {
                await Task.Delay(100);
                await GetNavigation().PushAsync(new LocalPage());
            }
        }

        private INavigation GetNavigation()
        {
            if (Application.Current.MainPage is NavigationPage navPage)
                return navPage.Navigation;

            if (Application.Current.MainPage is TabbedPage tabbed)
                return (tabbed.CurrentPage as NavigationPage)?.Navigation
                       ?? tabbed.CurrentPage?.Navigation;

            if (Application.Current.MainPage is FlyoutPage flyout)
            {
                if (flyout.Detail is NavigationPage detailNav)
                    return detailNav.Navigation;
            }

            if (Shell.Current?.Navigation is not null)
                return Shell.Current.Navigation;

            throw new InvalidOperationException("Cannot find a valid navigation context.");
        }
    }
}
