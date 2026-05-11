using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Messaging;
using System.Threading;
using System.Deployment.Application;
using System.IO;
using System.Drawing.Imaging;

// 1.1.3.95: database logging
// 1.1.3.96: database logging when UseDatabase is True otherwise file output
// 1.1.3.97: no channel leaks from "ALL-xx" to "ALL", only exact matches allowed anymore
// 1.1.3.102: HOTLINE channel removed, using standard channel, med WinMo,6-MSG-infomeddelande
// 1.1.4.104: prepared for facebook channels
// 1.1.4.105: facebook debugged 
// 1.1.4.106: buggfix, username was not retrieved properly (facebook, "http://..." was included in the string
// 1.1.4.112: sent/received counters, upgrade info message (WinMo), no peers info message
// 1.1.5.114: "BLCK:" (block counter support added)
// 1.2.6.116: VS2010, .NET 4, Parallel.ForEach, Photo (FOTO:) support
// 1.2.6.117: Text chat message (TEXT:) support
// 1.2.6.118: purging all messages from queue at startup (to avoid ffmpeg failures due to a full queue)
// 1.2.6.119: IMG: command added, sent when photo arrives within user radius (on any matching or non-matching channel)
namespace Skreeky
{
    public partial class Form1 : Form
    {
        private SpotComServer server = new SpotComServer(Properties.Settings.Default.ServerPort, Properties.Settings.Default.ServerPort2);
        private MessageQueue queue;
        private string QUEUE_NAME = Properties.Settings.Default.QueueName;
        private Queue<string> internalQueue = new Queue<string>();
        private Thread messageHandlerThread;
        private Compressor compressor;
        private int fileCount = 0;
        private int fileCountLastMinute = 0;
        private int lastFileCount = 0;
        private DateTime minute = DateTime.MinValue;
        private DateTime startTime;
        private int photoFileCount = 0;
        private int photoFileCountLastMinute = 0;
        private int lastPhotoFileCount = 0;
        private DateTime photoMinute = DateTime.MinValue;

        public Form1()
        {
            InitializeComponent();

            Text += " " + System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;

            startTime = DateTime.Now;

            compressor = new Compressor(Path.Combine(Application.StartupPath, "lame.exe"), Path.Combine(Application.StartupPath, "ffmpeg.exe"));

            if (!MessageQueue.Exists(QUEUE_NAME))
            {
                MessageQueue.Create(QUEUE_NAME);
            }
            queue = new MessageQueue(QUEUE_NAME);
            queue.Formatter = new XmlMessageFormatter( new string[] { "System.String" });
            queue.Purge();
            
            messageHandlerThread = new Thread(new ThreadStart(this.MessageQueueHandler));
            messageHandlerThread.Start();

            Logger.LogFilePath = Properties.Settings.Default.LogFile;
            try
            {
                Logger.Log(1000, "Starting SpotCom Server " + System.Reflection.Assembly.GetExecutingAssembly().GetName().Version, Logger.Severity.Information);
                Logger.Log(1005, "Port = " + Properties.Settings.Default.ServerPort, Logger.Severity.Information);
                Logger.LogLevel = (Logger.Severity)Properties.Settings.Default.LogLevel;
            }
            catch
            {
                Logger.LogLevel = Logger.Severity.Fatal;
            }

            try
            {
                server.Rules = RuleCollection.Load(Properties.Settings.Default.RulesFile);
            }
            catch
            {
            }
            server.Rules.Add(new Rule("1", 57.7012, 11.9751, 20000, "CH2", new Task(Task.TaskType.SendMessage, "Välkommen västgöte!"), null, 
                new Task(Task.TaskType.SendAd, "http://goteborg.se"), null));
            server.Rules.Add(new Rule("2", 37.620028, 126.810026, 800000, "ALL", null, null, null, new Task(Task.TaskType.SendMessage, "Left Korea?")));
            //server.Rules.Save(Properties.Settings.Default.RulesFile);
            Task.server = server;   // TODO:change?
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
            labelMsgPerMin.Text = fileCountLastMinute.ToString();
            UpdateClientsList();
            Logger.Log(1009, "Connections = " + server.Connections, Logger.Severity.Information);
            if (server.Connections > 20)
            {
                timer1.Interval = 60000;    // 60s
            }
            else
            {
                timer1.Interval = 10000;    // 10s
            }
        }

        private void UpdateClientsList()
        {
            try
            {
                dataSetClients.Clear();
                foreach (ClientInfo ci in server.Clients.ToArray())
                {
                    try
                    {
                        dataSetClients.DataTableClients.AddDataTableClientsRow(ci.Name, ci.IpAddress, ci.Platform, ci.Version.ToString(), ci.ChannelFilter, ci.Radius, ci.Latitude, ci.Longitude);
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

                        if (message.StartsWith("photo_"))
                        {
                            photoFileCount++;
                            if (DateTime.Now.Subtract(minute) < TimeSpan.FromMinutes(1))
                            {
                                photoFileCountLastMinute++;
                            }
                            else
                            {
                                photoFileCountLastMinute = 0;
                                photoMinute = DateTime.Now;
                            }

                            // TODO: convert file to png?
                            string inputPhotoFilename = Path.Combine(Properties.Settings.Default.AudioFilesPath, message);
                            string outputPngFilename = Path.Combine(Properties.Settings.Default.AudioFilesPath, Path.GetFileNameWithoutExtension(inputPhotoFilename) + ".jpg");
                            if (!message.ToUpper().EndsWith(".JPG"))
                            {
                                try
                                {
                                    using (Bitmap bmp = new Bitmap(inputPhotoFilename))
                                    {
                                        bmp.Save(outputPngFilename, ImageFormat.Jpeg);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Logger.Log(1014, "Photo file conversion error: " + inputPhotoFilename + "," + outputPngFilename + " (" + ex.Message + ").", Logger.Severity.Error);
                                }
                            }
                            AudioMessage photoMsg = new AudioMessage(Properties.Settings.Default.BaseUrl + message);
                            photoMsg.Type = AudioMessage.MessageType.Photo;
                            server.Enqueue(photoMsg);
                        }
                        else
                        {
                            // TODO: split message according to filename|latitude|longitude|filter|username
                            fileCount++;
                            if (DateTime.Now.Subtract(minute) < TimeSpan.FromMinutes(1))
                            {
                                fileCountLastMinute++;
                            }
                            else
                            {
                                fileCountLastMinute = 0;
                                minute = DateTime.Now;
                            }
                            if (Properties.Settings.Default.UseCompressor)
                            {
                                string fileExt = message.ToUpper();
                                bool useFFMPEG = Properties.Settings.Default.UseFFMPEG;
                                if (fileExt.EndsWith(".WAV") || (fileExt.EndsWith(".3GP") && useFFMPEG))  // WAV/3GP => MP3
                                {
                                    string inputAudioFilename = Path.Combine(Properties.Settings.Default.AudioFilesPath, message);
                                    string outputMp3Filename = Path.Combine(Properties.Settings.Default.AudioFilesPath, Path.GetFileNameWithoutExtension(inputAudioFilename) + ".mp3");
                                    // TODO: send message at the same time as compression has started?
                                    if (useFFMPEG)
                                    {
                                        if (compressor.CompressFFMPEG(inputAudioFilename, outputMp3Filename))
                                        {
                                            server.Enqueue(new AudioMessage(Properties.Settings.Default.BaseUrl + Path.GetFileName(outputMp3Filename)));
                                        }
                                        else
                                        {
                                            Logger.Log(1010, "Compression (ffmpeg) error: " + inputAudioFilename + "," + outputMp3Filename, Logger.Severity.Error);
                                        }
                                    }
                                    else
                                    {
                                        if (compressor.Compress(inputAudioFilename, outputMp3Filename))
                                        {
                                            server.Enqueue(new AudioMessage(Properties.Settings.Default.BaseUrl + Path.GetFileName(outputMp3Filename)));
                                        }
                                        else
                                        {
                                            Logger.Log(1010, "Compression (lame) error: " + inputAudioFilename + "," + outputMp3Filename, Logger.Severity.Error);
                                        }
                                    }
                                }
                                else
                                {
                                    server.Enqueue(new AudioMessage(Properties.Settings.Default.BaseUrl + message));
                                }
                            }
                            else
                            {
                                server.Enqueue(new AudioMessage(Properties.Settings.Default.BaseUrl + message));
                            }
                        }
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
            Logger.LogFilePath = Properties.Settings.Default.LogFile;
            Logger.LogLevel = (Logger.Severity)Properties.Settings.Default.LogLevel;
        }

        private void timerStat_Tick(object sender, EventArgs e)
        {
            server.Enqueue(new AudioMessage(server.Connections));
            Logger.Log(1003, "STAT sent to clients", Logger.Severity.Debug);
        }

        private void dataGridViewClients_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            DataSetClients.DataTableClientsRow row = dataSetClients.DataTableClients.Rows[e.RowIndex] as DataSetClients.DataTableClientsRow;
            System.Diagnostics.Process.Start(string.Format("http://maps.google.com/maps?f=q&hl=en&q={0},{1}", row.Latitude.ToString().Replace(",", "."), row.Longitude.ToString().Replace(",", ".")), "");
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void sendMessageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormSendMessage dlg = new FormSendMessage();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                server.Enqueue(AudioMessage.FromMessage(dlg.MessageText, 0.0, 0.0));
            }
        }

        private void checkForUpdatesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            InstallUpdateSyncWithInfo();
        }

        private void InstallUpdateSyncWithInfo()
        {
            UpdateCheckInfo info = null;

            if (ApplicationDeployment.IsNetworkDeployed)
            {
                ApplicationDeployment ad = ApplicationDeployment.CurrentDeployment;

                try
                {
                    info = ad.CheckForDetailedUpdate();

                }
                catch (DeploymentDownloadException dde)
                {
                    MessageBox.Show("The new version of the application cannot be downloaded at this time. \n\nPlease check your network connection, or try again later. Error: " + dde.Message);
                    return;
                }
                catch (InvalidDeploymentException ide)
                {
                    MessageBox.Show("Cannot check for a new version of the application. The ClickOnce deployment is corrupt. Please redeploy the application and try again. Error: " + ide.Message);
                    return;
                }
                catch (InvalidOperationException ioe)
                {
                    MessageBox.Show("This application cannot be updated. It is likely not a ClickOnce application. Error: " + ioe.Message);
                    return;
                }

                if (info.UpdateAvailable)
                {
                    Boolean doUpdate = true;

                    if (!info.IsUpdateRequired)
                    {
                        DialogResult dr = MessageBox.Show("An update is available. Would you like to update the application now?", "Update Available", MessageBoxButtons.OKCancel);
                        if (!(DialogResult.OK == dr))
                        {
                            doUpdate = false;
                        }
                    }
                    else
                    {
                        // Display a message that the app MUST reboot. Display the minimum required version.
                        MessageBox.Show("This application has detected a mandatory update from your current " +
                            "version to version " + info.MinimumRequiredVersion.ToString() +
                            ". The application will now install the update and restart.",
                            "Update Available", MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }

                    if (doUpdate)
                    {
                        try
                        {
                            ad.Update();
                            MessageBox.Show("The application has been upgraded, and will now restart.");
                            Application.Restart();
                        }
                        catch (DeploymentDownloadException dde)
                        {
                            MessageBox.Show("Cannot install the latest version of the application. \n\nPlease check your network connection, or try again later. Error: " + dde);
                            return;
                        }
                    }
                }
            }
        }

        private void timerStatHTML_Tick(object sender, EventArgs e)
        {
            if (Properties.Settings.Default.StatisticsOn)
            {
                Logger.Log(1003, "Saving statistics HTML page", Logger.Severity.Debug);
                try
                {
                    string html = "<html>\n<head>\n<meta http-equiv=\"refresh\" content=\"60\" />\n<title>Skreeky Statistics</title>\n</head>\n<body>\n";
                    html += "Start time: " + startTime.ToString("yyyy-MM-dd HH:mm") + "</br>\n"; 
                    html += "Report time: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") + "</br>\n";
                    TimeSpan uptime = DateTime.Now - startTime;
                    html += "Uptime: " + uptime.TotalHours.ToString("0.0") + " hours</br>\n";
                    html += "Number of users: " + server.Connections + "</br>\n";
                    html += "Total files: " + fileCount + "</br>\n";
                    html += "Files/minute: " + (fileCount / uptime.TotalMinutes).ToString("0.0") + "</br>\n";
                    html += "Total photos: " + photoFileCount + "</br>\n";
                    html += "Photos/hour: " + (photoFileCount / uptime.TotalHours).ToString("0.0") + "</br>\n";
                    html += "</body>\n</html>\n";
                    StreamWriter sw = new StreamWriter(Properties.Settings.Default.StatisticsPath);
                    sw.WriteLine(html);
                    sw.Close();
                }
                catch (Exception ex)
                {
                    Logger.Log(1011, "Statistics file write error: " + ex.Message, Logger.Severity.Error);
                }
            }
        }

        private void timerStat2_Tick(object sender, EventArgs e)
        {
            // Save clients data in file
            try
            {
                if (Properties.Settings.Default.StatisticsOn)
                {
                    if (Properties.Settings.Default.UseDatabase)
                    {
                        try
                        {
                            using (SkreekyDataClassesDataContext context = new SkreekyDataClassesDataContext(Properties.Settings.Default.SkreekyDatabaseConnectionString))
                            {
                                foreach (ClientInfo ci in server.Clients.ToArray())
                                {
                                    Client c = new Client();
                                    c.ChannelFilter = ci.ChannelFilter;
                                    c.ClientName = ci.Name;
                                    c.DeviceID = ci.DeviceID;
                                    c.FileType = (byte)ci.FileType;
                                    c.Latitude = ci.Latitude;
                                    c.Longitude = ci.Longitude;
                                    c.Platform = ci.Platform;
                                    c.RadiusInMeters = ci.Radius;
                                    c.Timestamp = DateTime.UtcNow;
                                    c.Version = (byte)ci.Version;
                                    context.Clients.InsertOnSubmit(c);
                                }
                                context.SubmitChanges();
                            }
                        }
                        catch (Exception ex)
                        {
                            // TODO: System.Diagnostics.EventLog.WriteEntry();
                        }
                    }
                    else
                    {
                        server.Clients.Save(Path.Combine(Properties.Settings.Default.FileStatisticsPath, DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt"));
                    }
                    server.Clients.Save(Properties.Settings.Default.StatisticsPath2);
                }
            }
            catch (Exception ex)
            {
                Logger.Log(1012, ex.Message, Logger.Severity.Error);
            }

            try
            {
                if (Properties.Settings.Default.StatisticsOn)
                {
                    if (Properties.Settings.Default.UseDatabase)
                    {
                        try
                        {
                            using (SkreekyDataClassesDataContext context = new SkreekyDataClassesDataContext(Properties.Settings.Default.SkreekyDatabaseConnectionString))
                            {
                                Connection c = new Connection();
                                c.ConnectionCount = server.Connections;
                                c.FileCount = fileCount - lastFileCount;
                                c.Timestamp = DateTime.UtcNow;
                                lastFileCount = fileCount;
                                context.Connections.InsertOnSubmit(c);
                                context.SubmitChanges();
                            }
                        }
                        catch (Exception ex)
                        {
                            // TODO: System.Diagnostics.EventLog.WriteEntry();
                        }
                    }
                    else
                    {
                        StreamWriter sw = new StreamWriter(Path.Combine(Properties.Settings.Default.FileStatisticsPath, "connections.txt"), true);
                        sw.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\t" + server.Connections);
                        sw.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log(1013, ex.Message, Logger.Severity.Error);
            }
        }
    }
}
