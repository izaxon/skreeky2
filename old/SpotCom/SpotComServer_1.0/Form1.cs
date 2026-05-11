using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Messaging;
using System.Threading;

namespace Skreeky
{
    public partial class Form1 : Form
    {
        private SpotComServer server = new SpotComServer(Properties.Settings.Default.ServerPort);
        private MessageQueue queue;
        private string QUEUE_NAME = Properties.Settings.Default.QueueName;
        private Queue<string> internalQueue = new Queue<string>();
        private Thread messageHandlerThread;

        public Form1()
        {
            InitializeComponent();

            Text += " " + System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;

            if (!MessageQueue.Exists(QUEUE_NAME))
            {
                MessageQueue.Create(QUEUE_NAME);
            }
            queue = new MessageQueue(QUEUE_NAME);
            queue.Formatter = new XmlMessageFormatter( new string[] { "System.String" });
            
            messageHandlerThread = new Thread(new ThreadStart(this.MessageQueueHandler));
            messageHandlerThread.Start();

            Logger.LogFilePath = Properties.Settings.Default.LogFile;
            Logger.Log(1000, "Starting SpotCom Server " + System.Reflection.Assembly.GetExecutingAssembly().GetName().Version, Logger.Severity.Information);
            Logger.Log(1005, "Port = " + Properties.Settings.Default.ServerPort, Logger.Severity.Information);
            Logger.LogLevel = (Logger.Severity)Properties.Settings.Default.LogLevel;

            server.LogEvent += new SpotComServer.LogEventDelegate(server_LogEvent);
            server.Start();
        }

        void server_LogEvent(string message)
        {
            Logger.Log(1004, "Server message: " + message, Logger.Severity.Information);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            checkBoxRunning.Checked = false;

            messageHandlerThread = null;
            queue.Send(null);
            queue.Close();
            queue = null;
            server.Stop();
            server = null;

            Logger.Log(1001, "Exiting SpotCom Server", Logger.Severity.Information);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            checkBoxRunning.Checked = true;
            labelConnectionsCount.Text = server.Connections.ToString();
            UpdateClientsList();
        }

        private void UpdateClientsList()
        {
            try
            {
                dataSetClients.Clear();
                foreach (SpotComServer.ClientInfo ci in server.Clients.ToArray())
                {
                    try
                    {
                        dataSetClients.DataTableClients.AddDataTableClientsRow(ci.Name, ci.IpAddress, ci.Platform, ci.Version.ToString(), ci.ChannelFilter, ci.Radius);
                    }
                    catch
                    {
                    }
                }
            }
            catch(Exception ex)
            {
                // TODO:
                Logger.Log(1006, ex.Message, Logger.Severity.Warning);
            }
        }

        private void MessageQueueHandler()
        {
            while (messageHandlerThread != null)
            {
                try
                {
                    System.Messaging.Message msg = queue.Receive();
                    if (msg != null)
                    {
                        string message = msg.Body as string;
                        server.Enqueue(new AudioMessage(Properties.Settings.Default.BaseUrl + message));
                        System.Diagnostics.Debug.WriteLine("Message:" + message);
                        Logger.Log(1002, "Got new message: " + message, Logger.Severity.Debug);
                    }
                }
                catch
                {
                }
            }
        }

        private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new FormSettings().ShowDialog();
            Properties.Settings.Default.Save();
        }

        private void timerStat_Tick(object sender, EventArgs e)
        {
            server.Enqueue(new AudioMessage(server.Connections));
            Logger.Log(1003, "STAT sent to clients", Logger.Severity.Debug);
        }
    }
}
