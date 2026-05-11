using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Net.Sockets;
using System.Net;
using System.Threading;
using System.Text.RegularExpressions;

namespace Skreeky
{
    public class SpotComServer
    {
        public class ClientInfo
        {
            public enum AudioFileType
            {
                WAV,
                MP3,
            }
            public TcpClient Client;
            public double Latitude = 0.0;
            public double Longitude = 0.0;
            public int Radius = 500;
            public string IpAddress;
            public AudioFileType FileType = AudioFileType.WAV;
            public string ChannelFilter = "*";
            public bool HasPosition = false;

            /// <summary>
            /// Indicates if the server has received a valid INFO packet.
            /// </summary>
            public bool GotINFO = false;

            public DateTime LastContact = DateTime.Now;

            /// <summary>
            /// Indicates if the server should send a STAT to the client.
            /// </summary>
            public bool PendingSTAT = false;

            /// <summary>
            /// Indicates that the client should send a HELO response.
            /// </summary>
            public bool PendingHELO = false;

            public string Name = "noname";

            public string Platform = "OSUNKNOWN";

            public int Version = 1;

            public ClientInfo(TcpClient client)
            {
                Client = client;
                IpAddress = Dns.GetHostEntry(((IPEndPoint)client.Client.RemoteEndPoint).Address).AddressList[0].ToString();
            }
        }

        public class ClientInfoCollection : List<ClientInfo>
        {
        }

        private TcpListener listener;
        private Thread listenerThread;
        private int port;
        private int connections = 0;
        private readonly ClientInfoCollection clients = new ClientInfoCollection();

        public delegate void RequestDelegate(string url);
        public event RequestDelegate Request;

        public delegate void LogEventDelegate(string message);
        public event LogEventDelegate LogEvent;

        private readonly Queue<AudioMessage> queue = new Queue<AudioMessage>();

        public SpotComServer(int port)
        {
            this.port = port;
        }

        public ClientInfoCollection Clients
        {
            get
            {
                return clients;
            }
        }
        
        private void Log(string message)
        {
            if (LogEvent != null)
            {
                LogEvent(message);
            }
            System.Diagnostics.Debug.WriteLine(message);
        }

        /// <summary>
        /// Queues a new audio message (to be forwarded to connected clients).
        /// </summary>
        /// <param name="msg">Audio message to enqueue.</param>
        public void Enqueue(AudioMessage msg)
        {
            queue.Enqueue(msg);
        }

        /// <summary>
        /// Gets the number of active connections.
        /// </summary>
        public int Connections
        {
            get
            {
                return connections;
            }
        }

        /// <summary>
        /// http://www.codeproject.com/csharp/distancebetweenlocations.asp
        /// </summary>
        /// <param name="Lat1"></param>
        /// <param name="Long1"></param>
        /// <param name="Lat2"></param>
        /// <param name="Long2"></param>
        /// <returns></returns>
        public static double GetDistance(double Lat1, double Long1, double Lat2, double Long2)
        {
            /*
                The Haversine formula according to Dr. Math.
                http://mathforum.org/library/drmath/view/51879.html
                
                dlon = lon2 - lon1
                dlat = lat2 - lat1
                a = (sin(dlat/2))^2 + cos(lat1) * cos(lat2) * (sin(dlon/2))^2
                c = 2 * atan2(sqrt(a), sqrt(1-a)) 
                d = R * c
                
                Where
                    * dlon is the change in longitude
                    * dlat is the change in latitude
                    * c is the great circle distance in Radians.
                    * R is the radius of a spherical Earth.
                    * The locations of the two points in 
                        spherical coordinates (longitude and 
                        latitude) are lon1,lat1 and lon2, lat2.
            */
            double dDistance = Double.MinValue;
            double dLat1InRad = Lat1 * (Math.PI / 180.0);
            double dLong1InRad = Long1 * (Math.PI / 180.0);
            double dLat2InRad = Lat2 * (Math.PI / 180.0);
            double dLong2InRad = Long2 * (Math.PI / 180.0);

            double dLongitude = dLong2InRad - dLong1InRad;
            double dLatitude = dLat2InRad - dLat1InRad;

            // Intermediate result a.
            double a = Math.Pow(Math.Sin(dLatitude / 2.0), 2.0) +
                       Math.Cos(dLat1InRad) * Math.Cos(dLat2InRad) *
                       Math.Pow(Math.Sin(dLongitude / 2.0), 2.0);

            // Intermediate result c (great circle distance in Radians).
            double c = 2.0 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1.0 - a));

            // Distance.
            // const Double kEarthRadiusMiles = 3956.0;
            const Double kEarthRadiusKms = 6376.5;
            dDistance = kEarthRadiusKms * c;

            return dDistance * 1000.0;    // km => m
        }

        /// <summary>
        /// This | Peer | Return
        /// -----+------+-------
        ///  ALL | ALL  | True
        ///  ALL | CH?  | True
        ///  CH? | ALL  | True
        ///  CHx | CHx  | True
        ///  CHx | CHy  | False
        /// </summary>
        /// <param name="myFilter"></param>
        /// <param name="ci"></param>
        /// <returns></returns>
        private bool IsPeer(string filter, ClientInfo ci)
        {
            // Check with filter...
            if (filter == ci.ChannelFilter)
            {
                return true;
            }
            if (filter == "ALL" || ci.ChannelFilter == "ALL")
            {
                return true;
            }
            return false;
        }
        
        private int GetClientsWithinRadius(double latitude, double longitude, int radius, string filter)
        {
            int count = 0;
            foreach (ClientInfo ci in clients.ToArray())
            {
                double distance = GetDistance(ci.Latitude, ci.Longitude, latitude, longitude);
                if (distance <= radius)
                {
                    if (IsPeer(filter, ci))
                    {
                        count++;
                    }
                }
            }
            return count;
        }

        private void ForwarderThread()
        {
            while (listenerThread != null)    
            {
                if (queue.Count > 0)
                {
                    AudioMessage msg = queue.Dequeue();
                    foreach (ClientInfo ci in clients.ToArray())
                    {
                        try
                        {
                            if (DateTime.Now.Subtract(ci.LastContact).TotalSeconds > 50 /* TODO: get timeout from settings */)
                            {
                                Log("Client contact timeout");
                                throw new Exception("Client contact timeout");
                            }
                            StreamWriter sw = new StreamWriter(ci.Client.GetStream());
                            switch (msg.Type)
                            {
                                case AudioMessage.MessageType.Audio:
                                    // Extract longitude and latitude from message!
                                    try
                                    {
                                        // msg.Filename = username + "_" + (latitude * 100000).ToString("0") + "_" + (longitude * 100000).ToString("0") + "_";
                                        Log("Parsing latitude and longitude from message");
                                        Match m = Regex.Match(msg.Filename, @".+?_(-*\d+)_(-*\d+)_(.+)_");  // TODO: pass long+lat in message?
                                        //Log("Match = " + m.Success);
                                        if (m.Success)
                                        {
                                            //Log("Hit 1 = " + m.Groups[1].Value);
                                            //Log("Hit 2 = " + m.Groups[2].Value);
                                            double latitude = int.Parse(m.Groups[1].Value) / 100000.0;
                                            double longitude = int.Parse(m.Groups[2].Value) / 100000.0;
                                            double distance = GetDistance(ci.Latitude, ci.Longitude, latitude, longitude);
                                            Log("Lat=" + latitude + ", Lon=" + longitude + ", d=" + distance);
                                            if (distance <= ci.Radius)
                                            {
                                                // Check with filter...
                                                string filter = ci.ChannelFilter;
                                                filter = filter.Replace("ANYANY", "?");     // TODO: improve?
                                                filter = filter.Replace("MANYMANY", "*");   // TODO: improve?
                                                if (filter == "ALL")
                                                {
                                                    filter = "*";
                                                }
                                                Log("Channel=" + m.Groups[3].Value + ", Filter=" + filter);
                                                bool channelOk = Regex.IsMatch(m.Groups[3].Value, filter.Replace("*", ".+").Replace("?", "."));
                                                if (channelOk)
                                                {
                                                    sw.WriteLine("GOT: " + msg.Filename);
                                                }
                                            }
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Log(ex.Message);
                                    }
                                    break;
                                case AudioMessage.MessageType.Status:
                                    // Only send STAT as response to incoming INFO
                                    if (ci.PendingSTAT)
                                    {
                                        if (!ci.HasPosition)
                                        {
                                            // TODO: set correct "heta linjen" channel name and radius to get 10-20 peers?
                                            sw.WriteLine("STAT: " + msg.TotalNumberOfClients + "," + GetClientsWithinRadius(ci.Latitude, ci.Longitude, ci.Radius, ci.ChannelFilter) + "," + "HOTLINE" + "," + 10000 + "," + "1");
                                            sw.Flush();
                                        }
                                        else
                                        {
                                            sw.WriteLine("STAT: " + msg.TotalNumberOfClients + "," + GetClientsWithinRadius(ci.Latitude, ci.Longitude, ci.Radius, ci.ChannelFilter) + "," + ci.ChannelFilter + "," + ci.Radius + "," + "1");
                                            sw.Flush();
                                        }
                                        ci.PendingSTAT = false;
                                    }
                                    break;
                                case AudioMessage.MessageType.Ad:
                                    {
                                        double distance = GetDistance(ci.Latitude, ci.Longitude, msg.Latitude, msg.Longitude);
                                        Log("AD: Lat=" + msg.Latitude + ", Lon=" + msg.Longitude + ", d=" + distance);
                                        if (distance <= ci.Radius)
                                        {
                                            sw.WriteLine("AD: " + msg.AdUrl);
                                        }
                                    }
                                    break;
                                case AudioMessage.MessageType.Message:
                                    {
                                        double distance = GetDistance(ci.Latitude, ci.Longitude, msg.Latitude, msg.Longitude);
                                        if (distance <= ci.Radius)
                                        {
                                            sw.WriteLine("MSG: " + msg.MessageText);
                                        }
                                    }
                                    break;
                            }
                            sw.Flush();
                        }
                        catch
                        {
                            // Remove client from clients list
                            try
                            {
                                ci.Client.Close();
                            }
                            catch
                            {
                            }
                            LogEvent("Removing (dropped) client " + ci.IpAddress);
                            clients.Remove(ci);
                        }
                    }
                }
                else
                {
                    Thread.Sleep(100);
                }
            }
        }

        private void doListen()
        {
            try
            {
                listener = new TcpListener(port);
                listener.Start();
                new Thread(new ThreadStart(ForwarderThread)).Start();

                do
                {
                    TcpClient connection;
                    connection = new TcpClient();
                    connection = listener.AcceptTcpClient();
                    // TODO: retrieve IP address
                    Log("Connection made...");
                    ClientInfo ci = new ClientInfo(connection);
                    clients.Add(ci);
                    LogEvent("Adding new client " + ci.IpAddress);
                    new Thread(new ParameterizedThreadStart(doData)).Start(ci);
                    //doData(connection);
                } while (true);
            }
            catch
            {
            }
        }

        public void Start()
        {
            listenerThread = new Thread(new ThreadStart(doListen));
            listenerThread.Start();
            Log("SpotCom Server started");
        }

        public void Stop()
        {
            listener.Stop();
            Log("SpotCom Server stopped");
            listenerThread = null;
            foreach (ClientInfo ci in clients)
            {
                try
                {
                    ci.Client.Close();
                }
                catch
                {
                }
            }
            clients.Clear();
        }

        private AutoResetEvent responseEvent = new AutoResetEvent(false);
        private string response;

        private void doData(object connection)
        {
            doData(connection as ClientInfo);
        }

        private void doData(ClientInfo ci)
        {
            lock (this)
            {
                connections++;
            }
            try
            {
                NetworkStream stream = ci.Client.GetStream();
                StreamReader sr = new StreamReader(stream);
                StreamWriter sw = new StreamWriter(stream);
                sw.WriteLine("Welcome to SpotCom Server " + System.Reflection.Assembly.GetExecutingAssembly().GetName().Version);
                sw.Flush();
                ci.LastContact = DateTime.Now;
                do
                {
                    string command = "";
                    try
                    {
                        if (sr.EndOfStream) break;
                        command = sr.ReadLine();
                        if (command.ToLower() == "quit")
                        {
                            sw.WriteLine("Bye!");
                            sw.Flush();
                            break;
                        }
                        else if (command.StartsWith("INFO:"))
                        {
                            Match m = Regex.Match(command, @"INFO:\s*([-\d\.]+),([-\d\.]+),(\d+),(.+?),(.+?),(.+?)");
                            string d = System.Globalization.NumberFormatInfo.CurrentInfo.CurrencyDecimalSeparator;
                            ci.Latitude = double.Parse(m.Groups[1].Value.Replace(".", d));
                            ci.Longitude = double.Parse(m.Groups[2].Value.Replace(".", d));
                            ci.Radius = int.Parse(m.Groups[3].Value);
                            ci.GotINFO = true;
                            ci.LastContact = DateTime.Now;
                            ci.PendingSTAT = true;
                            string fileFormatType = m.Groups[4].Value;
                            switch (fileFormatType)
                            {
                                case "MP3":
                                    ci.FileType = ClientInfo.AudioFileType.MP3;
                                    break;
                                case "WAV":
                                    ci.FileType = ClientInfo.AudioFileType.WAV;
                                    break;
                            }
                            string channelFilter = m.Groups[5].Value;
                            ci.ChannelFilter = channelFilter;
                            ci.HasPosition = (int.Parse(m.Groups[6].Value) != 0);
                            Log("Got info message: " + command);
                        }
                        else if (command.StartsWith("AD:"))
                        {
                            Match m = Regex.Match(command, @"AD:\s*(.+)");
                            Enqueue(new AudioMessage(m.Groups[1].Value, ci.Latitude, ci.Longitude));
                            Log("Got ad message: " + command);
                        }
                        else if (command.StartsWith("MSG:"))
                        {
                            Match m = Regex.Match(command, @"MSG:\s*(.+)");
                            Enqueue(AudioMessage.FromMessage(m.Groups[1].Value, ci.Latitude, ci.Longitude));
                            Log("Got MSG message: " + command);
                        }
                        else if (command.StartsWith(@"HELO:"))
                        {
                            Match m = Regex.Match(command, @"HELO:\s*(.+),(.+)");
                            string clientType = m.Groups[1].Value;
                            string clientVersion = m.Groups[2].Value;
                            Log("Got HELO message: " + command);
                            // TODO: switch based on type (iPhone, WinMo, Win, etc.) and version 
                            ci.Name = Guid.NewGuid().ToString();
                            ci.Platform = clientType;
                            ci.LastContact = DateTime.Now;
                            ci.Version = int.Parse(clientVersion);
                            sw.WriteLine("HELO: " + Properties.Settings.Default.ServerAddress + "," + Properties.Settings.Default.ServerPort + "," + Properties.Settings.Default.ServiceUrl + "," + ci.Name);
                            sw.Flush();
                        }
                        else
                        {
                            Log("Command: " + command);
                        }
                    }
                    catch(Exception ex)
                    {
                        Log("Command error: " + command + " => " + ex.Message);
                    }
                } while (ci.Client.Connected);
                //byte[] bufferIn = new byte[connection.ReceiveBufferSize];
                //int bytesRead = stream.Read(bufferIn, 0, (int)connection.ReceiveBufferSize);
                //string request = Encoding.UTF7.GetString(bufferIn, 0, bytesRead);
                //Log("Request: " + request);
                /*
                string source = ""; // default (no source => main page)
                System.Text.RegularExpressions.Match match = System.Text.RegularExpressions.Regex.Match(request, @".+q\=(?<source>[A-Za-zˆ‰Â÷ƒ≈].+?)\s");
                if (match.Success)
                {
                    source = match.Groups["source"].Value;
                    source = System.Web.HttpUtility.UrlDecode(source);
                }
                else
                {
                    match = System.Text.RegularExpressions.Regex.Match(request, @".+(?<source>iz1=(?<url>.+?))\s");
                    if (match.Success)
                    {
                        source = match.Groups["source"].Value;
                    }
                }

                response = "<html><body>BuildMyFeed Web Server</body></html>";
                if (Request != null)
                {
                    Request(source);
                    responseEvent.WaitOne();    // TODO: add timeout
                    //... response variable has been filled
                }

                Byte[] sendBytes = Encoding.GetEncoding("ISO-8859-1").GetBytes(response);       // TODO: UTF7?
                stream.Write(sendBytes, 0, sendBytes.Length);
                //log.AppendText("Shud have sent" + sendBytes.Length.ToString() + " bytes\r\n");
                */
                stream.Close();
                ci.Client.Close();
            }
            finally
            {
                connections--;
            }
        }

        public void SetResponse(string response)
        {
            this.response = response;
            responseEvent.Set();
        }
    }
}
