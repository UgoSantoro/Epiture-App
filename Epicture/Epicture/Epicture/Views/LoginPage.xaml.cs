using Epicture.ViewModels;
using Epicture.Views.Popup;
using Microsoft.AppCenter.Crashes;
using Rg.Plugins.Popup.Services;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace Epicture.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class LoginPage : ContentPage
    {

        public LoginPage()
        {
            InitializeComponent();
            BindingContext = new LoginViewModel();
        }

        private void Invited_Button_Clicked(object sender, EventArgs e)
        {
            Application.Current.MainPage = new NavigationPage(new ItemsPage { BarTextColor = Color.White });
        }

        async private void Connection_Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                Device.OpenUri(await App.WebService.GetAuthorisationUrl());
                stackpin.IsVisible = true;
            }
            catch (Exception exception)
            {
                Crashes.TrackError(exception);
                Console.WriteLine(exception.Message);
            }
        }
        
        private async void Button_Clicked(object sender, EventArgs e)
        {

            string pin = entrypin.Text;
            if (string.IsNullOrWhiteSpace(pin))
                return;
            bool res = await App.WebService.Authorize(pin);
            Application.Current.MainPage = new NavigationPage(new ItemsPage { BarTextColor = Color.White });


        }
    }
}