using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Epicture.Views;
using Epicture.Services;

using Microsoft.AppCenter;
using Microsoft.AppCenter.Analytics;
using Microsoft.AppCenter.Crashes;

[assembly: XamlCompilation(XamlCompilationOptions.Compile)]
namespace Epicture
{

    public partial class App : Application
    {
        private static bool isplaying = true;
        public static bool IsPlaying { get => isplaying; set => isplaying = value; }


        private static Settings _setting = new Settings();
        public static Settings Setting { get => _setting; set => _setting = value; }

        private static WebServices_Imgur _webservice = new WebServices_Imgur();
        public static WebServices_Imgur WebService { get => _webservice; set => _webservice = value; }


        public App()
        {
            try
            {
                InitializeComponent();

                MainPage = new LoginPage();
                //DependencyService.Get<IStatusBar>().HideStatusBar();

            }
            catch (Exception exception)
            {
                Crashes.TrackError(exception);
                Console.WriteLine(exception.Message);
            }
        }

        protected override void OnStart()
        {
            AppCenter.Start("android=e8a4f7f1-d3f5-4ddd-8f13-9b82044a9143;",
                              typeof(Analytics), typeof(Crashes));
            _setting = new Settings();
        }

        protected override void OnSleep()
        {
            IsPlaying = false;
        }

        protected override void OnResume()
        {
            IsPlaying = true;
        }
    }
}
