using CommunityToolkit.Maui.Behaviors;
using CommunityToolkit.Maui.Core;
using Issue.MAUI.Carousel.ViewModels;

namespace Issue.MAUI.Carousel.PagesAndPopups
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            this.SetBindingContextToPageFromDI();


            Behaviors.Add(new StatusBarBehavior
            {
                StatusBarColor = Colors.Aqua,
                StatusBarStyle = StatusBarStyle.LightContent
            });

            NavigationPage.SetHasNavigationBar(this, false);
        }
    }
}
