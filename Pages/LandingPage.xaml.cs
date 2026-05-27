namespace MauiApp1.Pages
{
    public partial class LandingPage : ContentPage
    {
        public LandingPage(PageModels.LandingPageModel model)
        {
            BindingContext = model;
            InitializeComponent();
        }
    }
}