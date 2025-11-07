using CommunityToolkit.Mvvm.ComponentModel;

namespace Issue.MAUI.Carousel.ViewModels
{
    public abstract partial class BaseViewModel : ObservableObject
    {
        /// <summary>
        /// Код при заходе на страницу.
        /// </summary>
        public virtual Task OnAppearingAsync()
        {
            return Task.CompletedTask;
        }

        /// <summary>
        /// Код при выходе.
        /// </summary>
        public virtual Task OnDisappearingAsync()
        {
            return Task.CompletedTask;
        }
    }
}
