using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Net;
using System.IO;

namespace Skreeky
{
    public partial class FormWebBrowser : Form
    {
        public List<string> FacebookFriendIDs = new List<string>();
        public string FacebookID = "";
        private string code = "";
        private string access_token = "";
        private const string REDIRECT_URI = "http://skreeky.com/SWS"; //"fbconnect://success";	//"http://skreeky.com/SWS";
        private const string CANCEL_URI = "fbconnect:cancel";
        private const string DISPLAY_STRING = "scope=publish_stream&display=wap";
        //private const string DISPLAY_STRING = "display=wap";
        private const string CLIENT_ID = "133028176710669";
        private const string CLIENT_SECRET = "4fb02ffbd4782a8eb2ab1724714a78a5";

        public FormWebBrowser()
        {
            InitializeComponent();
        }

        private void FormWebBrowser_Load(object sender, EventArgs e)
        {
            Uri uri = new Uri(string.Format("https://graph.facebook.com/oauth/authorize?client_id={0}&redirect_uri={1}&{2}", CLIENT_ID, REDIRECT_URI, DISPLAY_STRING));
            //webBrowser1.Navigate(new Uri("https://graph.facebook.com/oauth/authorize?client_id=133028176710669&redirect_uri=http://skreeky.com/SWS&display=wap"));
            //webBrowser1.Navigate(new Uri("https://graph.facebook.com/oauth/authorize?client_id=133028176710669&redirect_uri=https://graph.facebook.com/oauth/access_token&display=touch"));
            //webBrowser1.Navigate(new Uri("https://graph.facebook.com/oauth/authorize?client_id=133028176710669&redirect_uri=http://localhost:54635&display=touch"));
            //webBrowser1.Navigate(new Uri("https://graph.facebook.com/oauth/authorize?client_id=133028176710669&redirect_uri=http://skreeky.com/SWS&display=wap"));
            webBrowser1.Navigate(uri);
        }

        private void webBrowser1_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e)
        {
            //System.Diagnostics.Debug.WriteLine(e.Url.ToString());
            //System.Diagnostics.Debug.WriteLine("=");

            /*
            try
            {
                string url = e.Url.ToString();
                System.Diagnostics.Debug.WriteLine(url);
                if (url.Contains(REDIRECT_URI))
                {
                    if (url.Contains("error_reason"))
                    {
                        // error...
                        code = "";
                    }
                    else
                    {
                        code = e.Url.ToString().Substring(e.Url.ToString().IndexOf("code=") + 5);
                    }
                    Close();
                }
                else if (url.Contains(CANCEL_URI))
                {
                    code = "";
                    Close();
                }
            }
            catch
            {
                code = "";
                Close();
            }
            */
            // TODO: use the following?
            //    public static final String REDIRECT_URI = "fbconnect://success";	//"http://skreeky.com/SWS";//
            //    public static final String CANCEL_URI = "fbconnect:cancel";
            /*    static final String DISPLAY_STRING = "display=touch";
            
        public boolean shouldOverrideUrlLoading(WebView view, String url) {
            Log.d("Facebook-WebView", "Redirect URL: " + url);
            if (url.startsWith(Facebook.REDIRECT_URI)) {
                Bundle values = Util.parseUrl(url);
                String error = values.getString("error_reason");
                if (error == null) {
                    mListener.onComplete(values);
                } else {
                    mListener.onFacebookError(new FacebookError(error));
                }
                FbDialog.this.dismiss();
                return true;
            } else if (url.startsWith(Facebook.CANCEL_URI)) {
                mListener.onCancel();
                FbDialog.this.dismiss();
                return true;
            } else if (url.contains(DISPLAY_STRING)) {
                return false;
            }
            // launch non-dialog URLs in a full browser
            getContext().startActivity(
                    new Intent(Intent.ACTION_VIEW, Uri.parse(url))); 
            return true;
        }
*/
            if (e.Url.ToString().Contains("code="))
            {
                code = e.Url.ToString().Substring(e.Url.ToString().IndexOf("code=") + 5);
                Close();
                //string code = e.Url.ToString().Substring(e.Url.ToString().IndexOf("code=") + 5);
                //string response = DownloadString("https://graph.facebook.com/oauth/access_token?client_id=133028176710669&redirect_uri=http://skreeky.com/SWS&client_secret=4fb02ffbd4782a8eb2ab1724714a78a5&code=" + code);
                //string access_token = response.Split('&')[0];
                //string me = DownloadString("https://graph.facebook.com/me?" + access_token);
                //string friends = DownloadString("https://graph.facebook.com/me/friends?" + access_token);
                //FacebookID = me;
                //foreach (string friend in friends.Split(','))
                //{
                //    FacebookFriendIDs.Add(friend);
                //}
                //Close();
            }
        }

        private void webBrowser1_Navigated(object sender, WebBrowserNavigatedEventArgs e)
        {
            //string html = "webBrowser1.DocumentText";
        }

        private void timerTimeout_Tick(object sender, EventArgs e)
        {
 // TODO: put back?           Close();
        }

        private string DownloadString(string url)
        {
            HttpWebRequest httpRequest = (HttpWebRequest)WebRequest.Create(url);
            httpRequest.Credentials = CredentialCache.DefaultCredentials;
            HttpWebResponse httpResponse = (HttpWebResponse)httpRequest.GetResponse();
            System.IO.Stream dataStream = httpResponse.GetResponseStream();
            System.IO.StreamReader streamReader = new System.IO.StreamReader(dataStream);
            string ret = streamReader.ReadToEnd();
            streamReader.Close();
            httpResponse.Close();
            return ret;
        }

        /// <summary>
        /// Uses facebook "code" to retrieve facebook access token, my facebook ID and friends list.
        /// </summary>
        /// <returns>True if successful.</returns>
        public bool RetrieveFacebookData(string facebookCode)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                Hide();
                FacebookID = "";
                FacebookFriendIDs.Clear();
                string response = DownloadString(string.Format("https://graph.facebook.com/oauth/access_token?client_id={0}&redirect_uri=http://skreeky.com/SWS&client_secret={1}&code={2}", CLIENT_ID, CLIENT_SECRET, facebookCode));
                access_token = response.Split('&')[0];
                string me = DownloadString("https://graph.facebook.com/me?" + access_token);
                string friends = DownloadString("https://graph.facebook.com/me/friends?" + access_token);
                FacebookID = System.Text.RegularExpressions.Regex.Match(me, "\"id\":\"(.+?)\"").Groups[1].Value;
                System.Text.RegularExpressions.MatchCollection mc = System.Text.RegularExpressions.Regex.Matches(friends, "\"id\":\"(.+?)\"");
                foreach (System.Text.RegularExpressions.Match m in mc)
                {
                    FacebookFriendIDs.Add(m.Groups[1].Value);
                }
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        /// <summary>
        /// Posts facebook wall message.
        /// </summary>
        /// <returns>True if successful.</returns>
        public bool PostWallMessage(string facebookCode, string message)
        {
            string response = DownloadString("https://api.facebook.com/method/stream.publish?" + access_token + "&message=" + message);
            if (response.Contains("<error_code>"))
            {
                return false;
            }
            else
            {
                return true;
            }
            //string url = "https://graph.facebook.com/me/feed?access_token={0}";
            //string accessUrl = String.Format(url, access_token);
            ////return PostHttpMessage("message=" + message, accessUrl);
            //return PostHttpMessage("access_token=" + access_token + "&message=fungerar", "https://graph.facebook.com/me/feed");
            ////string json = "{\"name\":\"Facebook iPhone SDK\",\"href\":\"http://developers.facebook.com/connect.php?tab=iphone\",\"caption\":\"Caption\",\"description\":\"Description\",\"media\":[{\"type\":\"image\",\"src\":\"http://img40.yfrog.com/img40/5914/iphoneconnectbtn.jpg\",\"href\":\"http://developers.facebook.com/connect.php?tab=iphone/\"}],\"properties\":{\"another link\":{\"text\":\"Facebook home page\",\"href\":\"http://www.facebook.com\"}}}";
            ////return PostHttpMessage(json, accessUrl);
        }

        private static bool PostHttpMessage(string body, string url)
        {
            try
            {
                HttpWebRequest restRequest;
                restRequest = (HttpWebRequest)WebRequest.Create(url);
                restRequest.Method = "POST";
                byte[] msg = Encoding.UTF8.GetBytes(body);
                restRequest.ContentLength = msg.Length;
                Stream postStream = restRequest.GetRequestStream();
                postStream.Write(msg, 0, msg.Length);
                postStream.Close();
//                string resp = new StreamReader(restRequest.GetResponse().GetResponseStream()).ReadToEnd();
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Gets stored facebook "code".
        /// </summary>
        public string Code
        {
            get
            {
                return code;
            }
        }

        private void webBrowser1_Navigating(object sender, WebBrowserNavigatingEventArgs e)
        {
            /*
            if (e.Url.ToString().Contains("code="))
            {
                code = e.Url.ToString().Substring(e.Url.ToString().IndexOf("code=") + 5);
                Close();
            }*/
/*            if (e.Url.ToString().StartsWith("https://ssl.facebook.com/connect/uiserver.php"))
            {
                Hide();
            }
            System.Diagnostics.Debug.WriteLine("\nNavigating to " + e.Url);*/
        }
    }
}