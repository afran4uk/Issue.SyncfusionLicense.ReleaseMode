
using CommunityToolkit.Maui;
using Issue.MAUI.Carousel.PagesAndPopups;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Controls.Handlers.Items;
using Microsoft.Maui.Handlers;
using Mopups.Hosting;
using Mopups.Interfaces;
using Mopups.Services;
using Issue.MAUI.Carousel.ViewModels;
using Syncfusion.Maui.Core.Hosting;



#if ANDROID
using Android.Views;

#endif

namespace Issue.MAUI.Carousel
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            //Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Ngo9BigBOggjHTQxAR8/V1JFaF5cXGRCf1FpRmJGdld5fUVHYVZUTXxaS00DNHVRdkdmWH5edHVQR2hZUk1wXEtWYEg=");
            //Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Ngo9BigBOggjGyl/Vkd+XU9FcVRDX3xKf0x/TGpQb19xflBPallYVBYiSV9jS3tSd0VmWHpbcHdURWBfVU91Xg==");
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Ngo9BigBOggjGyl/Vkd+XU9FcVRDX3xKf0x/TGpQb19xflBPallYVBYiSV9jS3tSd0VmWHleeHVVQWNYUU91Xg==");
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureSyncfusionCore()
                .UseMauiCommunityToolkit()
                .UseMauiCommunityToolkitCamera()
                .ConfigureMopups()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });


            ConfigureAndroid(builder);

            builder.Services.AddSingleton<MainPageViewModel>();
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<IPopupNavigation>(MopupService.Instance);
            builder.Services.AddSingleton<LoadingManager>();
            
            return builder.Build();
        }

        private static void ConfigureAndroid(MauiAppBuilder builder)
        {
#if ANDROID
            ScrollViewHandler.Mapper.AppendToMapping("NoStretch", (handler, view) =>
            {
                handler.PlatformView.OverScrollMode = OverScrollMode.Never;
            });

            CollectionViewHandler.Mapper.AppendToMapping("NoStretch", (handler, view) =>
            {
                handler.PlatformView.OverScrollMode = OverScrollMode.Never;
            });

            EntryHandler.Mapper.AppendToMapping("NoUnderline", (handler, view) =>
            {
                if (handler.PlatformView is Android.Widget.EditText editText)
                {
                    editText.Background = null; // или new ColorDrawable(Color.Transparent)
                }
            });
#endif
        }
    }
}
