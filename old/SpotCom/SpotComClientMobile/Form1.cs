using System;

using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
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

// 1.3.5.24 => Language filter support, upgraded HELO and INFO, svenska, bättre WAV-format (8kHz, 1 kanal), nya connected- och gps-ikoner.
// 1.3.5.25 => samma som ovan men med .NET compact deployment
// 1.4.6.26 => fritext-kanalfält (utan .NET compact deployment) + port 443 istället för port 81, "WinMo,6"
// 1.4.6.28 => fixed channel name error, changed Upload call to BeginUpload (to avoid deadlock when disconnected from network)
// 1.5.6.29 => "WinMo,7", invoke for media player control usage, deletes temporary audio files
// 1.5.6.30 => fixat så att landscape är ok
// 1.5.6.31 => som ovan med .NET compact deployment
// 1.5.6.32 => utan .NET, med 13-årsfråga
// 1.6.6.34 => med invite-knapp, utan .NET
// 1.6.6.35 => med .NET
// 1.7.6.36 => med twitter post (dolda) och facebook-integration, "WinMo,8"
// 1.7.6.37 => buggfix sw.Flush() efter FBID/FBFR skickat
// 1.7.6.39 => MAX_TALK_TIME_MS = 10000 = 10s (förut var det 5s), sparar kanalnamn i settings
// 1.7.6.40 => Facebook-invite fungerar, facebook-knapp bredvid channel-combobox
// 1.7.6.41 => utan .NET
// 1.7.6.42 => "WinMo, 9", avslutades inte vid exit (pga windows media player-kontrollen saknade relase)
// 1.8.6.43 => som 1.7.6.42 fast med "1.8"
// 1.8.6.44 => med .NET
// 1.9.6.45 => utan .NET med dislike- och repeat-knappar, skicka foto-funktion, "WinMo,10"
// 1.9.6.48 => utan .NET, skicka foto-funktion avstängd
// 1.9.6.49 => a-z och - nu med i tillåtna tecken för kanalnamn
// 1.9.6.50 => tagit bort Send Photo från menu => på marketplace
// 1.9.6.51 => med .NET
// 2.0.6.52 => med foto-funktion påslagen
// 2.0.6.53 => fixat timeout på foto och stretch (SizeMode.CenterImage), "WinMo,11", utan .NET
namespace Skreeky
{
    public partial class Form1 : Form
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

        // SpotCom constants
#if false//DEBUG
        private string SERVER_ADDR = "skreeky.net";
        private string SERVICE_URL = "http://skreeky.net/SpotComWS/Service1.asmx";
#else
        private string SERVER_ADDR = "skreeky.com";
        private string SERVICE_URL = "http://skreeky.com/SpotComWS/Service1.asmx"; // TODO_RELEASE: change
#endif
        private int SERVER_PORT = 443;   // TODO_RELEASE: change
        private const int MAX_TALK_TIME_MS = 10000;
        //private const int RADIUS_IN_METERS = 500;   // TODO: move to settings?
        private string SETTINGS_FILENAME = "skreeky.ini";

        private int totalClients = -1;
        private int clientsWithinMyRadius = -1;

        private int[] radius = new int[] { 30, 200, 1000, int.MaxValue };

        private WMPLib.WindowsMediaPlayerClass player = new WMPLib.WindowsMediaPlayerClass();
        private string playerFilename = "";
        //private AutoResetEvent finishedPlaying = new AutoResetEvent(false);

        [System.Runtime.InteropServices.DllImport("coredll")]
        extern static void SystemIdleTimerReset();

        private string lastGotMessage = null;

        public Form1()
        {
            InitializeComponent();

            try
            {
                settings = Settings.Load(Path.Combine(StartupPath, SETTINGS_FILENAME));
                comboBoxChannel.Text = settings.Channel;
            }
            catch
            {
                comboBoxChannel.SelectedIndex = 0;
            }
            //player.StatusChange += new WMPLib._WMPOCXEvents_StatusChangeEventHandler(player_StatusChange);
            //Text += " " + System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;

            //(buttonTalk as Control).MouseUp += new MouseEventHandler(Form1_MouseUp);
            //(buttonTalk as Control).MouseDown += new MouseEventHandler(Form1_MouseDown);
            //trackBarRadius.Value = 1;
            username = ""; // Guid.NewGuid().ToString();
            //comboBoxChannel.SelectedIndex = 0;
            try
            {
                //webBrowser.Navigate(new Uri("file://" + Path.Combine(StartupPath, "banner.htm"), UriKind.RelativeOrAbsolute));
                webBrowser.Navigate(new Uri("http://skreeky.com/banner.htm", UriKind.RelativeOrAbsolute));
            }
            catch
            {
            }
            timerStartup.Enabled = true;
            AdjustLocations();
            //if(pictureBoxTalk.Bottom >= webBrowser.Top)
            ////if (Screen.PrimaryScreen.Bounds.Height < 320)
            //{
            //    webBrowser.Visible = false;
            //}
            //else
            //{
            //    //pictureBoxTalk.Top += pictureBoxTalk.Height / 4;
            //    //pictureBoxTalkDisabled.Top += pictureBoxTalkDisabled.Height / 4;
            //}
            trackBarRadius.Focus();
           // player.StatusChange += new WMPLib._WMPOCXEvents_StatusChangeEventHandler(player_StatusChange);
            menuItem1.MenuItems.Remove(menuItemOptions);
            //menuItem1.MenuItems.Remove(menuItemSendPhoto);
        }

        //void player_StatusChange()
        //{
        //    try
        //    {
        //        if (player.status == "Stopped" && playerFilename != "")
        //        {
        //            try
        //            {
        //                File.Delete(playerFilename);
        //                playerFilename = "";
        //            }
        //            catch
        //            {
        //            }
        //        }
        //    }
        //    catch
        //    {
        //    }
        //}

        //void player_StatusChange()
        //{
        //    finishedPlaying.Set();  // signal finished playing audio file
        //}

        private string StartupPath
        {
            get
            {
                return System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().GetModules()[0].FullyQualifiedName);
            }
        }

        private void Startup()
        {
            ConnectToServer();
            if (MessageBox.Show(Properties.Resources.question1, "Skreeky", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
            {
                gps.LocationChanged += new LocationChangedEventHandler(gps_LocationChanged);
            }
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

        void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (CanCommunicate())
            {
                StartRecording();
            }
        }

        void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            StopRecording();
        }

        private bool roamingWarningDisplayed = false;
        private bool canCommunicate = false;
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
            try
            {
                if (this.InvokeRequired)
                {
                    checkBoxConnected.Invoke(new UpdateUIDelegate(UpdateUI));
                }
                else
                {
                    checkBoxConnected.Checked = client.Client.Connected;
                    checkBoxGps.Checked = HasPosition;
                    //buttonTalk.Enabled = checkBoxConnected.Checked && CanTalk && (username != "");
                    textBoxChannelFilter.Enabled = true;// HasPosition;
                    comboBoxChannel.Enabled = true;// HasPosition;
                    trackBarRadius.Enabled = true;// HasPosition;
                    pictureBoxTalk.Visible = checkBoxConnected.Checked && !recording;
                    if (client.Client.Connected && totalClients != -1)
                    {
                        labelTotalClients.Text = Properties.Resources.users + totalClients.ToString();
                        labelClientsNear.Text = Properties.Resources.peers + clientsWithinMyRadius.ToString();
                    }
                    else
                    {
                        labelTotalClients.Text = Properties.Resources.users + "-";
                        labelClientsNear.Text = Properties.Resources.peers + "-";
                    }
                    UpdateRangeLabel();

                    pictureBoxConnected.Visible = client.Client.Connected;
                    pictureBoxGps.Visible = HasPosition;
                    pictureBoxConnectedOff.Visible = !client.Client.Connected;
                    pictureBoxGpsOff.Visible = !HasPosition;
                    pictureBoxRepeat.Enabled = (lastGotMessage != null);
                    pictureBoxDislike.Enabled = client.Client.Connected && (lastGotMessage != null);
                }
            }
            catch
            {
            }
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
                        else if (bTwitter)
                        {
                            try
                            {
                                // TODO: change to using message timestamp or use other message than GOT:?
#if DEBUG
                                settings.TwitterUsername = "skreeky";
                                settings.TwitterPassword = "Acce1er@nd0";
#endif
                                Twitter.PostTweet(settings.TwitterUsername, settings.TwitterPassword, "Skreeky: " + message.Substring(5));
                            }
                            catch
                            {
                                throw new Exception(Properties.Resources.twitterError);
                                //MessageBox.Show(Properties.Resources.twitterError, "Skreeky", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                            }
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
                    else if (message.StartsWith("AD:"))
                    {
                        try
                        {
                            Match m = Regex.Match(message, @"AD:\s+(.+)");
                            adQueue.Enqueue(m.Groups[1].Value);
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
                    else if (message.StartsWith("FOTO:"))
                    {
                        try
                        {
                            Match m = Regex.Match(message, @"FOTO:\s+(.+)");
                            photoQueue.Enqueue(m.Groups[1].Value);
                            UpdateUI();
                        }
                        catch
                        {
                        }
                    }
                    else
                    {
                        //MessageBox.Show(message);
                        // TODO: add message to log window?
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

        private void buttonTalk_Click(object sender, EventArgs e)
        {
            //StartRecording();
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
            // TODO: start audio recording
            //waveInStream = new WaveInStream(0, new WaveFormat(11025, 8, 1), this);
            //writer = new WaveFileWriter(audioFilename, waveInStream.WaveFormat);
            //waveInStream.DataAvailable += new EventHandler<WaveInEventArgs>(waveInStream_DataAvailable);
            //waveInStream.RecordingStopped += new EventHandler(waveInStream_RecordingStopped);
            //waveInStream.StartRecording();

            //buttonTalk.Enabled = false;
            pictureBoxTalk.Visible = false;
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
                    // TODO: waveInStream.Flush();
                    //waveInStream.StopRecording();
                    //waveInStream.Flush();
                    //waveInStream.Dispose();
                    //waveInStream = null;
                    //writer.Close();
                    //writer = null;

                    //buttonTalk.Enabled = false;
                    //pictureBoxTalk.Visible = false;
                    //buttonTalk.Enabled = true;
                    pictureBoxTalk.Visible = true;

                    // Upload file
                    FileStream fs = new FileStream(audioFilename, FileMode.Open);
                    BinaryReader br = new BinaryReader(fs);
                    byte[] data = br.ReadBytes((int)fs.Length);
                    br.Close();
                    SpotComWS.Service1 service = new SpotComWS.Service1();
                    service.Url = SERVICE_URL;
                    //service.Url = Properties.Settings.Default.SpotComClientWin_SpotComWS_Service1;
                    //string d = System.Globalization.NumberFormatInfo.CurrentInfo.CurrencyDecimalSeparator;
                    //latitude = double.Parse(textBoxLat.Text.Replace(".", d));
                    //longitude = double.Parse(textBoxLong.Text.Replace(".", d));
                    
                    //service.Upload(username, latitude, longitude, data, ChannelFilter);
                    // TODO: change to new upload function!!! (takes file extension)
                    service.BeginUpload(username, latitude, longitude, data, ChannelFilter, new AsyncCallback(UploadCallback), service);

                    Debug.WriteLine("...sent!");
                    try
                    {
                        File.Delete(audioFilename);
                    }
                    catch
                    {
                    }
                    //buttonTalk.Enabled = true;
                    //pictureBoxTalk.Visible = true;
                }
                catch(Exception ex)
                {
                    //MessageBox.Show(ex.Message);
                    MessageBox.Show(Properties.Resources.error1, "Skreeky");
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
                //MessageBox.Show(ex.Message);
                MessageBox.Show(Properties.Resources.error1, "Skreeky");
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        private void Form1_Closing(object sender, CancelEventArgs e)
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
            settings.Save(Path.Combine(StartupPath, SETTINGS_FILENAME));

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

        private void menuItemExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void timerRecording_Tick(object sender, EventArgs e)
        {
            timerRecording.Enabled = false;
            StopRecording();
        }

        private bool CanTalk = false;

        private bool HasPosition
        {
            get
            {
//#if DEBUG
//                return true;
//#endif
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
                        // WinMo,10 => dislike, replay, send photo
                        // WinMo,11 => send photo active
                        string language = SystemInfo.GetCurrentLanguage();
                        string deviceID = DeviceInfo.GetDeviceID("SkreekyApp");
                        string helo = "HELO: WinMo,11," + language + "," + deviceID + ",MP3";    // TODO_RELEASE
                        //helo = "HELO: WinMo,5";
                        sw.WriteLine(helo);
                        sw.Flush();
                        return;
                    }
                }

                if (IsConnected)
                {
                    // TODO: take lat and long from GPS
                    string d = System.Globalization.NumberFormatInfo.CurrentInfo.CurrencyDecimalSeparator;
                    //latitude = double.Parse(textBoxLat.Text.Replace(".", d));
                    //longitude = double.Parse(textBoxLong.Text.Replace(".", d));

                    // Send INFO message
                    StreamWriter sw = new StreamWriter(client.GetStream());
                    //int radiusInMeters = radius[trackBarRadius.Value];
                    int radiusInMeters = (int)CalculateRange(trackBarRadius.Value);
                    //sw.WriteLine("INFO: " + latitude.ToString().Replace(d, ".") + "," + longitude.ToString().Replace(d, ".") + "," + 
                    //    radiusInMeters + "," + "MP3" + "," + ChannelFilter + "," + (HasPosition ? 1:0));
                    sw.WriteLine("INFO: " + latitude.ToString().Replace(d, ".") + "," + longitude.ToString().Replace(d, ".") + "," +
                        radiusInMeters + "," + "MP3" + "," + ChannelFilter + "," + (HasPosition ? 1 : 0) + "," + (LanguageFilter ? 1 : 0));
                    sw.Flush();
                }

                if (IsConnected)
                {
                    if (facebookID != "" && !facebookDataSent)
                    {
                        try
                        {
                            StreamWriter sw = new StreamWriter(client.GetStream());
                            sw.WriteLine("FBID: " + facebookID);
                            sw.Flush();
                            foreach (string friendID in facebookFriendIDs)
                            {
                                sw.WriteLine("FBFR: " + friendID);
                            }
                            sw.Flush();
                            facebookDataSent = true;
                        }
                        catch
                        {
                        }
                    }
                }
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

        private delegate void PlayAudioFileDelegate(string filename);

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
            // OLD
            /*System.Media.SoundPlayer player = new System.Media.SoundPlayer();
            player.Stream = new StreamReader(filename).BaseStream;
            player.PlaySync();
            player.Stream.Close();
            player.Dispose();*/
        }

        //private delegate void SetChannelFilterDelegate(string filter);
        //private void SetChannelFilter(string filter)
        //{
        //    if (textBoxChannelFilter.InvokeRequired)
        //    {
        //        textBoxChannelFilter.Invoke(new SetChannelFilterDelegate(SetChannelFilter), filter);
        //    }
        //    else
        //    {
        //        textBoxChannelFilter.Text = filter;
        //    }
        //}

        private delegate string GetChannelFilterDelegate();
        private string GetChannelFilter()
        {
            if (comboBoxChannel.InvokeRequired)
            {
                return (string)comboBoxChannel.Invoke(new GetChannelFilterDelegate(GetChannelFilter));
            }
            else
            {
                if (checkBoxLanguageFilter.Checked)
                {
                    return comboBoxChannel.Text + "-" + SystemInfo.GetCurrentLanguage();
                }
                else
                {
                    return comboBoxChannel.Text;
                }
            }
        }

        private delegate bool GetLanguageFilterDelegate();
        private bool GetLanguageFilter()
        {
            if (checkBoxLanguageFilter.InvokeRequired)
            {
                return (bool)checkBoxLanguageFilter.Invoke(new GetLanguageFilterDelegate(GetLanguageFilter));
            }
            else
            {
                return checkBoxLanguageFilter.Checked;
            }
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

        private void menuItemAbout_Click(object sender, EventArgs e)
        {
            new FormAbout().ShowDialog();
        }

        private bool adShown = false;
        private void timerAd_Tick(object sender, EventArgs e)
        {
            if (adQueue.Count > 0)
            {
                string url = adQueue.Dequeue();
                webBrowser.Navigate(new Uri(url, UriKind.RelativeOrAbsolute));
                adShown = true;
            }
            else
            {
                if (adShown)
                {
                    //webBrowser.Navigate(new Uri("file://" + Path.Combine(StartupPath, "banner.htm"), UriKind.RelativeOrAbsolute));
                    webBrowser.Navigate(new Uri("http://skreeky.com/banner.htm", UriKind.RelativeOrAbsolute));
                    adShown = false;
                }
            }
        }

        private void timerMessage_Tick(object sender, EventArgs e)
        {
            if (messageQueue.Count > 0)
            {
                string message = messageQueue.Dequeue();
                MessageBox.Show(message, "Skreeky");
            }
        }

        private void TimerInfoTick()
        {
            if (timerInfo.Enabled)
            {
                timerInfo.Enabled = false;
                timerInfo.Interval = 400;
                timerInfo.Enabled = true;
                //timerInfo_Tick(this, EventArgs.Empty);
            }
        }

        private void textBoxChannelFilter_TextChanged(object sender, EventArgs e)
        {
            TimerInfoTick();
        }

        private void trackBarRadius_ValueChanged(object sender, EventArgs e)
        {
            UpdateRangeLabel();
            TimerInfoTick();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            TimerInfoTick();
            ConnectToFacebook();
        }

        private delegate void ConnectToFacebookDelegate();
        private void ConnectToFacebook()
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new ConnectToFacebookDelegate(ConnectToFacebook));
            }
            else
            {
                if (comboBoxChannel.Text.ToLower() == "facebook")
                {
                    if (facebookID == "")
                    {
                        try
                        {
                            if (settings.FacebookCode != "" && dlg.RetrieveFacebookData(settings.FacebookCode))
                            {
                                // Success
                                facebookID = dlg.FacebookID;
                                facebookFriendIDs = dlg.FacebookFriendIDs.ToArray();
                            }
                            else
                            {
                                dlg.ShowDialog();
                                this.BringToFront();
                                if (dlg.RetrieveFacebookData(dlg.Code))
                                {
                                    settings.FacebookCode = dlg.Code;
                                    facebookID = dlg.FacebookID;
                                    facebookFriendIDs = dlg.FacebookFriendIDs.ToArray();
                                }
                                else
                                {
                                    // Failure
                                    MessageBox.Show(Properties.Resources.facebookError1, "Skreeky", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                                    comboBoxChannel.Text = "ALL";
                                }
                            }
                        }
                        catch
                        {
                            // Failure
                            MessageBox.Show(Properties.Resources.facebookError1, "Skreeky", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                            comboBoxChannel.Text = "ALL";
                        }
                    }
                }
            }
        }

        private void timerStartup_Tick(object sender, EventArgs e)
        {
            timerStartup.Enabled = false;
            if (MessageBox.Show(Properties.Resources.question3, "Skreeky", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.No)
            {
                Close();
            }
            else if (MessageBox.Show(Properties.Resources.question4, "Skreeky", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.No)
            {
                Close();
            }
            else
            {
                Startup();
            }
        }

        private double CalculateRange(int sliderValue)
        {
	        double range = sliderValue;
	        //range = Math.Pow(range, 6.0) + 30.0;
            range = ranges[sliderValue];
            if (range >= 19113000) 
	        {
		        range = 24000000;
	        }
	        else
	        {
		        if(range < 1000)
		        {
			        range = Math.Round(range / 10) * 10;
		        }
		        else if(range < 10000)
		        {
			        range = Math.Round(range / 100) * 100;
		        }
		        else if(range < 100000)
		        {
			        range = Math.Round(range / 1000) * 1000;
		        }
		        else if(range < 1000000)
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
            //double range = CalculateRange(trackBarRadius.Value / 100.0);
            double range = CalculateRange(trackBarRadius.Value);
            if (range >= 19113000/*200000*/)
            {
                range = 24000000;
                labelRange.Text = "∞";
            }
            else
            {
                if (range >= 1000.0)
                {
                    labelRange.Text = ((int)(range / 1000)).ToString() + " km";
                }
                else
                {
                    labelRange.Text = ((int)range).ToString() + " m";
                }
            }
        }

        private void checkBoxLanguageFilter_CheckStateChanged(object sender, EventArgs e)
        {
            TimerInfoTick();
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

        private void comboBoxChannel_TextChanged(object sender, EventArgs e)
        {
            if (comboBoxChannel.Text.Trim() == "")
            {
                comboBoxChannel.Text = "ALL";
            }
            ConnectToFacebook();
//#if DEBUG
//            const string ALLOWED = "ABCDEFGHIJKLMNOPQRSTUVWXYZ01234567890-abcdefghijklmnopqrstuvwxyz";
//            comboBoxChannel.Text = comboBoxChannel.Text.ToUpper();
//#else
//            const string ALLOWED = "ABCDEFGHIJKLMNOPQRSTUVWXYZ01234567890";
//#endif
//            string filter = "";
//            foreach (char ch in comboBoxChannel.Text)
//            {
//                if (ALLOWED.Contains(new string(ch, 1)))
//                {
//                    filter += ch;
//                }
//            }
//            if (filter != comboBoxChannel.Text)
//            {
//                comboBoxChannel.Text = filter;
//            }
        }

        private void comboBoxChannel_KeyPress(object sender, KeyPressEventArgs e)
        {
            const string ALLOWED = "ABCDEFGHIJKLMNOPQRSTUVWXYZ01234567890-abcdefghijklmnopqrstuvwxyz\r\b";
            if (!ALLOWED.Contains(new string(e.KeyChar, 1)))
            {
                e.Handled = true;
            }
        }
#if DEBUG
        private static int dir = 0;
#endif
        private void Form1_Click(object sender, EventArgs e)
        {
#if DEBUG
            dir++;
            switch (dir % 4)
            {
                case 0:
                    Microsoft.WindowsCE.Forms.SystemSettings.ScreenOrientation = Microsoft.WindowsCE.Forms.ScreenOrientation.Angle0;
                    break;
                case 1:
                    Microsoft.WindowsCE.Forms.SystemSettings.ScreenOrientation = Microsoft.WindowsCE.Forms.ScreenOrientation.Angle90;
                    break;
                case 2:
                    Microsoft.WindowsCE.Forms.SystemSettings.ScreenOrientation = Microsoft.WindowsCE.Forms.ScreenOrientation.Angle180;
                    break;
                case 3:
                    Microsoft.WindowsCE.Forms.SystemSettings.ScreenOrientation = Microsoft.WindowsCE.Forms.ScreenOrientation.Angle270;
                    break;
            }
            AdjustLocations();
#endif
        }

        private void AdjustLocations()
        {
            webBrowser.Visible = !(pictureBoxTalk.Bottom >= webBrowser.Top);
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            AdjustLocations();
        }

        private void buttonInvite_Click(object sender, EventArgs e)
        {
            if (comboBoxChannel.Text.ToLower() == "facebook" && facebookID != "")
            {
                SendInviteToFacebookWall();
            }
            else
            {
                string subject = "Skreeky";
                string body = "I am on Skreeky now! (channel = " + comboBoxChannel.Text + ")";
                body += "%0a%0a";
                body += "Message sent from my Skreeky app%0aDownload at http://skreeky.com/download %0a";
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("mailto:?subject=" + subject + "&body=" + body, ""));
            }
        }

        private void SendInviteToFacebookWall()
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                string message = "I am on Skreeky now! (channel = Facebook). Message sent from my Skreeky app. Download at http://skreeky.com/download.";
                if (settings.FacebookCode != "" && dlg.PostWallMessage(settings.FacebookCode, message))
                {
                    Cursor.Current = Cursors.Default;
                    MessageBox.Show(Properties.Resources.facebookInviteSent, "Skreeky", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
                    return;
                }
                else
                {
                    Cursor.Current = Cursors.Default;
                    dlg.ShowDialog();
                    this.BringToFront();
                    Cursor.Current = Cursors.WaitCursor;
                    if (dlg.PostWallMessage(dlg.Code, message))
                    {
                        Cursor.Current = Cursors.Default;
                        MessageBox.Show(Properties.Resources.facebookInviteSent, "Skreeky", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
                        return;
                    }
                    else
                    {
                        // Failure
                        Cursor.Current = Cursors.Default;
                        MessageBox.Show(Properties.Resources.facebookError2, "Skreeky", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                    }
                }
            }
            catch
            {
                // Failure
                Cursor.Current = Cursors.Default;
                MessageBox.Show(Properties.Resources.facebookError2, "Skreeky", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
            }
        }

        private void menuItemOptions_Click(object sender, EventArgs e)
        {
            FormOptions dlg = new FormOptions();
            dlg.TwitterUsername = settings.TwitterUsername;
            dlg.TwitterPassword = settings.TwitterPassword;
            dlg.ShowDialog();
            settings.TwitterUsername = dlg.TwitterUsername;
            settings.TwitterPassword = dlg.TwitterPassword;
        }

        private void checkBoxTwitter_CheckStateChanged(object sender, EventArgs e)
        {
            bTwitter = checkBoxTwitter.Checked;
            if (bTwitter && settings.TwitterUsername.Trim() == "")
            {
                menuItemOptions_Click(sender, e);
                if (settings.TwitterUsername.Trim() == "")
                {
                    checkBoxTwitter.Checked = false;
                }
            }
        }

        private void pictureBoxFacebook_Click(object sender, EventArgs e)
        {
            comboBoxChannel.SelectedIndex = 6;
        }

        private void pictureBoxDislike_Click(object sender, EventArgs e)
        {
            if (lastGotMessage != null)
            {
                Send("BLCK: " + lastGotMessage);
            }
        }

        private void pictureBoxRepeat_Click(object sender, EventArgs e)
        {
            if (lastGotMessage != null)
            {
                new Thread(new ThreadStart(RepeatPlay)).Start();
            }
        }

        private void RepeatPlay()
        {
            string filename = DownloadFile(lastGotMessage);
            PlayAudioFile(filename);
        }

        private void menuItemSendPhoto_Click(object sender, EventArgs e)
        {
            object cameraEnabled = Microsoft.WindowsMobile.Status.SystemState.GetValue(Microsoft.WindowsMobile.Status.SystemProperty.CameraPresent);
            if (null != cameraEnabled && 0 == (int)cameraEnabled)
            {
                MessageBox.Show("The camera is disabled", Text, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
                return;
            }
            try
            {
                using(CameraCaptureDialog dlg = new CameraCaptureDialog())
                {
                    dlg.Owner = this;
                    dlg.StillQuality = CameraCaptureStillQuality.Low;
                    dlg.Resolution = new Size(320, 240);
                    dlg.Mode = CameraCaptureMode.Still;
                    if (dlg.ShowDialog() == DialogResult.OK)
                    {
                        int size = (int)new FileInfo(dlg.FileName).Length;
                        BinaryReader br = new BinaryReader(File.OpenRead(dlg.FileName));
                        byte[] data = br.ReadBytes(size);
                        br.Close();
                        SpotComWS.Service1 service = new SpotComWS.Service1();
                        service.Url = SERVICE_URL;
                        service.BeginSharePhoto(username, latitude, longitude, data, ChannelFilter, Path.GetExtension(dlg.FileName).Replace(".", ""), new AsyncCallback(SharePhotoCallback), service);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Photo capture error: " + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                MessageBox.Show(ex.StackTrace);
            }
/*
            try
            {
                CameraCaptureDialog ?
                SelectPictureDialog pickerDialog = new SelectPictureDialog();
                pickerDialog.Filter = "Image Files (*.BMP;*.JPG)|*.BMP;*.JPG";
                pickerDialog.Title = "Select an image file";
                if (pickerDialog.ShowDialog() == DialogResult.OK)
                {
                    Bitmap bmp = new Bitmap(pickerDialog.FileName);
                    //http://social.msdn.microsoft.com/Forums/en/windowsmobiledev/thread/d285f3af-717d-472a-aa6d-c84f2959482c 

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
*/
        }

        private void SharePhotoCallback(IAsyncResult result)
        {
            try
            {
                SpotComWS.Service1 service = (SpotComWS.Service1)result.AsyncState;
                service.EndSharePhoto(result);
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message);
                MessageBox.Show("Error: " + ex.Message, "Skreeky");
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        private void timerPhoto_Tick(object sender, EventArgs e)
        {
            //pictureBoxPhoto.Visible = false;
            if (photoQueue.Count > 0)
            {
                string url = photoQueue.Dequeue();
                try
                {
                    timerPhoto.Enabled = false;
                    string filename = DownloadFile(url);
                    Bitmap bmp = new Bitmap(filename);
                    pictureBoxPhoto.Image = bmp;
                    pictureBoxPhoto.Visible = true;
                    File.Delete(filename);
                }
                finally
                {
                    timerPhoto.Enabled = true;
                }
            }
        }

        private void pictureBoxPhoto_Click(object sender, EventArgs e)
        {
            pictureBoxPhoto.Visible = false;
        }
    }
}