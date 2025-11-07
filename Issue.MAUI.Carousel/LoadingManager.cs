using Mopups.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Issue.MAUI.Carousel.PagesAndPopups;

namespace Issue.MAUI.Carousel
{
    public class LoadingManager
    {
        public async Task<ILoadingScope> ShowAsync()
        {
            var loadingView = new LoadingPopup();
            await MopupService.Instance.PushAsync(loadingView);
            return new LoadingScope(loadingView);
        }
    }

    public class LoadingScope : ILoadingScope
    {
        private readonly LoadingPopup _page;

        public LoadingScope(LoadingPopup page)
        {
            _page = page;
        }

        public async ValueTask DisposeAsync()
        {
            try
            {
                await MopupService.Instance.RemovePageAsync(_page);
            }
            catch (Exception ex)
            {
               
                System.Diagnostics.Debug.WriteLine($"[LoadingScope.DisposeAsync] {ex.Message}");
            }
        }
    }


    public interface ILoadingScope : IAsyncDisposable
    {
    }
}
