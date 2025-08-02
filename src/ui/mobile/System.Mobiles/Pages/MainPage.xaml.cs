using System.Mobiles.Models;
using System.Mobiles.PageModels;

namespace System.Mobiles.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
    }
}