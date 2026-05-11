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
using System.Collections.Generic;
using System.Net.Sockets;
using System.IO;
using System.Threading;
using System.Text;

public partial class skreeky2 : System.Web.UI.Page
{
    private static Dictionary<string, TcpClient> cache = new Dictionary<string,TcpClient>();

    protected void Page_Load(object sender, EventArgs e)
    {
        string id = Request["id"];
        string command = Request["command"];
        if (command != null && id != null)
        {
            // Prepare response
            Response.Expires = 0;
            Response.Buffer = false;
            Response.BufferOutput = false;
            Response.Clear();

            // Connect
            TcpClient client;
            if (cache.ContainsKey(id))
            {
                client = cache[id];
            }
            else
            {
                client = new TcpClient("skreeky.com", 443);
                cache.Add(id, client);
            }

            StreamWriter sw = new StreamWriter(client.GetStream());
//            StreamReader sr = new StreamReader(client.GetStream());
            //using (StreamWriter sw = new StreamWriter(client.GetStream()))
            {
                sw.WriteLine(command);
                sw.Flush();
                int counter = 0;
                //using (StreamReader sr = new StreamReader(client.GetStream()))
                {
                    //sr.BaseStream.ReadTimeout = 5000;
                    DateTime lastData = DateTime.Now;
                    try
                    {
                        while (true)
                        {
                            if (client.GetStream().DataAvailable)
                            {
                                lastData = DateTime.Now;
                                //byte data = (byte)client.GetStream().ReadByte();
                                byte[] data = new byte[100];
                                int len = client.GetStream().Read(data, 0, data.Length);
                                string temp = Encoding.ASCII.GetString(data, 0, len);
                                Response.Write(temp.Replace(@"\n", @"<br/>\n"));
                                Response.Flush();
                                counter += len;
                            }
                            else
                            {
                                Thread.Sleep(100);
                                if (DateTime.Now.Subtract(lastData).TotalSeconds > 5)
                                {
                                    break;
                                }
                                //if (!client.GetStream().DataAvailable)
                                //{
                                //    break;
                                //}
                            }
                            /*
                            string temp = sr.ReadLine();
                            if (temp == null)
                            {
                                break;
                            }
                            Response.Write(temp);
                            Response.Write("<br/>");
                            Response.Flush();
                            */
                        }
                        Response.Write("<br/>");
                        Response.Write(counter.ToString());
                        Response.Flush();
                    }
                    catch
                    {
                    }
                }
            }
            //client.Close();

            Response.End();
        }
    }
}
