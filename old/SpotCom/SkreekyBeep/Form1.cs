using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Net;
using System.Net.Sockets;
using System.IO;
using System.Media;
using System.Threading;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Diagnostics;

namespace SkreekyBeep
{
    public partial class Form1 : Form
    {
        private TcpClient client;
        private Thread clientThread;
        private Thread infoThread;
        private string channel = "ALL";
        private bool reconnect = false;
        private int totalClients = 1;
        private int clientsWithinMyRadius = 1;
        private delegate void UpdateUIDelegate();

        public Form1()
        {
            InitializeComponent();
            notifyIcon1.Text = "Skreeky (connecting...)";
            ShowBalloonTip("Connecting to Skreeky network...");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Connect();
            Hide();
#if !DEBUG
            beepModeToolStripMenuItem.Checked = false;
            beepModeToolStripMenuItem.Visible = false;
            audioToolStripMenuItem.Visible = false;
            audioToolStripMenuItem.Checked = true;
#endif
        }

        private void Connect()
        {
            client = new TcpClient();
            client.BeginConnect("skreeky.com", 443, new AsyncCallback(EndConnect), null);
        }

        private void EndConnect(IAsyncResult result)
        {
            try
            {
                client.EndConnect(result);
                clientThread = new Thread(new ThreadStart(ClientThread));
                clientThread.Start();
                infoThread = new Thread(new ThreadStart(InfoThread));
                infoThread.Start();
            }
            catch
            {
                Disconnect();
                reconnect = true;
            }
        }

        private void InfoThread()
        {
            StreamWriter sw = new StreamWriter(client.GetStream());
            sw.WriteLine("HELO: SkreekyBeep,2");
            sw.Flush();
            try
            {
                while (client != null)
                {
                    //sw.WriteLine("INFO: 0,0,24000000,WAV,ALL,1");
                    sw.WriteLine("INFO: 0,0,24000000,WAV," + GetChannelName() + ",1");
                    sw.Flush();
                    Thread.Sleep(20000);
                }
            }
            catch
            {
                Disconnect();
                reconnect = true;
            }
        }

        private string GetChannelName()
        {
            return channel + (languageFilterToolStripMenuItem.Checked ? "-" + CultureInfo.CurrentCulture.TwoLetterISOLanguageName : "");
        }

        private void UpdateUI()
        {
            notifyIcon1.Text = "Skreeky " + "(channel: " + GetChannelName() + ", peers: " + clientsWithinMyRadius + ", total: " + totalClients + ")";
        }

        //private delegate void ShowBaloonTipDelegate(string message);

        private void ShowBalloonTip(string message)
        {
            notifyIcon1.ShowBalloonTip(1000, "Skreeky", message, ToolTipIcon.Info);
        }

        private void ClientThread()
        {
            StreamReader sr = new StreamReader(client.GetStream());
            try
            {
                while (client != null)
                {
                    string message = sr.ReadLine();
                    System.Diagnostics.Debug.WriteLine(message);
                    if (message.StartsWith("GOT:"))
                    {
                        //SystemSounds.Beep.Play();
                        if (beepModeToolStripMenuItem.Checked)
                        {
                            Console.Beep(880, 100);
                            System.Diagnostics.Debug.WriteLine(DateTime.Now.ToString() + " BEEP!");
                        }
                        if (audioToolStripMenuItem.Checked)
                        {
                            axWindowsMediaPlayer1.URL = message.Substring(5);
                        }
                    }
                    else if (message.StartsWith("STAT:"))
                    {
                        Match m = Regex.Match(message, @"STAT:\s*(\d+),(\d+),(.+),(\d+),(\d+)");
                        if (m.Success)
                        {
                            totalClients = int.Parse(m.Groups[1].Value);
                            clientsWithinMyRadius = int.Parse(m.Groups[2].Value);
                            this.Invoke(new UpdateUIDelegate(delegate()
                            {
                                UpdateUI();
                            }));
                        }
                    }
                    else if (message.StartsWith("HELO:"))
                    {
                        ShowBalloonTip("Connected (channel: " + GetChannelName() + ")");
                    }
                }
            }
            catch
            {
                Disconnect();
                reconnect = true;
            }
        }

        private void Disconnect()
        {
            try
            {
                client.Close();
            }
            catch
            {
            }
            client = null;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Disconnect();
            clientThread.Abort();
            infoThread.Abort();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void aLLToolStripMenuItem_CheckedChanged(object sender, EventArgs e)
        {
            ToolStripMenuItem item = (ToolStripMenuItem)sender;
            if (item.Checked)
            {
                channel = item.Text;
                foreach (ToolStripMenuItem i in channelToolStripMenuItem.DropDownItems)
                {
                    if (item != i)
                    {
                        i.Checked = false;
                    }
                }
                if (channel == "ALL-en" ||
                    channel == "ALL-ko" ||
                    channel.StartsWith("ALL-"))
                {
                    languageFilterToolStripMenuItem.Checked = false;
                }
                UpdateUI();
            }
        }

        private void timerReconnect_Tick(object sender, EventArgs e)
        {
            if (reconnect && client == null)
            {
                timerReconnect.Stop();
                try
                {
                    client = null;
                    Thread.Sleep(20000);
                    Connect();
                    reconnect = false;
                }
                finally
                {
                    timerReconnect.Start();
                }
            }
        }

        private void languageFilterToolStripMenuItem_CheckedChanged(object sender, EventArgs e)
        {
            UpdateUI();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowBalloonTip("Going to www.skreeky.com...");
            Process.Start("http://skreeky.com");
        }
    }
}
