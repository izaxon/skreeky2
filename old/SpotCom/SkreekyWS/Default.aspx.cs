using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net;

namespace SkreekyWS
{
    public partial class _Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //string code = Request["code"];
            //Response.Write(code);
            //Response.End();

            string code = Request.QueryString["code"]; //Facebooks sends the user back to our domain with the code parameter
            string access_token = Request.QueryString["access_token"];

            if (code != null)
            {
                string clientId = "133028176710669"; //This is Application Id
                string redUrl = "http://skreeky.com/SWS"; //this needs to be the same as the redirect_uri above

                string clientSecret = "4fb02ffbd4782a8eb2ab1724714a78a5"; //This is the Application Secret
                string url = "https://graph.facebook.com/oauth/access_token?"; //The authorization url

                string fullUrl = url + "client_id=" + clientId + "&redirect_uri=" + redUrl + "&client_secret=" + clientSecret + "&code=" + code;

                Response.Redirect(fullUrl);
                //Response.Write(fullUrl);
                //Response.End();
                return;

                WebClient wc = new WebClient();
                string result = wc.DownloadString(fullUrl);
                //result will be something like this
                //access_token=2139407|2.UunD_e22Be5nhiaJQ__.36894400-58747.&expires=5321
                //So we need to brake it up

                result = result.Replace("access_token=", "");
                string accessToken = result.Substring(0, result.IndexOf("&"));

                Response.Write(accessToken);
                Response.End();
            }
            else if (access_token != null)
            {
                string url = "https://graph.facebook.com/me/friends?" + access_token.Split('&')[0];
                Response.Redirect(url);
            }
        }
    }
}
