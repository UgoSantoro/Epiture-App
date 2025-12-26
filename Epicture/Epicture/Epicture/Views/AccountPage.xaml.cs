using Epicture.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace Epicture.Views
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class AccountPage : ContentPage
	{
		public AccountPage ()
		{
			InitializeComponent ();
            BindingContext = new AccountViewModel();
		}

        private void ToolbarItem_Clicked(object sender, EventArgs e)
        {

        }

        private async Task Button_ClickedAsync(object sender, EventArgs e)
        {
            await Navigation.PushModalAsync(new NavigationPage(new SettingPage()));
        }

        private void Login_Clicked(object sender, EventArgs e)
        {
            Navigation.PushModalAsync(new NavigationPage(new LoginPage()));
        }
    }
}