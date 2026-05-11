using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Net;
using System.Net.Sockets;
using System.IO;
using System.Web;
using System.Threading;
using System.Diagnostics;
using Izaxon.GPS;
using PInvokeLibrary;
using System.Text.RegularExpressions;
using Microsoft.WindowsMobile.Status;
using Microsoft.WindowsMobile;
using System.Runtime.InteropServices;
using Microsoft.WindowsMobile.Forms;

// TODO: move SkreekyClientControl to SkiersApp
// TODO: make control the button (TALK)?
namespace Skreeky
{
    public partial class SkreekyClientControl : UserControl
    {
        private TcpClient client;
        private DateTime startTime;
        private bool recording;
        private delegate void UpdateUIDelegate();
        private string audioFilename;
        private double latitude = 0.0;
        private double longitude = 0.0;
        private Gps gps = new Gps();
        private WaveIn waveIn = null;
        private string username;
        private DateTime lastPositionAt = DateTime.MinValue;
        private Queue<string> messageQueue = new Queue<string>();
        private Queue<string> adQueue = new Queue<string>();
        private Queue<string> photoQueue = new Queue<string>();
        private bool bHeloSent = false;
        private Settings settings = new Settings();
        private bool bTwitter = false;
        private string facebookID = "";
        private string[] facebookFriendIDs = null;
        private bool facebookDataSent = false;
        private FormWebBrowser dlg = new FormWebBrowser();
        private string SERVER_ADDR = "skreeky.com";
        private string SERVICE_URL = "http://skreeky.com/SpotComWS/Service1.asmx"; // TODO_RELEASE: change
        private int SERVER_PORT = 443;   // TODO_RELEASE: change
        private const int MAX_TALK_TIME_MS = 10000;
        private string SETTINGS_FILENAME = "skreeky.ini";
        private int totalClients = -1;
        private int clientsWithinMyRadius = -1;
        private int[] radius = new int[] { 30, 200, 1000, int.MaxValue };
        private WMPLib.WindowsMediaPlayerClass player = new WMPLib.WindowsMediaPlayerClass();
        private string playerFilename = "";
        private string lastGotMessage = null;
        private bool roamingWarningDisplayed = false;
        private bool canCommunicate = false;
        private bool CanTalk = false;
        private bool languageFilter = true;
        private string channelName = "ALL";
        private int trackBarRadius = 10;

        [System.Runtime.InteropServices.DllImport("coredll")]
        extern static void SystemIdleTimerReset();

        private delegate void PlayAudioFileDelegate(string filename);
        private delegate string GetChannelFilterDelegate();
        private delegate bool GetLanguageFilterDelegate();

        public string RangeLabel = "";

        public SkreekyClientControl()
        {
            InitializeComponent();
            username = ""; 
            timerStartup.Enabled = true;
        }

        private void Startup()
        {
            ConnectToServer();
            gps.LocationChanged += new LocationChangedEventHandler(gps_LocationChanged);
            gps.Open();
            timerInfo.Enabled = true;
        }

        void gps_LocationChanged(object sender, LocationChangedEventArgs args)
        {
            if (args.Position.LatitudeValid && args.Position.LongitudeValid)
            {
                latitude = args.Position.Latitude;
                longitude = args.Position.Longitude;
                lastPositionAt = DateTime.Now;
                if (latitude != 0.0 && longitude != 0.0)
                {
                    settings.Latitude = latitude;
                    settings.Longitude = longitude;
                }
                UpdateUI();
            }
        }

        private bool CanCommunicate()
        {
            if (SystemState.PhoneRoaming)
            {
                if (!roamingWarningDisplayed)
                {
                    if (MessageBox.Show(Properties.Resources.question2, "Skreeky", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                    {
                        canCommunicate = true;
                    }
                    else
                    {
                        canCommunicate = false;
                    }
                    roamingWarningDisplayed = true;
                }
            }
            else
            {
                roamingWarningDisplayed = false;
                canCommunicate = true;
            }

            return canCommunicate;
        }

        private void ConnectToServer()
        {
            System.Diagnostics.Debug.WriteLine(DateTime.Now.ToString() + "\t" + "ConnectToServer");
            try
            {
                if (CanCommunicate())
                {
                    client = new TcpClient();
                    client.Connect(SERVER_ADDR, SERVER_PORT);
                    bHeloSent = false;
                    facebookDataSent = false;
                    lastGotMessage = null;
                    UpdateUI();
                    new Thread(new ThreadStart(ClientThread)).Start();
                }
            }
            catch (Exception ex)
            {
                // TODO: handle
            }
        }

        private void UpdateUI()
        {
        //    try
        //    {
        //        if (this.InvokeRequired)
        //        {
        //            checkBoxConnected.Invoke(new UpdateUIDelegate(UpdateUI));
        //        }
        //        else
        //        {
        //            checkBoxConnected.Checked = client.Client.Connected;
        //            checkBoxGps.Checked = HasPosition;
        //            //buttonTalk.Enabled = checkBoxConnected.Checked && CanTalk && (username != "");
        //            textBoxChannelFilter.Enabled = true;// HasPosition;
        //            comboBoxChannel.Enabled = true;// HasPosition;
        //            trackBarRadius.Enabled = true;// HasPosition;
        //            pictureBoxTalk.Visible = checkBoxConnected.Checked && !recording;
        //            if (client.Client.Connected && totalClients != -1)
        //            {
        //                labelTotalClients.Text = Properties.Resources.users + totalClients.ToString();
        //                labelClientsNear.Text = Properties.Resources.peers + clientsWithinMyRadius.ToString();
        //            }
        //            else
        //            {
        //                labelTotalClients.Text = Properties.Resources.users + "-";
        //                labelClientsNear.Text = Properties.Resources.peers + "-";
        //            }
        //            UpdateRangeLabel();

        //            pictureBoxConnected.Visible = client.Client.Connected;
        //            pictureBoxGps.Visible = HasPosition;
        //            pictureBoxConnectedOff.Visible = !client.Client.Connected;
        //            pictureBoxGpsOff.Visible = !HasPosition;
        //            pictureBoxRepeat.Enabled = (lastGotMessage != null);
        //            pictureBoxDislike.Enabled = client.Client.Connected && (lastGotMessage != null);
        //        }
        //    }
        //    catch
        //    {
        //    }
        }

        private void ClientThread()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine(DateTime.Now.ToString() + "\t" + "ClientThread starting...");
                StreamReader sr = new StreamReader(client.GetStream());
                while (true)
                {
                    if (roamingWarningDisplayed && !canCommunicate)
                    {
                        throw new Exception("Data not allowed when roaming");  // stop communication when roaming
                    }
                    string message = sr.ReadLine();
                    if (message.StartsWith("GOT:"))
                    {
                        if (!message.Contains(username))
                        {
                            string filename = DownloadFile(message.Substring(5));
                            PlayAudioFile(filename);
                            lastGotMessage = message.Substring(5);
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
                                // TODO: not used when we have a list of predefined channels    ChannelFilter = m.Groups[3].Value;
                                // TODO: handle preferred radius
                                int preferredRadius = int.Parse(m.Groups[4].Value);
                                int canTalk = int.Parse(m.Groups[5].Value);
                                CanTalk = (canTalk == 1);
                                UpdateUI();
                            }
                            else
                            {
                                m = Regex.Match(message, @"STAT:\s*(\d+),(\d+),(.+),(\d+)");
                                totalClients = int.Parse(m.Groups[1].Value);
                                clientsWithinMyRadius = int.Parse(m.Groups[2].Value);
                                // TODO: not used when we have a list of predefined channels    ChannelFilter = m.Groups[3].Value;
                                // TODO: handle preferred radius
                                int preferredRadius = int.Parse(m.Groups[4].Value);
                                UpdateUI();
                            }
                        }
                        catch
                        {
                            System.Diagnostics.Debug.WriteLine("Failed to parse STAT message");
                        }
                    }
                    //else if (message.StartsWith("AD:"))
                    //{
                    //    try
                    //    {
                    //        Match m = Regex.Match(message, @"AD:\s+(.+)");
                    //        adQueue.Enqueue(m.Groups[1].Value);
                    //        UpdateUI();
                    //    }
                    //    catch
                    //    {
                    //    }
                    //}
                    else if (message.StartsWith("HELO:"))
                    {
                        try
                        {
                            Match m = Regex.Match(message, @"HELO:\s+(.+),(.+),(.+),(.+)");
                            if (m.Success)
                            {
                                bool changed = ((SERVER_ADDR != m.Groups[1].Value) || (SERVER_PORT != int.Parse(m.Groups[2].Value)));
                                SERVER_ADDR = m.Groups[1].Value;
                                SERVER_PORT = int.Parse(m.Groups[2].Value);
                                SERVICE_URL = m.Groups[3].Value;
                                username = m.Groups[4].Value;
                                // TODO: save above to disk

                                if (changed)
                                {
                                    // Reconnect
                                    StopRecording();
                                    SendQuit();
                                    client.Close();
                                    ConnectToServer();
                                    return;
                                }

                                UpdateUI();
                            }
                        }
                        catch
                        {
                        }
                    }
                    //else if (message.StartsWith("MSG:"))
                    //{
                    //    try
                    //    {
                    //        Match m = Regex.Match(message, @"MSG:\s+(.+)");
                    //        messageQueue.Enqueue(m.Groups[1].Value);
                    //    }
                    //    catch
                    //    {
                    //    }
                    //}
                    //else if (message.StartsWith("FOTO:"))
                    //{
                    //    try
                    //    {
                    //        Match m = Regex.Match(message, @"FOTO:\s+(.+)");
                    //        photoQueue.Enqueue(m.Groups[1].Value);
                    //        UpdateUI();
                    //    }
                    //    catch
                    //    {
                    //    }
                    //}
                    else
                    {
                        Debug.WriteLine("Warning: unknown message received: " + message);
                    }
                }
            }
            catch (Exception ex)
            {
                // TODO: uncheck connected check box...or reconnect?
                SendQuit();
                client.Close();
                UpdateUI();
            }
        }

        private string DownloadFile(string url)
        {
            int totalLength = 0;
            string filename = Path.GetTempFileName() + url.Substring(url.LastIndexOf('.'));

            WebRequest request = WebRequest.Create(url);
            request.Credentials = CredentialCache.DefaultCredentials;
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            Stream dataStream = response.GetResponseStream();
            BinaryReader reader = new BinaryReader(dataStream);
            BinaryWriter writer = new BinaryWriter(new FileStream(filename, FileMode.Create));
            byte[] buffer = new byte[1024];
            int length;
            do
            {
                try
                {
                    length = reader.Read(buffer, 0, buffer.Length);
                    writer.Write(buffer, 0, length);
                    totalLength += length;
                }
                catch (ArgumentException)
                {
                    while (reader.PeekChar() != -1)
                    {
                        writer.Write(reader.Read());
                    }
                    break;
                }
                catch
                {
                    while (reader.PeekChar() != -1)
                    {
                        writer.Write(reader.Read());
                    }
                    break;
                }
            } while (length > 0);

            try
            {
                reader.Close();
                dataStream.Close();
                response.Close();
                writer.Close();
            }
            catch
            {
            }
            return filename;
        }

        private void StartRecording()
        {
            recording = true;
            Debug.WriteLine("Recording...");
            startTime = DateTime.Now;
            timerRecording.Interval = (int)MAX_TALK_TIME_MS;
            timerRecording.Enabled = true;
            audioFilename = Path.GetTempFileName();
            StartAudioRecording();
            //pictureBoxTalk.Visible = false;
        }

        private void StopRecording()
        {
            if (recording)
            {
                Cursor.Current = Cursors.WaitCursor;
                recording = false;
                timerRecording.Enabled = false;
                try
                {
                    StopAudioRecording();
                    //pictureBoxTalk.Visible = true;

                    // Upload file
                    FileStream fs = new FileStream(audioFilename, FileMode.Open);
                    BinaryReader br = new BinaryReader(fs);
                    byte[] data = br.ReadBytes((int)fs.Length);
                    br.Close();
                    SpotComWS.Service1 service = new SpotComWS.Service1();
                    service.Url = SERVICE_URL;
                    service.BeginUpload(username, latitude, longitude, data, ChannelFilter, new AsyncCallback(UploadCallback), service);
                    try
                    {
                        File.Delete(audioFilename);
                    }
                    catch
                    {
                    }
                }
                catch (Exception ex)
                {
                    //MessageBox.Show(Properties.Resources.error1, "Skreeky");
                    throw ex;
                }
                finally
                {
                    Cursor.Current = Cursors.Default;
                }
            }
        }

        private void UploadCallback(IAsyncResult result)
        {
            try
            {
                SpotComWS.Service1 service = (SpotComWS.Service1)result.AsyncState;
                service.EndUpload(result);
            }
            catch (Exception ex)
            {
                // TODO: MessageBox.Show(Properties.Resources.error1, "Skreeky");
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        public void Uninitialize()
        {
            StopRecording();
            SendQuit();
            if (client != null)
            {
                client.Close();
            }
            if (gps != null)
            {
                gps.Close();
            }
            //settings.Save(Path.Combine(StartupPath, SETTINGS_FILENAME));

            // Bugfix 2010-06-29: not releasing the media player control hangs the application => solved with code below (ref. http://blog.opennetcf.com/ctacke/2008/08/14/BugInMSDNActiveXHostingCode.aspx)
            try
            {
                player.close();
                Marshal.ReleaseComObject(player);
                player = null;
            }
            catch
            {
            }
        }

        private void timerRecording_Tick(object sender, EventArgs e)
        {
            timerRecording.Enabled = false;
            StopRecording();
        }

        private bool HasPosition
        {
            get
            {
                // TODO: set other timeout than 20 seconds for position timeout?
                return ((latitude != 0.0) && (lastPositionAt.AddSeconds(20) > DateTime.Now));
            }
        }

        private bool IsConnected
        {
            get
            {
                try
                {
                    return client.Client.Connected;
                }
                catch
                {
                    return false;
                }
            }
        }

        private void timerInfo_Tick(object sender, EventArgs e)
        {
            try
            {
                SystemIdleTimerReset();
                timerInfo.Interval = 10000;
                if (!IsConnected)
                {
                    if (CanCommunicate())
                    {
                        ConnectToServer();
                    }
                }
                else
                {
                    if (!bHeloSent)
                    {
                        StreamWriter sw = new StreamWriter(client.GetStream());
                        bHeloSent = true;
                        // WinMo,1 => first version
                        // WinMo,2 => second version, bug fixed
                        // WinMo,3 => MP3 support???
                        // WinMo,4 => MP3 support
                        // WinMo,5 => language filter support
                        // WinMo,6 => port 443 default + fritext
                        // WinMo,7 => Invoke for Media Player Control usage
                        // WinMo,8 => invite + twitter
                        // WinMo,9 => bugfix hängande mediakontroll
                        // WinMo,10 => dislike, replay, send foto
                        string language = SystemInfo.GetCurrentLanguage();
                        string deviceID = DeviceInfo.GetDeviceID("SkreekyApp");
                        string helo = "HELO: WinMo,10," + language + "," + deviceID + ",MP3";    // TODO_RELEASE
                        sw.WriteLine(helo);
                        sw.Flush();
                        return;
                    }
                }

                if (IsConnected)
                {
                    string d = System.Globalization.NumberFormatInfo.CurrentInfo.CurrencyDecimalSeparator;
                    // Send INFO message
                    StreamWriter sw = new StreamWriter(client.GetStream());
                    int radiusInMeters = (int)CalculateRange(trackBarRadius);
                    sw.WriteLine("INFO: " + latitude.ToString().Replace(d, ".") + "," + longitude.ToString().Replace(d, ".") + "," +
                        radiusInMeters + "," + "MP3" + "," + ChannelFilter + "," + (HasPosition ? 1 : 0) + "," + (LanguageFilter ? 1 : 0));
                    sw.Flush();
                }

                //if (IsConnected)
                //{
                //    if (facebookID != "" && !facebookDataSent)
                //    {
                //        try
                //        {
                //            StreamWriter sw = new StreamWriter(client.GetStream());
                //            sw.WriteLine("FBID: " + facebookID);
                //            sw.Flush();
                //            foreach (string friendID in facebookFriendIDs)
                //            {
                //                sw.WriteLine("FBFR: " + friendID);
                //            }
                //            sw.Flush();
                //            facebookDataSent = true;
                //        }
                //        catch
                //        {
                //        }
                //    }
                //}
            }
            catch (Exception ex)
            {
                SendQuit();
                client.Close();
                UpdateUI();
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
            catch
            {
                // TODO: handle exception
            }
        }

        private void StartAudioRecording()
        {
            if (waveIn == null)
            {
                waveIn = new WaveIn();
                if (waveIn.Preload(60000, 1024) != Wave.MMSYSERR.NOERROR)
                {
                    throw new Exception("Audio error 1");
                }
                if (waveIn.Start() != Wave.MMSYSERR.NOERROR)
                {
                    throw new Exception("Audio error 2");
                }
            }
        }

        private void StopAudioRecording()
        {
            if (waveIn != null)
            {
                waveIn.Stop();

                if (waveIn.Save(audioFilename) != Wave.MMSYSERR.NOERROR)
                {
                    throw new Exception("Audio error 3");
                }
                waveIn = null;
            }
        }

        private void PlayAudioFile(string filename)
        {
            if (InvokeRequired)
            {
                Invoke(new PlayAudioFileDelegate(PlayAudioFile), filename);
            }
            else
            {
                string oldFilename = playerFilename;
                try
                {
                    player.volume = 100;
                    //System.Diagnostics.Debug.WriteLine(player.status);
                    if (player.status == "Playing")
                    {
                        player.controls.stop();
                    }
                    playerFilename = filename;
                    player.URL = filename;
                }
                catch
                {
                }
                if (oldFilename != "")   // delete previous temp file?
                {
                    try
                    {
                        File.Delete(oldFilename);
                    }
                    catch
                    {
                    }
                }
            }
        }

        private string GetChannelFilter()
        {
            if (LanguageFilter)
            {
                return ChannelName + "-" + SystemInfo.GetCurrentLanguage();
            }
            else
            {
                return ChannelName;
            }
        }

        private bool GetLanguageFilter()
        {
            return languageFilter;
        }

        private string ChannelFilter
        {
            get
            {
                return GetChannelFilter().Trim();//.Replace("*", "MANYMANY").Replace("?", "ANYANY");
            }
            //set
            //{
            //    SetChannelFilter(value);
            //}
        }

        private bool LanguageFilter
        {
            get
            {
                return GetLanguageFilter();
            }
        }

        //private bool adShown = false;
        //private void timerAd_Tick(object sender, EventArgs e)
        //{
        //    if (adQueue.Count > 0)
        //    {
        //        string url = adQueue.Dequeue();
        //        webBrowser.Navigate(new Uri(url, UriKind.RelativeOrAbsolute));
        //        adShown = true;
        //    }
        //    else
        //    {
        //        if (adShown)
        //        {
        //            //webBrowser.Navigate(new Uri("file://" + Path.Combine(StartupPath, "banner.htm"), UriKind.RelativeOrAbsolute));
        //            webBrowser.Navigate(new Uri("http://skreeky.com/banner.htm", UriKind.RelativeOrAbsolute));
        //            adShown = false;
        //        }
        //    }
        //}

        //private void timerMessage_Tick(object sender, EventArgs e)
        //{
        //    if (messageQueue.Count > 0)
        //    {
        //        string message = messageQueue.Dequeue();
        //        MessageBox.Show(message, "Skreeky");
        //    }
        //}

        private void TimerInfoTick()
        {
            if (timerInfo.Enabled)
            {
                timerInfo.Enabled = false;
                timerInfo.Interval = 400;
                timerInfo.Enabled = true;
            }
        }

        public string ChannelName
        {
            get
            {
                return channelName;
            }
            set
            {
                if(channelName != value)
                {
                    channelName = value;
                    TimerInfoTick();
                }
            }
        }

        public int Radius
        {
            get
            {
                return trackBarRadius;
            }
            set
            {
                if (trackBarRadius != value)
                {
                    trackBarRadius = value;
                    UpdateRangeLabel();
                    TimerInfoTick();
                }
            }
        }

        //private delegate void ConnectToFacebookDelegate();
        //private void ConnectToFacebook()
        //{
        //    if (this.InvokeRequired)
        //    {
        //        this.Invoke(new ConnectToFacebookDelegate(ConnectToFacebook));
        //    }
        //    else
        //    {
        //        if (comboBoxChannel.Text.ToLower() == "facebook")
        //        {
        //            if (facebookID == "")
        //            {
        //                try
        //                {
        //                    if (settings.FacebookCode != "" && dlg.RetrieveFacebookData(settings.FacebookCode))
        //                    {
        //                        // Success
        //                        facebookID = dlg.FacebookID;
        //                        facebookFriendIDs = dlg.FacebookFriendIDs.ToArray();
        //                    }
        //                    else
        //                    {
        //                        dlg.ShowDialog();
        //                        this.BringToFront();
        //                        if (dlg.RetrieveFacebookData(dlg.Code))
        //                        {
        //                            settings.FacebookCode = dlg.Code;
        //                            facebookID = dlg.FacebookID;
        //                            facebookFriendIDs = dlg.FacebookFriendIDs.ToArray();
        //                        }
        //                        else
        //                        {
        //                            // Failure
        //                            MessageBox.Show(Properties.Resources.facebookError1, "Skreeky", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
        //                            comboBoxChannel.Text = "ALL";
        //                        }
        //                    }
        //                }
        //                catch
        //                {
        //                    // Failure
        //                    MessageBox.Show(Properties.Resources.facebookError1, "Skreeky", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
        //                    comboBoxChannel.Text = "ALL";
        //                }
        //            }
        //        }
        //    }
        //}

        private void timerStartup_Tick(object sender, EventArgs e)
        {
            timerStartup.Enabled = false;
            //if (MessageBox.Show(Properties.Resources.question3, "Skreeky", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.No)
            //{
            //    Close();
            //}
            //else if (MessageBox.Show(Properties.Resources.question4, "Skreeky", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.No)
            //{
            //    Close();
            //}
            //else
            //{
            Startup();
            //}
        }

        private double CalculateRange(int sliderValue)
        {
            double range = sliderValue;
            range = ranges[sliderValue];
            if (range >= 19113000)
            {
                range = 24000000;
            }
            else
            {
                if (range < 1000)
                {
                    range = Math.Round(range / 10) * 10;
                }
                else if (range < 10000)
                {
                    range = Math.Round(range / 100) * 100;
                }
                else if (range < 100000)
                {
                    range = Math.Round(range / 1000) * 1000;
                }
                else if (range < 1000000)
                {
                    range = Math.Round(range / 10000) * 10000;
                }
                else if (range < 10000000)
                {
                    range = Math.Round(range / 100000) * 100000;
                }
                else if (range < 100000000)
                {
                    range = Math.Round(range / 1000000) * 1000000;
                }
                else if (range < 1000000000)
                {
                    range = Math.Round(range / 10000000) * 10000000;
                }
            }
            return range;
        }

        private void UpdateRangeLabel()
        {
            double range = CalculateRange(trackBarRadius);
            if (range >= 19113000/*200000*/)
            {
                range = 24000000;
                RangeLabel = "∞";
            }
            else
            {
                if (range >= 1000.0)
                {
                    RangeLabel = ((int)(range / 1000)).ToString() + " km";
                }
                else
                {
                    RangeLabel = ((int)range).ToString() + " m";
                }
            }
        }

        // New handling of range slider
        private int[] ranges = new int[]    // TODO: move to SpotComClient class?
        {
            30,
            77,
            124,
            171,
            218,
            265,
            312,
            359,
            406,
            453,
            500,
            625,
            750,
            875,
            1000,
            1125,
            1250,
            1375,
            1500,
            1625,
            1750,
            1875,
            2000,
            2125,
            2250,
            2375,
            2500,
            2625,
            2750,
            2875,
            3000,
            5350,
            7700,
            10050,
            12400,
            14750,
            17100,
            19450,
            21800,
            24150,
            26500,
            28850,
            31200,
            33550,
            35900,
            38250,
            40600,
            42950,
            45300,
            47650,
            50000,
            297500,
            545000,
            792500,
            1040000,
            1287500,
            1535000,
            1782500,
            2030000,
            2277500,
            2525000,
            2772500,
            3020000,
            3267500,
            3515000,
            3762500,
            4010000,
            4257500,
            4505000,
            4752500,
            5000000,
            5250000,
            5500000,
            5750000,
            6000000,
            6250000,
            6500000,
            6750000,
            7000000,
            7250000,
            7500000,
            7750000,
            8000000,
            8250000,
            8500000,
            8750000,
            9000000,
            9250000,
            9500000,
            9750000,
            10000000,
            11822600,
            13645200,
            15467800,
            17290400,
            19113000,
            19113000,
            19113000,
            19113000,
            19113000,
            19113000,
        };

        //private void buttonInvite_Click(object sender, EventArgs e)
        //{
        //    if (comboBoxChannel.Text.ToLower() == "facebook" && facebookID != "")
        //    {
        //        SendInviteToFacebookWall();
        //    }
        //    else
        //    {
        //        string subject = "Skreeky";
        //        string body = "I am on Skreeky now! (channel = " + comboBoxChannel.Text + ")";
        //        body += "%0a%0a";
        //        body += "Message sent from my Skreeky app%0aDownload at http://skreeky.com/download %0a";
        //        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("mailto:?subject=" + subject + "&body=" + body, ""));
        //    }
        //}

        //private void SendInviteToFacebookWall()
        //{
        //    try
        //    {
        //        Cursor.Current = Cursors.WaitCursor;
        //        string message = "I am on Skreeky now! (channel = Facebook). Message sent from my Skreeky app. Download at http://skreeky.com/download.";
        //        if (settings.FacebookCode != "" && dlg.PostWallMessage(settings.FacebookCode, message))
        //        {
        //            Cursor.Current = Cursors.Default;
        //            MessageBox.Show(Properties.Resources.facebookInviteSent, "Skreeky", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
        //            return;
        //        }
        //        else
        //        {
        //            Cursor.Current = Cursors.Default;
        //            dlg.ShowDialog();
        //            this.BringToFront();
        //            Cursor.Current = Cursors.WaitCursor;
        //            if (dlg.PostWallMessage(dlg.Code, message))
        //            {
        //                Cursor.Current = Cursors.Default;
        //                MessageBox.Show(Properties.Resources.facebookInviteSent, "Skreeky", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
        //                return;
        //            }
        //            else
        //            {
        //                // Failure
        //                Cursor.Current = Cursors.Default;
        //                MessageBox.Show(Properties.Resources.facebookError2, "Skreeky", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
        //            }
        //        }
        //    }
        //    catch
        //    {
        //        // Failure
        //        Cursor.Current = Cursors.Default;
        //        MessageBox.Show(Properties.Resources.facebookError2, "Skreeky", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
        //    }
        //}

        //private void menuItemOptions_Click(object sender, EventArgs e)
        //{
        //    FormOptions dlg = new FormOptions();
        //    dlg.TwitterUsername = settings.TwitterUsername;
        //    dlg.TwitterPassword = settings.TwitterPassword;
        //    dlg.ShowDialog();
        //    settings.TwitterUsername = dlg.TwitterUsername;
        //    settings.TwitterPassword = dlg.TwitterPassword;
        //}

        //private void checkBoxTwitter_CheckStateChanged(object sender, EventArgs e)
        //{
        //    bTwitter = checkBoxTwitter.Checked;
        //    if (bTwitter && settings.TwitterUsername.Trim() == "")
        //    {
        //        menuItemOptions_Click(sender, e);
        //        if (settings.TwitterUsername.Trim() == "")
        //        {
        //            checkBoxTwitter.Checked = false;
        //        }
        //    }
        //}

        //private void pictureBoxFacebook_Click(object sender, EventArgs e)
        //{
        //    comboBoxChannel.SelectedIndex = 6;
        //}

        //private void pictureBoxDislike_Click(object sender, EventArgs e)
        //{
        //    if (lastGotMessage != null)
        //    {
        //        Send("BLCK: " + lastGotMessage);
        //    }
        //}

        //private void pictureBoxRepeat_Click(object sender, EventArgs e)
        //{
        //    if (lastGotMessage != null)
        //    {
        //        new Thread(new ThreadStart(RepeatPlay)).Start();
        //    }
        //}

        //private void RepeatPlay()
        //{
        //    string filename = DownloadFile(lastGotMessage);
        //    PlayAudioFile(filename);
        //}

        //private void menuItemSendPhoto_Click(object sender, EventArgs e)
        //{
        //    object cameraEnabled = Microsoft.WindowsMobile.Status.SystemState.GetValue(Microsoft.WindowsMobile.Status.SystemProperty.CameraPresent);
        //    if (null != cameraEnabled && 0 == (int)cameraEnabled)
        //    {
        //        MessageBox.Show("The camera is disabled", Text, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
        //        return;
        //    }
        //    try
        //    {
        //        using (CameraCaptureDialog dlg = new CameraCaptureDialog())
        //        {
        //            dlg.Owner = this;
        //            dlg.StillQuality = CameraCaptureStillQuality.Low;
        //            dlg.Resolution = new Size(320, 240);
        //            dlg.Mode = CameraCaptureMode.Still;
        //            if (dlg.ShowDialog() == DialogResult.OK)
        //            {
        //                BinaryReader br = new BinaryReader(File.OpenRead(dlg.FileName));
        //                byte[] data = br.ReadBytes(int.MaxValue);
        //                br.Close();
        //                SpotComWS.Service1 service = new SpotComWS.Service1();
        //                service.Url = SERVICE_URL;
        //                service.BeginSharePhoto(username, latitude, longitude, data, ChannelFilter, Path.GetExtension(dlg.FileName).Replace(".", ""), new AsyncCallback(SharePhotoCallback), service);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Photo capture error: " + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
        //    }
        //    /*
        //                try
        //                {
        //                    CameraCaptureDialog ?
        //                    SelectPictureDialog pickerDialog = new SelectPictureDialog();
        //                    pickerDialog.Filter = "Image Files (*.BMP;*.JPG)|*.BMP;*.JPG";
        //                    pickerDialog.Title = "Select an image file";
        //                    if (pickerDialog.ShowDialog() == DialogResult.OK)
        //                    {
        //                        Bitmap bmp = new Bitmap(pickerDialog.FileName);
        //                        //http://social.msdn.microsoft.com/Forums/en/windowsmobiledev/thread/d285f3af-717d-472a-aa6d-c84f2959482c 

        //                    }
        //                }
        //                catch (Exception ex)
        //                {
        //                    MessageBox.Show(ex.Message);
        //                }
        //    */
        //}

        //private void SharePhotoCallback(IAsyncResult result)
        //{
        //    try
        //    {
        //        SpotComWS.Service1 service = (SpotComWS.Service1)result.AsyncState;
        //        service.EndSharePhoto(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        //MessageBox.Show(ex.Message);
        //        MessageBox.Show("Error: " + ex.Message, "Skreeky");
        //    }
        //    finally
        //    {
        //        Cursor.Current = Cursors.Default;
        //    }
        //}

        //private void timerPhoto_Tick(object sender, EventArgs e)
        //{
        //    pictureBoxPhoto.Visible = false;
        //    if (photoQueue.Count > 0)
        //    {
        //        string url = photoQueue.Dequeue();
        //        try
        //        {
        //            timerPhoto.Enabled = false;
        //            string filename = DownloadFile(url);
        //            Bitmap bmp = new Bitmap(filename);
        //            pictureBoxPhoto.Image = bmp;
        //            pictureBoxPhoto.Visible = true;
        //            File.Delete(filename);
        //        }
        //        finally
        //        {
        //            timerPhoto.Enabled = true;
        //        }
        //    }
        //}
    }
}
