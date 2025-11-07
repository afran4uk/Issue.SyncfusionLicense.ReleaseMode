using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Issue.MAUI.Carousel
{
    internal static class PageExtensions
    {
        public static TPage SetBindingContextToPageFromDI<TPage>(this TPage page)
            where TPage : Page
        {
            var viewModelTypeName = page.GetType().Name + "ViewModel";
            var viewModelType = page.GetType().Assembly
                .GetTypes()
                .FirstOrDefault(t =>
                    t.Name.Equals(viewModelTypeName, StringComparison.OrdinalIgnoreCase) &&
                    !t.IsAbstract &&
                    t.IsClass);

            if (viewModelType != null)
            {
                var viewModel = App.Current.Handler.MauiContext.Services.GetRequiredService(viewModelType);
                page.BindingContext = viewModel;
            }

            return page;
        }
    }
}
