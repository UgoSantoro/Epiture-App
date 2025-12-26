    public class APImgur
    {
        private string _url;

        public APImgur()
        {
            _url = "3/";
        }
        
        public string getGallery(string section, string sort, string window, int page)
         {
             return (getGallery(_url, section, sort, window, page));
         }
        
        public string getGallerySearch(string sort, string window, string search, int page)
         {
             return (_url + "gallery/search/" + sort + "/" + window + "/" + page + "?q=" + search);
         }
        
        public string getMemesSubgallery(string sort, string window, int page)
         {
             return (getMemesSubgallery(_url, sort, window, page));
         }
      
        public string getMemesSubgallery(string image_id)
         {
             return (_url + "g/memes/" + image_id);
         }
      
        public string getGalleryTag(string t_name, string sort, string window, int page)
         {
             return (getGalleryTag(_url, sort, window, page));
         }
        
        public string postTagVoting(string id, string t_name, string vote)
         {
             return (_url + "gallery/" + id + "/vote/tag/" + t_name + "/" + vote);
         }
        
        
        
        
        private string getGallery(string url, string section, string sort, string window, int page)
        {
              return (url + "gallery/" + section + "/" + sort + "/" + window + "/" + page);
        }
        
        private string getGalleryTag(string url, string t_name, string sort, string window, int page)
        {
              return (url + "gallery/t/" + t_name + "/" + sort + "/" + window + "/" + page);
        }
        
        private string getMemesSubgallery(string url, string sort, string window, int page)
        {
              return (url + "g/memes/" + sort + "/" + window + "/" + page);
        }
    }

/*
NOT DONE :

Subredit Galleries
Subredit Image
Gallery Tag Image
Gallery Item Tags
Update Gallery Tags

*/