using CommunityToolkit.Mvvm.ComponentModel;

namespace Issue.MAUI.Carousel.Carousel
{
    public partial class MainObject : ObservableObject
    {
        [ObservableProperty]
        private bool _inWishlist;

        public IEnumerable<CarouselModel> Items { get; set; } = [];

        public int CountItems => Items.Count();
    }
}
