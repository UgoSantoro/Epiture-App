using System;

using Epicture.Models;

namespace Epicture.ViewModels
{
    public class ItemDetailViewModel : BaseViewModel
    {
        public SubGallery Item { get; set; }
        public ItemDetailViewModel(SubGallery item = null)
        {
            Title = item?.title;
            Item = item;
        }
    }
}
