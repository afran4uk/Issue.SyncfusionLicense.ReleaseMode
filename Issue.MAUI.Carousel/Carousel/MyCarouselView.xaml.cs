namespace Issue.MAUI.Carousel.Carousel;

public partial class MyCarouselView : ContentView
{
    private bool _isAdjustingPosition;
    public MyCarouselView()
	{
		InitializeComponent();
	}

    public static readonly BindableProperty ItemsSourceProperty =
       BindableProperty.Create(
           nameof(ItemsSource),
           typeof(IEnumerable<object>),
           typeof(MyCarouselView),
           null);

    public IEnumerable<object> ItemsSource
    {
        get => (IEnumerable<object>)GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    //private static void OnItemsSourceChanged(BindableObject bindable, object oldValue, object newValue)
    //{
    //    if (bindable is not MyCarouselView carousel)
    //        return;

    //    if (newValue is IEnumerable<object> items && items.Any())
    //    {
    //        carousel.Carousel.ItemsSource = items;
    //        carousel.Carousel.IsVisible = true;
    //        carousel.Indicators.IsVisible = true;

    //        carousel.Dispatcher.Dispatch(() =>
    //        {
    //            carousel.TrySetInitialPosition();
    //        });
    //    }
    //    else
    //    {
    //        carousel.Carousel.ItemsSource = null;
    //        carousel.Carousel.IsVisible = false;
    //        carousel.Indicators.IsVisible = false;
    //    }
    //}

    //private void TrySetInitialPosition()
    //{
    //    try
    //    {
    //        if (Carousel.ItemsSource is IEnumerable<object> src && src.Any())
    //        {
    //            if (Carousel.Position < 0)
    //                Carousel.Position = 0;
    //        }
    //    }
    //    catch
    //    {
    //        // Ignore
    //    }
    //}

    //private void Carousel_PositionChanged(object? sender, PositionChangedEventArgs e)
    //{
    //    if (_isAdjustingPosition)
    //        return;

    //    if (Carousel.Position < 0)
    //    {
    //        _isAdjustingPosition = true;
    //        Dispatcher.Dispatch(() =>
    //        {
    //            SafeSetPosition(0);
    //            _isAdjustingPosition = false;
    //        });
    //    }
    //}

    //private void SafeSetPosition(int position)
    //{
    //    try
    //    {
    //        if (Carousel.ItemsSource is IEnumerable<object> src && src.Any())
    //        {
    //            Carousel.Position = Math.Max(0, Math.Min(position, src.Count() - 1));
    //        }
    //    }
    //    catch
    //    {
    //        // Ignore
    //    }
    //}
}