using System;
using System.Collections.Generic;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

using Epicture.Models;
using System.IO;
using Epicture.Services;
using Epicture.ViewModels;

namespace Epicture.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class NewPicPage : ContentPage
    {
        public SubGallery Item { get; set; }

        public NewPicPage()
        {
            InitializeComponent();

            BindingContext = new NewPicViewModel();
        }

        async void Post_Clicked(object sender, EventArgs e)
        {
            var bc = (NewPicViewModel)BindingContext;
            if (string.IsNullOrEmpty(bc.Text))
                return;
            await bc.postImageAsync();
            await Navigation.PopModalAsync();
        }

        async void Cancel_Clicked(object sender, EventArgs e)
        {
            await Navigation.PopModalAsync();
        }
    }
}