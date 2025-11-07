using CommunityToolkit.Mvvm.ComponentModel;
using Issue.MAUI.Carousel.Carousel;

namespace Issue.MAUI.Carousel.ViewModels
{
    public partial class LocalPageViewModel : BaseViewModel
    {
        private readonly Task<MainObject> _loadingTask;

        public LocalPageViewModel()
        {
            _loadingTask = LoadObjectAsync();
        }


        [ObservableProperty]
        private MainObject _bindingObject;

        public override async Task OnAppearingAsync()
        {
            BindingObject = await _loadingTask;
            OnPropertyChanged(nameof(BindingObject.InWishlist));
            await base.OnAppearingAsync();
        }

        private async Task<MainObject> LoadObjectAsync()
        {
            var mainObject = new MainObject();

            OnPropertyChanged(nameof(MainObject.InWishlist));
            var enumerable = new List<CarouselModel>()
            {
                new CarouselModel()
                {
                    Id = 1,
                    Name = "1",
                    ImageUrl = "https://fimgs.net/mdimg/perfume-thumbs/375x500.54192.avif"
                },
                new CarouselModel()
                {
                    Id = 2,
                    Name = "2",
                    ImageUrl = "https://fimgs.net/mdimg/perfume-thumbs/375x500.54192.avif"
                }
            }.Select(x => x);


            var collection = enumerable.Select(x => new CarouselModel
            {
                ImageUrl = x.ImageUrl,
                Name = x.Name,
                Id = x.Id
            });

            mainObject.Items = collection.ToList();

            mainObject.InWishlist = true;
            return mainObject;
        }
    }
}
