using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading.Tasks;

using Xamarin.Forms;

using Epicture.Models;
using Epicture.Views;
using System.IO;
using Epicture.Services;
using System.Windows.Input;
using System.Collections.Generic;

namespace Epicture.ViewModels
{

    public class AccountViewModel : BaseViewModel
    {
        public bool IsConnected { get; set; }
        public User User { get; set; }

        public string datecreated { get; set; }

        public ObservableCollection<UserPicture> Posted_Image { get; set; }

        public AccountViewModel()
        {
            IsConnected = App.WebService.IsConnected;
            if (IsConnected)
            {
                User = App.WebService.GetUser();
                List<UserPicture> lst = App.WebService.GetUserPictures(0);
                if (lst != null)
                    Posted_Image = new ObservableCollection<UserPicture>(lst);
                else
                    Posted_Image = new ObservableCollection<UserPicture>();
                datecreated = String.Format("{0:MM/dd/yyyy}", User.created);
            }
        }
    }
}