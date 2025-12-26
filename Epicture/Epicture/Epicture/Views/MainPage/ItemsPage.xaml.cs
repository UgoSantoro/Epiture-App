using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

using Epicture.Models;
using Epicture.Views;
using Epicture.ViewModels;

namespace Epicture.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ItemsPage : TabbedPage
    {
        ItemsViewModel viewModel;

        public ItemsPage()
        {
            InitializeComponent();
            BindingContext = viewModel = new ItemsViewModel();
        }

        #region List

        async void New_ListView_ItemSelected(object sender, SelectedItemChangedEventArgs args)
        {
            var item = args.SelectedItem as SubGallery;
            if (item == null)
                return;

            ListView list = (ListView)sender;
            list.SelectedItem = null;
            //await Navigation.PushAsync(new ItemDetailPage(item));
        }

        private void New_ListView_Refreshing(System.Object sender, System.EventArgs e)
        {
            ItemsViewModel bindingcontext = (ItemsViewModel)viewModel;
            bindingcontext.refresh_New();
            var list = (ListView)sender;
            list.IsRefreshing = false;
        }

    
        async void Trending_ListView_ItemSelected(object sender, SelectedItemChangedEventArgs args)
        {
            var item = args.SelectedItem as SubGallery;
            if (item == null)
                return;

            ListView list = (ListView)sender;
            list.SelectedItem = null;
            await Navigation.PushAsync(new ItemDetailPage(item));
        }

        private void Trending_ListView_Refreshing(System.Object sender, System.EventArgs e)
        {
            ItemsViewModel bindingcontext = (ItemsViewModel)viewModel;
            bindingcontext.refresh_Trending();
        }

        #endregion

        #region GotoPages

        async void PostNewPic_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushModalAsync(new NavigationPage(new NewPicPage()));
        }

        async void Goto_account(object sender, EventArgs e)
        {
            await Navigation.PushModalAsync(new NavigationPage(new AccountPage()));
        }

        #endregion
        
    }
}