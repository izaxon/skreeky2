using System;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Threading;

public partial class _Default : System.Web.UI.Page 
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Response.Buffer = false;
        Response.BufferOutput = false;
        Response.Clear();

        for (int n = 0; n < 10; n++)
        {
            Response.Write(DateTime.Now.ToString());
            Response.Write("<br/>");
            //Response.Output.Write(DateTime.Now.ToString());
            //Response.Output.Write("<br/>");
            Response.Flush();
            Thread.Sleep(1000);
        }
        Response.End();
    }
}
