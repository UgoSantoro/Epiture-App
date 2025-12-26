using Epicture.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Epicture.Services
{
    public class Client_Autho
    {
        public string Client_ID = "06134fec94afd67";
        public string Client_secret = "b0f8f81b5ec2e0e28d157d07ce63b2542540cc27";

        [JsonProperty("pin")]
        public string Pin { get; set; }

        public string access_token { get; set; } = "";
        public string refresh_token { get; set; } = "";


        public string account_id { get; set; } = "";
        public string account_username { get; set; } = "";


        public int expires_in { get; set; } = 0;
    }

    public class CResult<T>
    {
        public T data { get; set; }
        public bool success { get; set; }

        public int status { get; set; }
    }

    public class WebServices_Imgur
    {
        private Client_Autho Client_Autho;

        private HttpClient client;
        private readonly string _url = "3/";

        public bool IsConnected { get; set; } = false;


        public WebServices_Imgur()
        {
            Client_Autho = new Client_Autho();
        }

        protected HttpClient Client = new HttpClient { BaseAddress = new Uri("https://api.imgur.com/") };


        #region Authorize

        public async Task<Uri> GetAuthorisationUrl() => new Uri($"https://api.imgur.com/oauth2/authorize?client_id={Client_Autho.Client_ID}&response_type=pin&state=authorizeXamForms");
        
        public async Task<bool> Authorize(string pinn)
        {
            try
            {
                var request = new HttpRequestMessage(HttpMethod.Post, "oauth2/token");
                Client_Autho.Pin = pinn;
                var body = new
                {
                    client_id = Client_Autho.Client_ID,
                    client_secret = Client_Autho.Client_secret,
                    grant_type = "pin",
                    pin = pinn
                };
                var json = JsonConvert.SerializeObject(body);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");
                request.Content.Headers.ContentType.CharSet = "";

                var response = await Client.SendAsync(request);
                if (!response.IsSuccessStatusCode)
                {
                    this.IsConnected = false;
                    throw new Exception("Unable to authenticate");
                }
                Console.WriteLine(await response.Content.ReadAsStringAsync());
                Client_Autho = JsonConvert.DeserializeObject<Client_Autho>(await response.Content.ReadAsStringAsync());
                Client_Autho.Pin = pinn;
                IsConnected = true;
                return (IsConnected);
            }
            catch (Exception e)
            {
                Debug.WriteLine(e);
                throw new Exception("Unable to authenticate");
            }
        }

        public async Task ReAuthorize()
        {
            try
            {
                var request = new HttpRequestMessage(HttpMethod.Post, "oauth2/token");

                var body = new
                {
                    client_id = Client_Autho.Client_ID,
                    client_secret = Client_Autho.Client_secret,
                    grant_type = "refresh_token",
                    refresh_token = Client_Autho.refresh_token
                };
                var json = JsonConvert.SerializeObject(body);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");
                request.Content.Headers.ContentType.CharSet = "";

                var response = await Client.SendAsync(request);
                if (!response.IsSuccessStatusCode)
                {
                    this.IsConnected = false;
                    throw new Exception("Unable to authenticate");
                }
                var auth = JsonConvert.DeserializeObject<Client_Autho>(await response.Content.ReadAsStringAsync());

                Client_Autho.access_token = auth.access_token;
                Client_Autho.account_id = auth.account_id;
                Client_Autho.account_username = auth.account_username;
                Client_Autho.refresh_token = auth.refresh_token;
                IsConnected = true;
            }
            catch (Exception e)
            {
                IsConnected = false;

                Debug.WriteLine(e);
                throw new Exception("Unable to authenticate");
            }
        }

        #endregion



        public string GetAuthenticationHeader() => string.IsNullOrEmpty(Client_Autho.access_token) ? $"Client-ID {Client_Autho.Client_ID}" : $"Bearer {Client_Autho.access_token}";

        public async Task<T> Exec<T>(HttpMethod method, string uri)
        {
            try
            {
                var keyValues = new Dictionary<string, string>
                {
                    {"Authorize", GetAuthenticationHeader()}
                };

                var request = new HttpRequestMessage(method, uri);
                request.Headers.Add("Authorization", GetAuthenticationHeader());

                Client.Timeout = TimeSpan.FromSeconds(30);
                var cancelTokenSource = new CancellationTokenSource();
                var cancelToken = cancelTokenSource.Token;


                var response = await Client.SendAsync(request).ConfigureAwait(false);
                Console.WriteLine(await response.Content.ReadAsStringAsync().ConfigureAwait(false));
                if (response.StatusCode == HttpStatusCode.Unauthorized)
                    await ReAuthorize();
                if (!response.IsSuccessStatusCode)
                    throw new Exception("Unable to authenticate");


                CResult<T> cres = JsonConvert.DeserializeObject<CResult<T>>(await response.Content.ReadAsStringAsync().ConfigureAwait(false));
                return cres.data;
            }
            catch (Exception e)
            {
                Debug.WriteLine(e);
                return default(T);
            }
        }

        public async Task<bool> PostImageAsync(Stream source, string title, string description)
        {
            try
            {
                string req = _url + "image";
                

                var request = new HttpRequestMessage(HttpMethod.Post, req);
                request.Headers.Add("Authorization", GetAuthenticationHeader());
                request.Content = new StreamContent(source);

                Client.Timeout = TimeSpan.FromSeconds(30);
                var cancelTokenSource = new CancellationTokenSource();
                var cancelToken = cancelTokenSource.Token;


                var response = await Client.SendAsync(request).ConfigureAwait(false);
                Console.WriteLine(await response.Content.ReadAsStringAsync().ConfigureAwait(false));
                if (response.StatusCode == HttpStatusCode.Unauthorized)
                    await ReAuthorize();
                if (!response.IsSuccessStatusCode)
                    throw new Exception("Unable to authenticate");


               return response.IsSuccessStatusCode;
            }
            catch (Exception e)
            {
                Debug.WriteLine(e);
                return false;
            }
        }

        #region Gallery


        public List<SubGallery> getGallery(string section, string sort, string window, int page)
        {
            return (Exec<List<SubGallery>>(HttpMethod.Get, getGallery(_url, section, sort, window, page)).Result);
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

        #endregion

        public User GetUser()
        {
            return (Exec<User>(HttpMethod.Get, getuser()).Result);
        }


        public List<UserPicture> GetUserPictures(int page)
        {
            return (Exec<List<UserPicture>>(HttpMethod.Get, getuserpictures(page)).Result);
        }

        #region Vote

        public bool PostAlbumVote(string id, string vote)
        {
            return (Exec<bool>(HttpMethod.Post, postalbumvote(_url, id, vote)).Result);
        }


        #endregion

        public string postTagVoting(string id, string t_name, string vote)
        {
            return (_url + "gallery/" + id + "/vote/tag/" + t_name + "/" + vote);
        }




        #region Private Methode

        private string getuser()
        {
            return (_url + "account/" + Client_Autho.account_username);
        }

        private string getuserpictures(int page)
        {
            return (_url + "account/" + Client_Autho.account_username + "/images/" + page);
        }

        #region Gallery

        private string getGallery(string url, string section, string sort, string window, int page)
        {
            return (url + "gallery/" + section + "/" + sort + "/" + page + ".json");
        }

        private string getUserGallery(string url, string username, string page)
        {
            return (url + "account/" + username + "/" + "images/" + page);
        }

        private string getGalleryTag(string url, string t_name, string sort, string window, int page)
        {
            return (url + "gallery/t/" + t_name + "/" + sort + "/" + window + "/" + page);
        }

        private string getMemesSubgallery(string url, string sort, string window, int page)
        {
            return (url + "g/memes/" + sort + "/" + window + "/" + page);
        }

        #endregion

        #region AlbumImage

        private string postAlbum(string title, string id, string vote)
        {
            return ("");
        }

        #endregion

        private string postalbumvote(string url, string id, string vote)
        {
            return (url + "gallery/album/" + id + "/vote/" + vote);
        }


        #endregion
    }
}
