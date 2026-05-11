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
using System.Net.Sockets;
using System.Net.Mail;

namespace SkreekyRemoteMonitor
{
    public partial class Form1 : Form
    {
        private TcpClient client;
        private bool emailSent = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Interval = Properties.Settings.Default.Interval_ms;
            try
            {
                ConnectToServer();
            }
            catch
            {
            }
        }

        private void ConnectToServer()
        {
            try
            {
                client = new TcpClient();
                client.BeginConnect(Properties.Settings.Default.SkreekyServer, Properties.Settings.Default.SmtpPort, new AsyncCallback(EndConnect), null);
            }
            catch (Exception ex)
            {
                // TODO: handle
            }
        }

        private void EndConnect(IAsyncResult result)
        {
            try
            {
                client.EndConnect(result);
                StreamReader sr = new StreamReader(client.GetStream());
                StreamWriter sw = new StreamWriter(client.GetStream());
                sw.WriteLine("HELO: RemoteMonitor,1");
                sw.Flush();
                System.Threading.Thread.Sleep(1000);
                if (sr.Peek() == -1) throw new Exception("No welcome");
                string welcome = sr.ReadLine();
                System.Threading.Thread.Sleep(1000);
                if (sr.Peek() == -1) throw new Exception("No HELO (" + welcome + ")");
                string helo = sr.ReadLine();
                System.Threading.Thread.Sleep(1000);
                if (sr.Peek() == -1) throw new Exception("No STAT (" + helo + ")");
                string stat = sr.ReadLine();
                sw.WriteLine("QUIT");
                client.Client.Disconnect(true);
                client.Close();
                emailSent = false;
            }
            catch (Exception ex)
            {
                if (!emailSent)
                {
                    SmtpClient smtp = new SmtpClient(Properties.Settings.Default.SmtpServer, Properties.Settings.Default.SmtpPort);
                    smtp.Send(Properties.Settings.Default.From, Properties.Settings.Default.To, "Skreeky server failure", ex.Message);
                    emailSent = true;
                }
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Properties.Settings.Default.Save();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            propertyGrid1.SelectedObject = Properties.Settings.Default;
        }
    }
}
