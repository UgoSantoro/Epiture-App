using System;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

using Epicture.Models;
using Epicture.ViewModels;

namespace Epicture.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ItemDetailPage : ContentPage
    {
        ItemDetailViewModel viewModel;

        public ItemDetailPage(SubGallery item)
        {
            InitializeComponent();
            
            viewModel = new ItemDetailViewModel(item);
            BindingContext = viewModel;
        }

        private void ListView_Refreshing(object sender, EventArgs e)
        {

        }

        private void ListView_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {

        }

        private void Best_Clicked(object sender, EventArgs e)
        {

        }

        private void Comment_Clicked(object sender, EventArgs e)
        {

        }
    }
}