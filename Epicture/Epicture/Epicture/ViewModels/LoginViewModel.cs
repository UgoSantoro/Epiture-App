using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Threading.Tasks;

using Xamarin.Forms;

using Epicture.Models;
using Epicture.Views;

namespace Epicture.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private string email = "ugo.santoro@free.fr";
        public string Email { get => email; set => email = value; }

        private string password = "coucou";
        public string Password { get => password; set => password = value; }
    
        public LoginViewModel()
        {
        }
    }
}