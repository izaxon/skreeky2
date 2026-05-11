using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;
//using System.Messaging;
using System.Threading;
using System.Net;
using System.Net.Sockets;
using System.IO;
using NAudio.Wave;
using System.Media;
using System.Web;
using System.Text.RegularExpressions;
using VEarth;
using VEarth.Locations;

namespace Skreeky
{
    public partial class Form1 : Form
    {
        //private MessageQueue queue;
        private TcpClient client;
        private DateTime startTime;
        private bool recording;
        WaveInStream waveInStream;
        WaveFileWriter writer;
        private delegate void UpdateUIDelegate();
        private string audioFilename;
        private double latitude = 0.0;
        private double longitude = 0.0;
        private string username;
        private int totalClients = -1;
        private int clientsWithinMyRadius = -1;
        private Queue<Uri> bannerURL = new Queue<Uri>();
        private Queue<string> messageQueue = new Queue<string>();
        private string bannerDefault;
        private int bannerShowTimeSec = 5000;
        private bool CanTalk = true;
        private bool bHeloSent = false;
        private DateTime sendTime = DateTime.Now;
        private TimeSpan latency = TimeSpan.FromSeconds(0);
        private double[] radiusvalues = new double [8] {30.0, 500.0, 3000.0, 50000.0, 5000000.0, 10000000.0,  6371000.0*3.0, 6371000.0*3.0};
        private double[] slidervalues = new double [8] {0.0, 10.0, 30.0, 50.0, 70.0, 90.0,  95.0, 100.0};

        public Form1()
        {
            InitializeComponent();

            //Text += " " + System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;

            // TODO: move queue to test application (should not be part of client)
            //queue = new MessageQueue(@".\Private$\spotcom");
            //queue.Formatter = new XmlMessageFormatter(new string[] { "System.String" });
            username = "";// Guid.NewGuid().ToString();
            ConnectToServer();

            // Add the defaul banner
            bannerDefault = "http://www.skreeky.com/banner.htm";
        }

        private void ConnectToServer()
        {
            try
            {
                client = new TcpClient();
                client.BeginConnect(Properties.Settings.Default.SpotComServer, Properties.Settings.Default.SpotComServerPort, new AsyncCallback(EndConnect), null);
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
                UpdateUI();
                client.EndConnect(result);
                new Thread(new ThreadStart(ClientThread)).Start();
            }
            catch (Exception ex)
            {
                // TODO: handle
            }
        }

        private void UpdateUI()
        {
            if (this.InvokeRequired)
            {
                checkBoxConnected.Invoke(new UpdateUIDelegate(UpdateUI));
            }
            else
            {
                checkBoxConnected.Checked = client.Connected;
                toolStripStatusLabelOffline.Text = client.Connected ? "ONLINE" : "OFFLINE";
                //button1.Enabled = client.Connected && CanTalk && username != "";
                skreekyButton.Enabled = client.Connected && CanTalk && username != "";
                if (client.Connected && totalClients != -1)
                {
                    toolStripStatusLabelTotalClients.Text = totalClients.ToString();
                    toolStripStatusLabelClientsNear.Text = clientsWithinMyRadius.ToString();
                }
                else
                {
                    toolStripStatusLabelTotalClients.Text = "-";
                    toolStripStatusLabelTotalClients.Text = "-";
                }
                if (Properties.Settings.Default.RadiusInMeters < 10000)
                {
                    labelRadius.Text = "(" + Properties.Settings.Default.RadiusInMeters + " m)";
                }
                else if (Properties.Settings.Default.RadiusInMeters < 6300000.0 * 3.0)
                {
                    labelRadius.Text = "(" + (Properties.Settings.Default.RadiusInMeters / 1000) + " km)";
                }
                else
                {
                    labelRadius.Text = "(inf)";
                }
                toolStripStatusLabel3.Text = " Latency: " + latency.TotalSeconds.ToString("0") + "." + latency.Milliseconds.ToString("00");
            }
        }

        private delegate void SetPreferredRadiusDelegate(int preferredRadius);
        private void SetPreferredRadius(int preferredRadius)
        {
            Int32 radiustouseintrackunit = Convert.ToInt32(interpsingle(radiusvalues, slidervalues, Convert.ToDouble(preferredRadius)));
            if(trackBarRadius.InvokeRequired)
            {
                trackBarRadius.Invoke(new SetPreferredRadiusDelegate(SetPreferredRadius), preferredRadius);
            }
            else
            {
                trackBarRadius.Value = radiustouseintrackunit;
            }
        }

        private void ClientThread()
        {
            StreamReader sr = new StreamReader(client.GetStream());
            while (true)
            {
                try
                {
                    string message = sr.ReadLine();
                    if (message.StartsWith("GOT:"))
                    {
                        if (!message.Contains(username))
                        {
                            string filename = DownloadFile(message.Substring(5));
                            //string filename = @"C:\Users\Johan\Documents\Accelerando\Projekt\SpotCom\SpotComWS\files\" + message.Substring(37);
                            //if (filename.ToLower().EndsWith(".mp3"))
                            //{
                                axWindowsMediaPlayer1.URL = filename;
                            //}
                            //else
                            //{
                            //    SoundPlayer player = new SoundPlayer(filename);
                            //    player.PlaySync();
                            //}
                        }
                        else
                        {
                            latency = DateTime.Now - sendTime;
                            UpdateUI();
                        }
                    }
                    else if (message.StartsWith("STAT:"))
                    {
                        try
                        {
                            Match m = Regex.Match(message, @"STAT:\s*(\d+),(\d+),(.+),(\d+),(\d+)");
                            if (m.Success)
                            {
                                totalClients = int.Parse(m.Groups[1].Value);
                                clientsWithinMyRadius = int.Parse(m.Groups[2].Value);
                                // TODO: should we use channel filter feedback in windows version (without GPS)?
                                string channelFilter = m.Groups[3].Value;
                                // TODO: handle preferred radius
                                int preferredRadius = int.Parse(m.Groups[4].Value);
                                //trackBarRadius.Value = preferredRadius; // TODO: put in invoke!!!
                                SetPreferredRadius(preferredRadius);
                                int canTalk = int.Parse(m.Groups[5].Value);
                                CanTalk = (canTalk == 1);
                                UpdateUI();
                            }
                            else
                            {
                                m = Regex.Match(message, @"STAT:\s*(\d+),(\d+),(.+),(\d+)");
                                totalClients = int.Parse(m.Groups[1].Value);
                                clientsWithinMyRadius = int.Parse(m.Groups[2].Value);
                                // TODO: should we use channel filter feedback in windows version (without GPS)?
                                string channelFilter = m.Groups[3].Value;
                                // TODO: handle preferred radius
                                int preferredRadius = int.Parse(m.Groups[4].Value);
                                //trackBarRadius.Value = preferredRadius; // TODO: put in invoke!!!
                                SetPreferredRadius(preferredRadius);
                                UpdateUI();
                            }
                        }
                        catch
                        {
                            System.Diagnostics.Debug.WriteLine("Failed to parse STAT message");
                        }
                    }
                    else if (message.StartsWith("AD:"))
                    {
                        try
                        {
                            Match m = Regex.Match(message, @"AD:\s+(.+)");
                            bannerURL.Enqueue(new Uri(m.Groups[1].Value));
                            UpdateUI();
                        }
                        catch
                        {
                        }
                    }
                    else if (message.StartsWith("HELO:"))
                    {
                        try
                        {
                            Match m = Regex.Match(message, @"HELO:\s+(.+),(.+),(.+),(.+)");
                            if (m.Success)
                            {
                                bool changed = ((Properties.Settings.Default.SpotComServer != m.Groups[1].Value) || (Properties.Settings.Default.SpotComServerPort != int.Parse(m.Groups[2].Value)));

                                Properties.Settings.Default.SpotComServer = m.Groups[1].Value;
                                Properties.Settings.Default.SpotComServerPort = int.Parse(m.Groups[2].Value);
                                Properties.Settings.Default.SpotComClientWin_SpotComWS_Service1 = m.Groups[3].Value;
                                username = m.Groups[4].Value;
                                Properties.Settings.Default.Save();

                                if(changed)
                                {
                                    // Reconnect
                                    StopRecording();
                                    SendQuit();
                                    client.Close();
                                    bHeloSent = false;
                                    ConnectToServer();
                                }

                                UpdateUI();
                            }
                        }
                        catch
                        {
                        }
                    }
                    else if (message.StartsWith("MSG:"))
                    {
                        try
                        {
                            Match m = Regex.Match(message, @"MSG:\s+(.+)");
                            messageQueue.Enqueue(m.Groups[1].Value);
                        }
                        catch
                        {
                        }
                    }
                    else if (message.StartsWith("BANNERURL:"))
                    {
                        try
                        {
                            Match m = Regex.Match(message, @"BANNERURL:(\s*);(\s*)");   // TODO: !!!! Jonas ".+?" istället för "\s*" ?
                            string bannerURLstring = m.Groups[1].Value;

                            // TODO: !!!! Jonas: första (\s*) ovan är m.Groups[1].Value, den andra m.Groups[2].Value
                            // TODO: !!!! Jonas: byt till AD (se ovan) istället för BANNERURL + fixa syntax pss som i SpotComServer.cs

                            // Clear the list of URLs if clear command is sent and the length 
                            //   of the showing of the banner.
                            if (bannerURLstring.Equals("CLEAR"))
                            {
                                bannerURL.Clear();
                                timerBanner.Enabled = false;
                                webBanner.Navigate(bannerDefault);
                            }
                            else if (bannerURLstring.Equals("ShowLength"))
                            {
                                bannerShowTimeSec = int.Parse(bannerURLstring);
                                timerBanner.Interval = bannerShowTimeSec;
                            }
                            else
                            {
                                // Check if the BannerURL is OK and add it to the list
                                Uri tmpURL = new Uri(bannerURLstring);
                                if (tmpURL.IsWellFormedOriginalString())
                                {
                                    bannerURL.Enqueue(tmpURL);
                                }
                            }
                            timerBanner.Enabled = true;
                            UpdateUI();
                        }
                        catch
                        {
                            System.Diagnostics.Debug.WriteLine("Failed to parse BANNERURL message");
                        }
                    }
                    else
                    {
                        //MessageBox.Show(message);
                        // TODO: log message
                    }
                }
                catch(Exception ex)
                {
                    // TODO: uncheck connected check box...or reconnect?
                    //UpdateUI();
                    break;
                }
            }
        }

        private string DownloadFile(string url)
        {
            string filename = Path.GetTempFileName() + url.Substring(url.LastIndexOf('.'));
            new WebClient().DownloadFile(url, filename);
            return filename;
        }

        private void StartRecording()
        {
            recording = true;
            Debug.WriteLine("Recording...");
            startTime = DateTime.Now;
            timerRecording.Interval = (int)Properties.Settings.Default.MaxLength.TotalMilliseconds;
            timerRecording.Start();

            try
            {
                audioFilename = Path.GetTempFileName();
                waveInStream = new WaveInStream(0, new WaveFormat(11025, 8, 1), this);
                writer = new WaveFileWriter(audioFilename, waveInStream.WaveFormat);
                waveInStream.DataAvailable += new EventHandler<WaveInEventArgs>(waveInStream_DataAvailable);
                waveInStream.RecordingStopped += new EventHandler(waveInStream_RecordingStopped);
                waveInStream.StartRecording();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message, "Skreeky");
            }
        }

        void waveInStream_RecordingStopped(object sender, EventArgs e)
        {
        }

        void waveInStream_DataAvailable(object sender, WaveInEventArgs e)
        {
            writer.WriteData(e.Buffer, 0, e.BytesRecorded);
            System.Diagnostics.Debug.WriteLine("Data: " + e.BytesRecorded);
        }

        private void StopRecording()
        {
            if (recording)
            {
                Cursor = Cursors.WaitCursor;

                recording = false;
                Thread.Sleep(500);
                timerRecording.Stop();
                waveInStream.Flush();
                waveInStream.StopRecording();
                waveInStream.Flush();
                waveInStream.Dispose();
                waveInStream = null;
                writer.Close();
                writer = null;

                //button1.Enabled = false;
                skreekyButton.Enabled = false;

                // Get latitude and longitude
                string d = System.Globalization.NumberFormatInfo.CurrentInfo.CurrencyDecimalSeparator;
                try
                {
                    latitude = double.Parse(textBoxLat.Text.Replace(".", d).Replace(",", d));
                    longitude = double.Parse(textBoxLong.Text.Replace(".", d).Replace(",", d));

                    sendTime = DateTime.Now;
                    UploadFile(audioFilename, latitude, longitude, ChannelFilter);
                }
                catch (Exception ex)
                {
                    // TODO: handle exception
                }
                Debug.WriteLine("...sent!");
                //button1.Enabled = true;
                skreekyButton.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private void UploadFile(string filename, double latitude, double longitude, string filter)
        {
            FileStream fs = new FileStream(filename, FileMode.Open);
            BinaryReader br = new BinaryReader(fs);
            byte[] data = br.ReadBytes((int)fs.Length);
            br.Close();
            SpotComWS.Service1 service = new SpotComWS.Service1();
            service.Url = Properties.Settings.Default.SpotComClientWin_SpotComWS_Service1;
            //string d = System.Globalization.NumberFormatInfo.CurrentInfo.CurrencyDecimalSeparator;
            //latitude = double.Parse(textBoxLat.Text.Replace(".", d));
            //longitude = double.Parse(textBoxLong.Text.Replace(".", d));
            try
            {
                service.Upload(username, latitude, longitude, data, filter);
                // TODO: change to new upload function!!! (takes file extension)
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button1_MouseDown(object sender, MouseEventArgs e)
        {
            //SoundPlayer player = new SoundPlayer("squelch.wav");
            //player.PlaySync();
            StartRecording();
        }

        private void button1_MouseUp(object sender, MouseEventArgs e)
        {
            StopRecording();
            //SoundPlayer player = new SoundPlayer("squelch.wav");
            //player.PlaySync();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            //queue.Close();
            StopRecording();
            SendQuit();
            client.Close();
            Properties.Settings.Default.Latitude = latitude;
            Properties.Settings.Default.Longitude = longitude;
            Properties.Settings.Default.Save();
        }

        private void timerRecording_Tick(object sender, EventArgs e)
        {
            StopRecording();
            timerRecording.Stop();
        }

        private void timerInfo_Tick(object sender, EventArgs e)
        {
            try
            {
                StreamWriter sw = new StreamWriter(client.GetStream());
                if (client.Connected && !bHeloSent)
                {
                    bHeloSent = true;
                    // Windows,1 => first version
                    // Windows,2 => with MP3 support
                    sw.WriteLine("HELO: Windows,2");
                    sw.Flush();
                }

                // TODO: take lat and long from GPS
                string d = System.Globalization.NumberFormatInfo.CurrentInfo.CurrencyDecimalSeparator;
                try
                {
                    latitude = double.Parse(textBoxLat.Text.Replace(".", d).Replace(",", d));
                    longitude = double.Parse(textBoxLong.Text.Replace(".", d).Replace(",", d));
                    CenterMap();

                    // Send INFO message
                    string infoCmd = "INFO: " + latitude.ToString().Replace(d, ".") + "," + longitude.ToString().Replace(d, ".") + "," +
                        Properties.Settings.Default.RadiusInMeters.ToString() + "," + Properties.Settings.Default.PreferredFileType + "," +
                        Properties.Settings.Default.ChannelFilter + "," + "1";
                    sw.WriteLine(infoCmd);
                    sw.Flush();
                }
                catch (Exception ex)
                {
                    // TODO: handle exception
                }
            }
            catch (Exception ex)
            {
                // TODO: handle
            }

            try
            {
                if (!client.Connected)
                {
                    ConnectToServer();
                }
            }
            catch
            {
            }
        }

        private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new FormSettings().ShowDialog();
            Properties.Settings.Default.Save();

            // Reconnect
            StopRecording();
            SendQuit();
            client.Close();
            ConnectToServer();
        }

        private void Form1_DragOver(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private string ChannelFilter
        {
            get
            {
                return Properties.Settings.Default.ChannelFilter;//.Replace("*", "MANYMANY").Replace("?", "ANYANY");
            }
        }

        private void Form1_DragDrop(object sender, DragEventArgs e)
        {
            string[] fileNames = null;
            try
            {
                if (e.Data.GetDataPresent(DataFormats.FileDrop, false) == true)
                {
                    fileNames = (string[])e.Data.GetData(DataFormats.FileDrop);
                    foreach (string filename in fileNames)
                    {
                        UploadFile(filename, latitude, longitude, ChannelFilter);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }

        private void sendToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "wav files (*.wav)|*.wav";
            dlg.FilterIndex = 1;
            dlg.RestoreDirectory = true;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                // TODO: check file length (not too long)
                // TODO: pass correct latitude and longitude for the file
                UploadFile(dlg.FileName, latitude, longitude, ChannelFilter);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            map.HTMLLocation = "VirtualEarth.html";
            map.InitMap();

            latitude = Properties.Settings.Default.Latitude;
            longitude = Properties.Settings.Default.Longitude;
            CenterMap();

            textBoxChannel.Text = Properties.Settings.Default.ChannelFilter;
            comboBoxChannel.SelectedIndex = 0;

            UpdateUI();
        }

        private void map_VE_OnMouseClick(double latitude, double longitude, object id, bool altKey, bool ctrlKey, bool shiftKey, bool leftButton, bool rightButton)
        {
            SearchLocation loc = new SearchLocation();
            loc.Latitude = latitude;
            loc.Longitude = longitude;
            loc.PushPinDescription = String.Format("Lat: {0}, Long: {1}", latitude, longitude);
            loc.PushPinTitle = "You've put me on the map";
            textBoxLat.Text = Math.Round(latitude, 4).ToString();
            textBoxLong.Text = Math.Round(longitude, 4).ToString();
            //map.VE_AddPushPin(loc);
        }

        private void CenterMap()
        {
            SearchLocation loc = new SearchLocation();
            loc.Latitude = latitude;
            loc.Longitude = longitude;
            map.VE_SetCenter(loc);
        }

        private void timerBanner_Tick(object sender, EventArgs e)
        {
            if (bannerURL.Count > 0)
            {
                webBanner.Navigate(bannerURL.Dequeue());
                timerBanner.Interval = (int)TimeSpan.FromSeconds(10).TotalMilliseconds;
            }
            else
            {
                if (timerBanner.Interval != 500)
                {
                    webBanner.Navigate(bannerDefault);
                    timerBanner.Interval = 500;
                }
            }
        }

        private void SendQuit()
        {
            Send("QUIT");
        }

        private void Send(string packet)
        {
            try
            {
                StreamWriter sw = new StreamWriter(client.GetStream());
                sw.WriteLine(packet);
                sw.Flush();
            }
            catch (Exception ex)
            {
                // TODO:
            }
        }


        private void timerMessage_Tick(object sender, EventArgs e)
        {
            if (messageQueue.Count > 0)
            {
                MessageBox.Show(messageQueue.Dequeue(), "Skreeky Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void trackBarRadius_Scroll(object sender, EventArgs e)
        {
            double trackbarvalue = Convert.ToDouble(trackBarRadius.Value);
            Properties.Settings.Default.RadiusInMeters = CalculateRange(trackbarvalue);

            //Properties.Settings.Default.RadiusInMeters = trackBarRadius.Value;
            if (Properties.Settings.Default.RadiusInMeters < 10000)
            {
                labelRadius.Text = "(" + Properties.Settings.Default.RadiusInMeters + " m)";
            }
            else if (Properties.Settings.Default.RadiusInMeters < 6300000.0 * 3.0)
            {
                labelRadius.Text = "(" + (Properties.Settings.Default.RadiusInMeters / 1000) + " km)";
            }
            else
            {
                labelRadius.Text = "(inf)";
            }

        }

        private double CalculateRange(double sliderValue)
        {

            double range;
            //double range = sliderValue;
            //range = Math.Pow(range, 6.0) + 30.0;

            range = interpsingle(slidervalues, radiusvalues, sliderValue);



            if (range < 1000) // less than 1km
            {
                range = Math.Round(range / 10) * 10;
            }
            else if (range < 10000) // less than 10km
            {
                range = Math.Round(range / 100) * 100;
            }
            else if (range < 100000) // less than 100km
            {
                range = Math.Round(range / 1000) * 1000;
            }
            else if (range < 1000000) // less than 1000km
            {
                range = Math.Round(range / 10000) * 10000;
            }
            else if (range < 10000000) // less than 10,000km
            {
                range = Math.Round(range / 100000) * 100000;
            }
            else if (range < 100000000) // less than 100,000km (more than earth raduius)
            {
                range = Math.Round(range / 100000) * 100000;
            }

            // So that we are not too large (should not happen)
            if (range > Convert.ToDouble(Int32.MaxValue))
            {
                range = Convert.ToDouble(Int32.MaxValue);
            }

            return range;
        }

        private double interpsingle(double[] xin, double[] yin, double xi)
        {
            double yi;
            double k;
            double m;
            double x;
            double y;
            int datalength;
            yi = 100000; // default is 100km, should never happen...
    
            datalength=xin.Length;

            x = Convert.ToDouble(xin.GetValue(0));
            y = Convert.ToDouble(yin.GetValue(0));

            // if the slider is too big - handle this
            if (Convert.ToDouble(xin.GetValue(0)) > xi)
            {
                yi = Convert.ToDouble(yin.GetValue(0));
            }
            else if (Convert.ToDouble(xin.GetValue(datalength - 1)) < xi)
            {
                yi = Convert.ToDouble(yin.GetValue(datalength - 1));
            }


            for (int count = 0; count <= datalength - 2; count++)
            {
                if (Convert.ToDouble(xin.GetValue(count)) <= xi)
                {
                    if (Convert.ToDouble(xin.GetValue(count + 1)) >= xi)
                    {
                        double x1 = Convert.ToDouble(xin.GetValue(count));
                        double x2 = Convert.ToDouble(xin.GetValue(count+1));
                        double y1 = Convert.ToDouble(yin.GetValue(count));
                        double y2 = Convert.ToDouble(yin.GetValue(count+1));

                        k = (y2 - y1) / (x2 - x1);
                        m = y1 - k * x1;
                        yi = xi * k + m;
                    }
                }
            }
            return yi;
        }

        

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new AboutBox().ShowDialog();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void textBoxChannel_TextChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.ChannelFilter = textBoxChannel.Text;
            timerInfo_Tick(sender, e);
        }

        private void trackBarRadius_ValueChanged(object sender, EventArgs e)
        {
            timerInfo_Tick(sender, e);
        }

        private void textBoxLat_TextChanged(object sender, EventArgs e)
        {
            timerInfo_Tick(sender, e);
        }

        private void comboBoxChannel_SelectedIndexChanged(object sender, EventArgs e)
        {
            timerInfo_Tick(sender, e);
        }

        private void comboBoxChannel_TextChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.ChannelFilter = comboBoxChannel.Text;
        }

        private void skreekyButton_MouseDown(object sender, MouseEventArgs e)
        {
            StartRecording();
        }

        private void skreekyButton_MouseUp(object sender, MouseEventArgs e)
        {
            StopRecording();
        }
    }
}
