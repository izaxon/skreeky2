using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Net;
using System.Web;
using System.Collections.Specialized;

namespace TestSkeekyWS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonFacebook_Click(object sender, EventArgs e)
        {
            //System.Net.WebClient client = new System.Net.WebClient();
            //string response = client.DownloadString("https://graph.facebook.com/oauth/authorize?client_id=133028176710669&redirect_uri=http://skreeky.com/SWS");
            //string resp1 = client.DownloadString("https://graph.facebook.com/oauth/access_token?client_id=133028176710669&redirect_uri=http://skreeky.com/SWS&client_secret=4fb02ffbd4782a8eb2ab1724714a78a5&code=2.QU1hqtx5YyJ3pqBIjDYn_g__.3600.1275825600-620093554|uFtd-rvl4IUCi_nq217-PjIrhRM.");
            //string response = client.DownloadString("https://graph.facebook.com/oauth/access_token?type=client_cred&client_id=133028176710669&client_secret=4fb02ffbd4782a8eb2ab1724714a78a5");
            //string resp2 = client.DownloadString("https://graph.facebook.com/me?access_token=133028176710669|2.QU1hqtx5YyJ3pqBIjDYn_g__.3600.1275825600-620093554|watRICIu9uTn2K2IfYVElQ8Djyk.");

            webBrowser1.Navigate("https://graph.facebook.com/oauth/authorize?client_id=133028176710669&redirect_uri=http://skreeky.com/SWS&display=wap");
            //webBrowser1.Navigate("https://graph.facebook.com/oauth/authorize?client_id=133028176710669&redirect_uri=http://www.facebook.com/connect/login_success.html&type=user_agent&display=popup");
        }

        public class oAuthFacebook
        {
            public enum Method { GET, POST };
            public const string AUTHORIZE = "https://graph.facebook.com/oauth/authorize";
            public const string ACCESS_TOKEN = "https://graph.facebook.com/oauth/access_token";
            public const string CALLBACK_URL = "http://skreeky.com/SWS";

            private string _consumerKey = "";
            private string _consumerSecret = "";
            private string _token = "";

            #region Properties

            public string ConsumerKey
            {
                get
                {
                    if (_consumerKey.Length == 0)
                    {
                        _consumerKey = "133028176710669"; //Your application ID
                    }
                    return _consumerKey;
                }
                set { _consumerKey = value; }
            }

            public string ConsumerSecret
            {
                get
                {
                    if (_consumerSecret.Length == 0)
                    {
                        _consumerSecret = "4fb02ffbd4782a8eb2ab1724714a78a5"; //Your application secret
                    }
                    return _consumerSecret;
                }
                set { _consumerSecret = value; }
            }

            public string Token { get { return _token; } set { _token = value; } }

            #endregion

            /// <summary>
            /// Get the link to Facebook's authorization page for this application.
            /// </summary>
            /// <returns>The url with a valid request token, or a null string.</returns>
            public string AuthorizationLinkGet()
            {
                return string.Format("{0}?client_id={1}&redirect_uri={2}", AUTHORIZE, this.ConsumerKey, CALLBACK_URL);
            }

            /// <summary>
            /// Exchange the Facebook "code" for an access token.
            /// </summary>
            /// <param name="authToken">The oauth_token or "code" is supplied by Facebook's authorization page following the callback.</param>
            public void AccessTokenGet(string authToken)
            {
                this.Token = authToken;
                string accessTokenUrl = string.Format("{0}?client_id={1}&redirect_uri={2}&client_secret={3}&code={4}",
                ACCESS_TOKEN, this.ConsumerKey, CALLBACK_URL, this.ConsumerSecret, authToken);

                string response = WebRequest(Method.GET, accessTokenUrl, String.Empty);

                if (response.Length > 0)
                {
                    //Store the returned access_token
                    NameValueCollection qs = HttpUtility.ParseQueryString(response);

                    if (qs["access_token"] != null)
                    {
                        this.Token = qs["access_token"];
                    }
                }
            }

            /// <summary>
            /// Web Request Wrapper
            /// </summary>
            /// <param name="method">Http Method</param>
            /// <param name="url">Full url to the web resource</param>
            /// <param name="postData">Data to post in querystring format</param>
            /// <returns>The web server response.</returns>
            public string WebRequest(Method method, string url, string postData)
            {

                HttpWebRequest webRequest = null;
                StreamWriter requestWriter = null;
                string responseData = "";

                webRequest = System.Net.WebRequest.Create(url) as HttpWebRequest;
                webRequest.Method = method.ToString();
                webRequest.ServicePoint.Expect100Continue = false;
                webRequest.UserAgent = "[You user agent]";
                webRequest.Timeout = 20000;

                if (method == Method.POST)
                {
                    webRequest.ContentType = "application/x-www-form-urlencoded";

                    //POST the data.
                    requestWriter = new StreamWriter(webRequest.GetRequestStream());

                    try
                    {
                        requestWriter.Write(postData);
                    }
                    catch
                    {
                        throw;
                    }

                    finally
                    {
                        requestWriter.Close();
                        requestWriter = null;
                    }
                }

                responseData = WebResponseGet(webRequest);
                webRequest = null;
                return responseData;
            }

            /// <summary>
            /// Process the web response.
            /// </summary>
            /// <param name="webRequest">The request object.</param>
            /// <returns>The response data.</returns>
            public string WebResponseGet(HttpWebRequest webRequest)
            {
                StreamReader responseReader = null;
                string responseData = "";

                try
                {
                    responseReader = new StreamReader(webRequest.GetResponse().GetResponseStream());
                    responseData = responseReader.ReadToEnd();
                }
                catch
                {
                    throw;
                }
                finally
                {
                    webRequest.GetResponse().GetResponseStream().Close();
                    responseReader.Close();
                    responseReader = null;
                }

                return responseData;
            }
        }

        private void webBrowser1_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e)
        {
            if (e.Url.ToString().Contains("code="))
            {
                string code = e.Url.ToString().Substring(e.Url.ToString().IndexOf("code=") + 5);
                WebClient client = new WebClient();
                string response = client.DownloadString("https://graph.facebook.com/oauth/access_token?client_id=133028176710669&redirect_uri=http://skreeky.com/SWS&client_secret=4fb02ffbd4782a8eb2ab1724714a78a5&code=" + code);
                string access_token = response.Split('&')[0];
                string me = client.DownloadString("https://graph.facebook.com/me?" + access_token);
                string friends = client.DownloadString("https://graph.facebook.com/me/friends?" + access_token);     
                //https://graph.facebook.com/oauth/access_token?client_id=133028176710669&redirect_uri=http://skreeky.com/SWS&client_secret=4fb02ffbd4782a8eb2ab1724714a78a5&");
            }
        }

        private void webBrowser1_Navigated(object sender, WebBrowserNavigatedEventArgs e)
        {

        }
    }
}
