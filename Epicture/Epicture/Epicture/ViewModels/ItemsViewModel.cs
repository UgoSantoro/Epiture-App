using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading.Tasks;

using Xamarin.Forms;

using Epicture.Models;
using Epicture.Views;
using System.Collections.Generic;
using System.Net.Http;

namespace Epicture.ViewModels
{
    public class ItemsViewModel : BaseViewModel
    {
        public ObservableCollection<SubGallery> New_Post { get; set; }
        public ObservableCollection<SubGallery> Trending_Post { get; set; }
        public Command LoadItemsCommand { get; set; }

        public ItemsViewModel()
        {
            var temp = App.WebService.getGallery("hot", "viral", "date", 0);

            if (temp != null)
                New_Post = new ObservableCollection<SubGallery>(temp);
            else
                New_Post = new ObservableCollection<SubGallery>();
            Trending_Post = new ObservableCollection<SubGallery>();
        }

        internal void refresh_New()
        {
            New_Post = new ObservableCollection<SubGallery>(App.WebService.getGallery("hot", "viral", "date", 0));
        }

        internal void refresh_Trending()
        {
            throw new NotImplementedException();
        }
        
    }
}