using Epicture.UWP;
using Epicture.Services;
using Xamarin.Forms;
using System.Threading.Tasks;
using System.IO;
using Windows.Storage.Pickers;
using Windows.Storage;
using Windows.Storage.Streams;

[assembly: Dependency(typeof(PhotoPickerService))]
namespace Epicture.UWP
{
    public class PhotoPickerService : IPhotoPickerService
    {
        public async Task<Stream> GetImageStreamAsync()
        {
            // Create and initialize the FileOpenPicker
            FileOpenPicker openPicker = new FileOpenPicker
            {
                ViewMode = PickerViewMode.Thumbnail,
                SuggestedStartLocation = PickerLocationId.PicturesLibrary,
            };

            openPicker.FileTypeFilter.Add(".jpg");
            openPicker.FileTypeFilter.Add(".jpeg");
            openPicker.FileTypeFilter.Add(".png");

            // Get a file and return a Stream
            StorageFile storageFile = openPicker.PickSingleFileAsync().GetResults();

            if (storageFile == null)
            {
                return null;
            }


            IRandomAccessStreamWithContentType raStream = storageFile.OpenReadAsync().GetResults();
            return raStream.AsStreamForRead();
        }
    }
}