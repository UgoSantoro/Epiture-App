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

namespace Epicture.ViewModels
{
    public class NewPicViewModel : BaseViewModel
    {
        public string text = "";
        public string Text { get{ return text; } set{ text = value; } }

        public string description = "";
        public string Description { get { return description; } set { description = value; } }


        public Stream imagestream = null;
        public Stream ImageStream { get { return imagestream; } set { imagestream = value; } }

        public ImageSource source_image = null;
        public ImageSource Source_Image { get { return source_image; } set { source_image = value; } }



        public bool ismature = false;
        public bool IsMature { get { return ismature; } set { ismature = value; } }

        public bool ispublic = false;
        public bool IsPublic { get { return ispublic; } set { ispublic = value; } }



        public ICommand PickPhotoCommand { get; private set; }


        public NewPicViewModel()
        {
            PickPhotoCommand = new Command(OnPickPhotoButtonClicked);

        }

        private async void OnPickPhotoButtonClicked()
        {
            Stream stream = await DependencyService.Get<IPhotoPickerService>().GetImageStreamAsync();
            if (stream != null)
            {
                ImageStream = stream;
                Source_Image = ImageSource.FromStream(() => stream);
            }
        }

        public async Task postImageAsync()
        {
            await App.WebService.PostImageAsync(ImageStream, Title, Description);
        }
    }
}