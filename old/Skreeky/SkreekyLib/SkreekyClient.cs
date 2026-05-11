using System;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Net.Sockets;
using System.Text;
using System.IO;
using System.Diagnostics;
using System.Windows.Threading;
using System.Text.RegularExpressions;
using System.ServiceModel;
using System.Globalization;
using System.ComponentModel;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Threading;

namespace SkreekyLib
{
    public class SkreekyClient : INotifyPropertyChanged
    {
        //private WebClient client;
        //private DateTime startTime;
        //private bool recording;
        //private string audioFilename;
        private double latitude = 0.0;
        private double longitude = 0.0;
        private string username;
        private DateTime lastPositionAt = DateTime.MinValue;
        //private Queue<string> messageQueue = new Queue<string>();
        //private Queue<string> adQueue = new Queue<string>();
        private bool bHeloSent = false;
        //private bool bTwitter = false;
        //private string facebookID = "";
        //private string[] facebookFriendIDs = null;
        //private bool facebookDataSent = false;

        // Skreeky service constants
        private string SERVER_ADDR = "skreeky.com";
        private string SERVICE_URL = "http://skreeky.com/SpotComWS/Service1.asmx";
        private int SERVER_PORT = 443;
        private const int VERSION_NUMBER = 2;
        public string VERSION_NAME = "WP7";

        private const int MAX_TALK_TIME_MS = 10000;
        private int totalClients = -1;
        private int clientsWithinMyRadius = -1;

        //        public string SkreekyProxyAddress = "http://localhost:50341/SkreekyWebRouter/default.aspx";
        public string SkreekyProxyAddress = "http://skreeky.com/router/default.aspx";

        public delegate void PlayAudioFileDelegate(string url);
        public event PlayAudioFileDelegate PlayAudioFile;

        public delegate void ShowPhotoDelegate(string url);
        public event ShowPhotoDelegate ShowPhoto;
        public event ShowPhotoDelegate GotPhoto;       // got any photo (including own)

        public delegate void ShowMessageDelegate(string messageText);
        public event ShowMessageDelegate GotMessage;       // got any photo (including own)

        public delegate void UpdatedDelegate();
        public event UpdatedDelegate Updated;

        public delegate void GetPhotosCompletedDelegate(bool error, PhotoInfo[] photoInfos);
        public event GetPhotosCompletedDelegate GetPhotosCompleted;

        private string channel = "ALL-en";
        private DispatcherTimer timer = new DispatcherTimer();
        private bool listening;
        private string language = "en";
        private DateTime infoSentAt;
        private bool bHeloReceived = false;
        private DateTime heloSentAt;
        private int messagesReceived;
        private int photosReceived;
        private bool canTalk = false;

        private int rangeValue = 100;

        public class PhotoInfo
        {
            public double Distance { get; set; }
            public DateTime Timestamp { get; set; }
            public string Url { get; set; }
        }

        public bool CanTalk
        {
            get
            {
                return canTalk;
            }
            set
            {
                if (canTalk != value)
                {
                    canTalk = value;
                    NotifyPropertyChanged("CanTalk");
                }
            }
        }

        public enum ClientState
        {
            Disconnected,
            Connecting,
            Connected,
            Uploading,
            Downloading,
            NoNetwork,
        }
        public ClientState state;

        #region Range data
        private static readonly int[] RANGES_VECTOR = new int[]    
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
        #endregion

        public SkreekyClient()
        {
            Initialize();
        }

        public void Start()
        {
            // Setup info timer
            timer.Tick += new EventHandler(timer_Tick);
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Start();

            // Get current language (e.g. en, sv, de)
            language = CultureInfo.CurrentCulture.Name.Substring(0, 2);

            //Initialize();

            UpdateUI();
        }

        private void Initialize()
        {
            username = "";
            // TODO: set all variables here
            listening = false;
            bHeloSent = false;
            infoSentAt = DateTime.MinValue;
            bHeloReceived = false;
            heloSentAt = DateTime.MinValue;
            state = ClientState.Disconnected;
            totalClients = 1;
            clientsWithinMyRadius = 1;
            messagesReceived = 0;
            photosReceived = 0;
            canTalk = false;
        }

        public ClientState State
        {
            get
            {
                return state;
            }
            private set
            {
                state = value;
                UpdateUI();
            }
        }

        public int Peers
        {
            get
            {
                return clientsWithinMyRadius;
            }
        }

        public int TotalUsers
        {
            get
            {
                return totalClients;
            }
        }

        public int MessagesReceived
        {
            get
            {
                return messagesReceived;
            }
        }

        public int PhotosReceived
        {
            get
            {
                return photosReceived;
            }
        }

        void timer_Tick(object sender, EventArgs e)
        {
            try
            {


                // TODO: check socket connection => timeout => disconnect/close???
                if (socket == null)
                {
                    State = ClientState.Disconnected;
                    Connect(SERVER_ADDR, SERVER_PORT);
                }
                else if (!socket.Connected)
                {
                    if (SocketTimeout)
                    {
                        // Try and reconnect
                        socket = null;
                    }
                }
                else
                {
                    if (!bHeloSent)
                    {
                        SendHelo();
                        bHeloSent = true;
                        heloSentAt = DateTime.Now;
                        State = ClientState.Connecting;
                    }

                    if (!NetworkInterface.GetIsNetworkAvailable())
                    {
                        State = ClientState.NoNetwork;
                    }
                    else
                    {
                        if (socket.Connected && !receiving)
                        {
                            Receive();
                        }
                    }

                    if (DateTime.Now.Subtract(infoSentAt).TotalSeconds > 10)
                    {
                        if (bHeloSent && !bHeloReceived && DateTime.Now.Subtract(heloSentAt).TotalSeconds > 5)
                        {
                            // Resent HELO
                            bHeloSent = false;
                        }
                        SendInfo();
                        infoSentAt = DateTime.Now;
                    }

                    // TODO: handle sending of Helo at start...
                    if (!listening)
                    {
                        Debug.WriteLine(DateTime.Now.ToString(@"ss\.fff") + ": LISTEN!");
                        Listen();   // TODO: make Listen re-start Listen when finished (some loop, maybe controlled by a timer)?
                    }
                }
            }
            catch
            {
            }
        }

        private void SendInfoNow()
        {
            // Force sending of INFO asap
            infoSentAt = DateTime.Now.Subtract(TimeSpan.FromMinutes(1));
        }

        public string Channel
        {
            get
            {
                return channel;
            }
            set
            {
                if (channel != value)
                {
                    channel = value;
                    SendInfoNow();
                }
            }
        }

        private string DeviceID
        {
            get
            {
                // TODO:
                return "123123";
            }
        }

        private void SendCommand(string command)
        {
            if (socket == null)
            {
                throw new Exception("Send error, socket not initialized/connected.");
            }
            // Create SocketAsyncEventArgs context object
            SocketAsyncEventArgs socketEventArg = new SocketAsyncEventArgs();

            // Set properties on context object
            socketEventArg.RemoteEndPoint = socket.RemoteEndPoint;
            socketEventArg.UserToken = null;

            // Inline event handler for the Completed event.
            // Note: This event handler was implemented inline in order to make this method self-contained.
            socketEventArg.Completed += new EventHandler<SocketAsyncEventArgs>(delegate(object s, SocketAsyncEventArgs e)
            {
                string response = e.SocketError.ToString();

                if (e.SocketError != SocketError.Success)
                {
                    // TODO: disconnect socket?
                }
                else
                {
                    Receive();
                }

                // Unblock the UI thread
                //_clientDone.Set();
            });

            // Add the data to be sent into the buffer
            byte[] payload = Encoding.UTF8.GetBytes(command + "\r");
            socketEventArg.SetBuffer(payload, 0, payload.Length);

            // Make an asynchronous Send request over the socket
            socket.SendAsync(socketEventArg);
            /*
            string requestStr = string.Format(SkreekyProxyAddress + "?id={0}&command={1}", DeviceID, command);
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(requestStr);
            request.AllowReadStreamBuffering = false;   // needed to get respose strings as the come (and not buffered at the end of the request)
            //IAsyncResult result = request.BeginGetResponse(new AsyncCallback(GetResponseCallBack), request);
            IAsyncResult result = request.BeginGetResponse(new AsyncCallback(GetResponseCallBackEmpty), request);
             */
            Debug.WriteLine(DateTime.Now.ToString(@"ss\.fff") + " => " + command);
        }

        private void GetResponseCallBackEmpty(IAsyncResult result)
        {
            try
            {
                WebResponse response = ((HttpWebRequest)result.AsyncState).EndGetResponse(result);
            }
            catch
            {
            }
        }

        /// <summary>
        /// Starts listening to data from Skreeky router/proxy
        /// </summary>
        private void Listen()
        {
            listening = true;
            string requestStr = string.Format(SkreekyProxyAddress + "?id={0}&listen=1", DeviceID);
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(requestStr);
            request.AllowReadStreamBuffering = false;   // needed to get respose strings as the come (and not buffered at the end of the request)
            IAsyncResult result = request.BeginGetResponse(new AsyncCallback(GetResponseCallBack), request);
        }

        //private void SendCommands(string[] commands)
        //{
        //    string requestStr = string.Format(SkreekyProxyAddress + "?id={0}&command={1}", GetDeviceID(), commands[0]);
        //    for(int n = 1; n < commands.Length; n++)
        //    {
        //        requestStr += "%0D" + commands[n];
        //    }
        //    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(requestStr);
        //    request.AllowReadStreamBuffering = false;   // needed to get respose strings as the come (and not buffered at the end of the request)
        //    IAsyncResult result = request.BeginGetResponse(new AsyncCallback(GetResponseCallBack), request);
        //}

        private void SendCommands(params string[] commands)
        {
            string requestStr = string.Format(SkreekyProxyAddress + "?id={0}&command={1}", DeviceID, commands[0]);
            for (int n = 1; n < commands.Length; n++)
            {
                requestStr += "%0D" + commands[n];
            }
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(requestStr);
            request.AllowReadStreamBuffering = false;   // needed to get respose strings as the come (and not buffered at the end of the request)
            IAsyncResult result = request.BeginGetResponse(new AsyncCallback(GetResponseCallBack), request);
        }

        private void HandleResponse(string response)
        {
            Debug.WriteLine(DateTime.Now.ToString(@"ss\.fff") + " <= " + response);
            try
            {
                if (response.StartsWith("GOT: "))
                {
                    if (!response.Contains(username))
                    {
                        messagesReceived++;
                        State = ClientState.Downloading;
                        UpdateUI();
                        if (PlayAudioFile != null)
                        {
                            PlayAudioFile(response.Substring(5).Trim());
                        }
                    }
                }
                else if (response.StartsWith("HELO:"))
                {
                    Match m = Regex.Match(response, @"HELO:\s+(.+),(.+),(.+),(.+)");
                    if (m.Success)
                    {
                        SERVICE_URL = m.Groups[3].Value;
                        username = m.Groups[4].Value;
                        // TODO: UpdateUI();
                        bHeloReceived = true;
                        CanTalk = true;
                        state = ClientState.Connected;
                    }
                }
                else if (response.StartsWith("STAT:"))
                {
                    Match m = Regex.Match(response, @"STAT:\s*(\d+),(\d+),(.+),(\d+),(\d+)");
                    if (m.Success)
                    {
                        totalClients = int.Parse(m.Groups[1].Value);
                        NotifyPropertyChanged("TotalUsers");
                        clientsWithinMyRadius = int.Parse(m.Groups[2].Value);
                        NotifyPropertyChanged("Peers");
                        int preferredRadius = int.Parse(m.Groups[4].Value);
                        int canTalk = int.Parse(m.Groups[5].Value);
                        CanTalk = (canTalk == 1);
                        UpdateUI();
                    }
                }
                else if (response.StartsWith("FOTO: "))
                {
                    if (GotPhoto != null)
                    {
                        GotPhoto(response.Substring(5).Trim());
                    }
                    if (!response.Contains(username))
                    {
                        photosReceived++;
                        State = ClientState.Downloading;
                        UpdateUI();
                        if (ShowPhoto != null)
                        {
                            ShowPhoto(response.Substring(5).Trim());
                        }
                    }
                }
                else if (response.StartsWith("MSG: "))
                {
                    if (GotMessage != null)
                    {
                        GotMessage(response.Substring(5).Trim());
                    }
                }
            }
            catch
            {
            }

            // TODO: copy code from Form1.cs in SpotComClientMobile to add support for all responses
            // TODO: handle re-connect (HELO? or move to proxy or add as parameter to proxy requests?)
        }

        private void SendQuit()
        {
            SendCommand("QUIT");
        }

        private void SendInfo()
        {
            string info = string.Format("INFO: {0},{1},{2},MP3,{3},1",
                latitude.ToString(CultureInfo.InvariantCulture),
                longitude.ToString(CultureInfo.InvariantCulture),
                GetRangeFromValue(rangeValue),
                Channel);
            SendCommand(info);
        }

        private void SendHelo()
        {
            SendCommand("HELO: " + VERSION_NAME + "," + VERSION_NUMBER + "," + language + "," + DeviceID + ",MP3");
        }

        private void UpdateUI()
        {
            if (Updated != null)
            {
                Updated();
            }
        }

        //public void Test3()
        //{
        //    // prepare the web page we will be asking for
        //    HttpWebRequest request = (HttpWebRequest)WebRequest.Create("http://localhost:50341/SkreekyWebRouter/default.aspx?id=" + DeviceID + "&command=HELO: joh,2%0DINFO: 0,0,2400000,ALL-en,MP3,1%0D");
        //    request.AllowReadStreamBuffering = false;
        //    // execute the request
        //    IAsyncResult result = request.BeginGetResponse(new AsyncCallback(GetResponseCallBack), request);
        //}

        //public void Test()
        //{
        //    SendCommands(
        //        "HELO: joh,1",
        //        "INFO: 0,0,24000000,MP3,ALL-sv,1",
        //        "DAT1:"
        //    );
        //}

        public void UploadAudioFile(byte[] audioBuffer)
        {
            Debug.WriteLine(string.Format("Uploading audio of size {0} to {1} on channel {2} with user id {3}", audioBuffer.Length, SERVICE_URL, Channel, username));
            // TODO: upload bytes in audioStream => move to SkreekyClient class!
            State = ClientState.Uploading;
            SkreekyWS.Service1SoapClient client = new SkreekyWS.Service1SoapClient("Service1Soap");   // TODO: move to private member
            client.Endpoint.Address = new EndpointAddress(SERVICE_URL);                 // TODO: move to HELO?
            client.UploadAsync(username, latitude, longitude, audioBuffer, Channel);
            client.UploadCompleted += new EventHandler<AsyncCompletedEventArgs>(client_UploadCompleted);
        }

        public void UploadPhoto(byte[] imageData)
        {
            Debug.WriteLine(string.Format("Uploading photo of size {0} to {1} on channel {2} with user id {3}", imageData.Length, SERVICE_URL, Channel, username));
            // TODO: State = ClientState.Uploading;
            SkreekyWS.Service1SoapClient client = new SkreekyWS.Service1SoapClient("Service1Soap");   // TODO: move to private member
            client.Endpoint.Address = new EndpointAddress(SERVICE_URL);                 // TODO: move to HELO?
            client.SharePhotoAsync(username, latitude, longitude, imageData, Channel, "jpg");
            // TODO: client.SharePhotoCompleted += new EventHandler<AsyncCompletedEventArgs>(client_UploadCompleted);
        }

        public void BeginGetPhotos(double latitude, double longitude, int radius, int count)
        {
            SkreekyWS.Service1SoapClient client = new SkreekyWS.Service1SoapClient("Service1Soap");   // TODO: move to private member
            client.Endpoint.Address = new EndpointAddress(SERVICE_URL);                 // TODO: move to HELO?
            client.GetPhotosCompleted += new EventHandler<SkreekyWS.GetPhotosCompletedEventArgs>(client_GetPhotosCompleted);
            client.GetPhotosAsync(latitude, longitude, radius, count);
        }



        void client_GetPhotosCompleted(object sender, SkreekyWS.GetPhotosCompletedEventArgs e)
        {
            if (GetPhotosCompleted != null)
            {
                bool error = (e.Error != null) || e.Cancelled;
                List<PhotoInfo> list = new List<PhotoInfo>();
                foreach (var photoInfo in e.Result)
                {
                    list.Add(new PhotoInfo
                        {
                            Url = photoInfo.Url,
                            Distance = photoInfo.Distance,
                            Timestamp = photoInfo.Timestamp,
                        });
                }
                GetPhotosCompleted(error, list.ToArray());
            }
        }

        void client_UploadCompleted(object sender, AsyncCompletedEventArgs e)
        {
            State = ClientState.Connected;
        }

        private void GetResponseCallBack(IAsyncResult result)
        {
            try
            {
                WebResponse response = ((HttpWebRequest)result.AsyncState).EndGetResponse(result);

                // we will read data via the response stream
                Stream resStream = response.GetResponseStream();

                // used to build entire input
                StringBuilder sb = new StringBuilder();

                // used on each read operation
                byte[] buf = new byte[8192];

                string tempString = null;
                int count = 0;
                //resStream.ReadTimeout = 5000;
                DateTime start = DateTime.Now;

                do
                {
                    // fill the buffer with data
                    count = resStream.Read(buf, 0, buf.Length);

                    // make sure we read some data
                    if (count != 0)
                    {
                        // translate from bytes to ASCII text
                        tempString = Encoding.UTF8.GetString(buf, 0, count);

                        // continue building the string
                        sb.Append(tempString);

                        // extract messages
                        int firstNewline = sb.ToString().IndexOf('\r');
                        while (firstNewline != -1)
                        {
                            string message = sb.ToString().Substring(0, firstNewline).Replace("\n", "");
                            sb = new StringBuilder(sb.ToString().Substring(firstNewline + 1));
                            try
                            {
                                HandleResponse(message);
                            }
                            catch
                            {
                            }
                            firstNewline = sb.ToString().IndexOf('\r');
                        }
                        //HandleResponse(tempString);
                    }
                }
                while (count > 0 || DateTime.Now.Subtract(start) < TimeSpan.FromSeconds(10)); // any more data to read?

                // print out page source
                // Debug.WriteLine(sb.ToString());
            }
            catch (Exception ex)
            {
                // TODO: handle client disconnected
                Debug.WriteLine(ex.Message);
            }
            finally
            {
                listening = false;
            }
        }

        public void Stop()
        {
            timer.Stop();
            //SendQuit();
        }

        /// <summary>
        /// Gets range in meters from a value between 0 and 100.
        /// </summary>
        /// <param name="sliderValue">Range slider value in percent (0-100).</param>
        /// <returns>Range = radius in meters.</returns>
        private static int GetRangeFromValue(int sliderValue)
        {
            double range = sliderValue;
            range = RANGES_VECTOR[sliderValue];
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
            return (int)range;
        }

        public int Range
        {
            get
            {
                return rangeValue;
            }
            set
            {
                if (rangeValue != value)
                {
                    rangeValue = value;
                    NotifyPropertyChanged("Range");
                    NotifyPropertyChanged("RangeLabel");
                }
            }
        }

        public static string GetRangeText(int rangeValue)
        {
            double range = GetRangeFromValue(rangeValue);
            if (range >= 19113000)
            {
                range = 24000000;
                return "∞";
            }
            else
            {
                if (range >= 1000.0)
                {
                    return ((int)(range / 1000)).ToString() + " km";
                }
                else
                {
                    return ((int)range).ToString() + " m";
                }
            }
        }

        public string RangeText
        {
            get
            {
                return GetRangeText(Range);
                //double range = GetRangeFromValue(Range);
                //if (range >= 19113000)
                //{
                //    range = 24000000;
                //    return "∞";
                //}
                //else
                //{
                //    if (range >= 1000.0)
                //    {
                //        return ((int)(range / 1000)).ToString() + " km";
                //    }
                //    else
                //    {
                //        return ((int)range).ToString() + " m";
                //    }
                //}
            }
        }

        // Property changed helper
        private void NotifyPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        #region INotifyPropertyChanged Members

        public event PropertyChangedEventHandler PropertyChanged;

        #endregion

        public void SaveState(IDictionary<string, object> state)
        {
            state["bHeloReceived"] = this.bHeloReceived;
            state["bHeloSent"] = this.bHeloSent;
            state["canTalk"] = this.canTalk;
            state["channel"] = this.channel;
            state["clientsWithinMyRadius"] = this.clientsWithinMyRadius;
            state["heloSentAt"] = this.heloSentAt;
            state["infoSentAt"] = this.infoSentAt;
            state["lastPositionAt"] = this.lastPositionAt;
            state["latitude"] = this.latitude;
            // should not be save since it needs to be false when resuming... state["listening"] = this.listening;
            state["longitude"] = this.longitude;
            state["messagesReceived"] = this.messagesReceived;
            state["rangeValue"] = this.rangeValue;
            state["state"] = (int)this.state;
            state["totalClients"] = this.totalClients;
            state["username"] = this.username;
            state["photosReceived"] = this.photosReceived;
        }

        public void LoadState(IDictionary<string, object> state)
        {
            object value;
            if (state.TryGetValue("bHeloReceived", out value))
            {
                bHeloReceived = (bool)value;
            }
            if (state.TryGetValue("bHeloSent", out value))
            {
                bHeloSent = (bool)value;
            }
            if (state.TryGetValue("canTalk", out value))
            {
                canTalk = (bool)value;
            }
            if (state.TryGetValue("channel", out value))
            {
                channel = (string)value;
            }
            if (state.TryGetValue("clientsWithinMyRadius", out value))
            {
                clientsWithinMyRadius = (int)value;
            }
            if (state.TryGetValue("heloSentAt", out value))
            {
                heloSentAt = (DateTime)value;
            }
            if (state.TryGetValue("infoSentAt", out value))
            {
                infoSentAt = (DateTime)value;
            }
            if (state.TryGetValue("lastPositionAt", out value))
            {
                lastPositionAt = (DateTime)value;
            }
            if (state.TryGetValue("latitude", out value))
            {
                latitude = (double)value;
            }
            //if (state.TryGetValue("listening", out value))
            //{
            //    listening = (bool)value;
            //}
            if (state.TryGetValue("longitude", out value))
            {
                longitude = (double)value;
            }
            if (state.TryGetValue("messagesReceived", out value))
            {
                messagesReceived = (int)value;
            }
            if (state.TryGetValue("rangeValue", out value))
            {
                rangeValue = (int)value;
            }
            if (state.TryGetValue("state", out value))
            {
                this.state = (ClientState)value;
            }
            if (state.TryGetValue("totalClients", out value))
            {
                totalClients = (int)value;
            }
            if (state.TryGetValue("username", out value))
            {
                username = (string)value;
            }
            if (state.TryGetValue("photosReceived", out value))
            {
                photosReceived = (int)value;
            }
        }

        public void UpdatePosition(double latitude, double longitude)
        {
            this.latitude = latitude;
            this.longitude = longitude;
        }

        /// <summary>
        /// Called to tell Skreeky client that download of audio file is completed.
        /// </summary>
        public void MediaDownloaded()
        {
            if (State == ClientState.Downloading)
            {
                State = ClientState.Connected;
            }
        }

        #region Socket handling

        // Socket handling members => http://msdn.microsoft.com/en-us/library/hh202858(v=vs.92).aspx
        // Cached Socket object that will be used by each call for the lifetime of this class
        private Socket socket = null;
        // Signaling object used to notify when an asynchronous operation is completed
        private ManualResetEvent clientDone = new ManualResetEvent(false);
        // Define a timeout in milliseconds for each asynchronous call. If a response is not received within this 
        // timeout period, the call is aborted.
        private const int TIMEOUT_MILLISECONDS = 20000;
        // The maximum size of the data buffer to use with the asynchronous socket methods
        private const int MAX_BUFFER_SIZE = 2048;
        private StringBuilder clientBuffer = new StringBuilder();
        private bool receiving = false;
        private DateTime clientTimestamp;

        private bool SocketTimeout
        {
            get
            {
                return (DateTime.Now.Subtract(clientTimestamp).TotalMilliseconds > TIMEOUT_MILLISECONDS);
            }
        }

        /// <summary>
        /// Attempt a TCP socket connection to the given host over the given port
        /// </summary>
        /// <param name="hostName">The name of the host</param>
        /// <param name="portNumber">The port number to connect</param>
        public void Connect(string hostName, int portNumber)
        {
            string result = string.Empty;
            clientBuffer.Clear();
            receiving = false;
            clientTimestamp = DateTime.Now;
            bHeloSent = false;
            bHeloReceived = false;

            // Create DnsEndPoint. The hostName and port are passed in to this method.
            DnsEndPoint hostEntry = new DnsEndPoint(hostName, portNumber);

            // Create a stream-based, TCP socket using the InterNetwork Address Family. 
            socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            // Create a SocketAsyncEventArgs object to be used in the connection request
            SocketAsyncEventArgs socketEventArg = new SocketAsyncEventArgs();
            socketEventArg.RemoteEndPoint = hostEntry;

            // Inline event handler for the Completed event.
            // Note: This event handler was implemented inline in order to make this method self-contained.
            socketEventArg.Completed += new EventHandler<SocketAsyncEventArgs>(delegate(object s, SocketAsyncEventArgs e)
            {
                // Retrieve the result of this request
                result = e.SocketError.ToString();

                if (e.SocketError != SocketError.Success)
                {
                    // TODO: do something to handle error here?
                    State = ClientState.Connected;
                }
            });

            // Make an asynchronous Connect request over the socket
            socket.ConnectAsync(socketEventArg);
        }

        /// <summary>
        /// Closes the Socket connection and releases all associated resources
        /// </summary>
        public void Close()
        {
            if (socket != null)
            {
                socket.Close();
            }
        }

        public void Receive()
        {
            if (socket == null)
            {
                throw new Exception("Unable to recevied. Socket disconnected/closed.");
            }

            if (receiving)
            {
                return; // TODO: already receiving => ok to return?
            }

            // Start receiving operation
            receiving = true;

            // Create SocketAsyncEventArgs context object
            SocketAsyncEventArgs socketEventArg = new SocketAsyncEventArgs();
            socketEventArg.RemoteEndPoint = socket.RemoteEndPoint;

            // Setup the buffer to receive the data
            socketEventArg.SetBuffer(new Byte[MAX_BUFFER_SIZE], 0, MAX_BUFFER_SIZE);

            // Inline event handler for the Completed event.
            // Note: This even handler was implemented inline in order to make this method self-contained.
            socketEventArg.Completed += new EventHandler<SocketAsyncEventArgs>(delegate(object s, SocketAsyncEventArgs e)
            {
                if (e.SocketError == SocketError.Success)
                {
                    // Retrieve the data from the buffer
                    string response = Encoding.UTF8.GetString(e.Buffer, e.Offset, e.BytesTransferred);

                    // Handle response
                    clientBuffer.Append(response);

                    // Extract messages
                    int firstNewline = clientBuffer.ToString().IndexOf('\r');
                    while (firstNewline != -1)
                    {
                        string message = clientBuffer.ToString().Substring(0, firstNewline).Replace("\n", "");
                        clientBuffer = new StringBuilder(clientBuffer.ToString().Substring(firstNewline + 1));
                        try
                        {
                            HandleResponse(message);
                        }
                        catch
                        {
                        }
                        firstNewline = clientBuffer.ToString().IndexOf('\r');
                    }

                    // Mark receive operation as finished
                    receiving = false;
                }
                else
                {
                    // TODO: close socket/restart?
                }
            });

            // Make an asynchronous Receive request over the socket
            socket.ReceiveAsync(socketEventArg);
        }

        #endregion
    }
}
