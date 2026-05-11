using System;
using System.Collections;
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
using System.Net.Sockets;
using System.IO;
using System.Threading;
using System.Diagnostics;

public partial class skreeky : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string command = Request["command"];
        if (command == null)
        {
            command = "HELO: joh,9";
        }
        if (command != null)
        {
            // Prepare response
            Response.Expires = 0;
            Response.Buffer = false;
            Response.BufferOutput = false;
            Response.Clear();

            // Connect
            TcpClient client = new TcpClient("skreeky.com", 443);
            //StreamWriter sw = new StreamWriter(client.GetStream());
            //StreamReader sr = new StreamReader(client.GetStream());

#if true
            using (StreamWriter sw = new StreamWriter(client.GetStream()))
            {
                sw.WriteLine(command);
                sw.Flush();
                using (StreamReader sr = new StreamReader(client.GetStream()))
                {
                    sr.BaseStream.ReadTimeout = 5000;
                    try
                    {
                        while (true)
                        {
                            string temp = sr.ReadLine();
                            if (temp == null)
                            {
                                break;
                            }
                            Response.Write(temp);
                            Response.Write("<br/>");
                            Response.Flush();
                        }
                    }
                    catch
                    {
                    }
                }
            }
#else
            AutoResetEvent ready = new AutoResetEvent(false);
            new Thread(new ThreadStart(delegate()
                {
                    StreamReader sr = new StreamReader(client.GetStream());
                    // Return any response
                    DateTime start = DateTime.Now;
                    while (DateTime.Now.Subtract(start).TotalSeconds < 10)
                    {
                        if (sr.Peek() != -1)
                        {
                            char ch = (char)sr.Read();
                            Response.Write(ch);
                            Response.Flush();
                            Debug.Write(ch);
                        }
                        else
                        {
                            Thread.Sleep(50);
                        }
                    }
                    sr.Close();
                    ready.Set();
                })).Start();

            //Response.Write("<br/>middle<br/>");
            //new Thread(new ThreadStart(delegate()
            {
                StreamWriter sw = new StreamWriter(client.GetStream());
                //Thread.Sleep(1000);
                // Send command
                sw.WriteLine(command);
                sw.Flush();
                //Thread.Sleep(1000);
                //// Send command
                //sw.WriteLine(command);
                //sw.Flush();
                //Thread.Sleep(1000);
                //// Send command
                //sw.WriteLine(command);
                //sw.Flush();
                //sw.Close();
            }//)).Start();
            //Response.Write("<br/>bottom<br/>");

            ready.WaitOne();
#endif
            //Response.Write("<br/>end<br/>");
            //sw.Close();
            //sr.Close();
            client.Close();

            Response.End();
        }
    }
}
