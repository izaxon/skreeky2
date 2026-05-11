using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Net.Sockets;
using System.Net;
using System.Threading;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Skreeky
{
    public class SpotComServer
    {
        private TcpListener listener;
        private Thread listenerThread;
        private int port;
        private TcpListener listener2;
        private Thread listenerThread2;
        private int port2;
        //private int connections = 0;
        private readonly ClientInfoCollection clients = new ClientInfoCollection();

        public delegate void RequestDelegate(string url);
        public event RequestDelegate Request;

        public delegate void LogEventDelegate(string message);
        public event LogEventDelegate LogEvent;

        private readonly Queue<AudioMessage> queue = new Queue<AudioMessage>();

        public RuleCollection Rules = new RuleCollection();

        private Mutex mutex = new Mutex();

        // TODO: move handling and calls to facebookFriends into separate (new) class + members!
        private readonly SortedList<string, List<string>> facebookFriends = new SortedList<string, List<string>>();

        public SpotComServer(int port, int port2)
        {
            this.port = port;
            this.port2 = port2;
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
            mutex.WaitOne();
            queue.Enqueue(msg);
            mutex.ReleaseMutex();
        }

        /// <summary>
        /// Gets the number of active connections.
        /// </summary>
        public int Connections
        {
            get
            {
                return clients.Count;
            }
        }

        /// <summary>
        /// This | Peer | Return
        /// -----+------+-------
        ///  ALL | ALL  | True
        ///  ALL | CH?  | True => False (new 2009-12-04)
        ///  CH? | ALL  | True => False (new 2009-12-04)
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
            // Removed 2009-12-04
            //if (filter == "ALL" || ci.ChannelFilter == "ALL")
            //{
            //    return true;
            //}
            return false;
        }

        private int GetClientsWithinRadius(double latitude, double longitude, int radius, string filter)
        {
            int count = 0;
            foreach (ClientInfo ci in clients.ToArray())
            {
                double distance = MathHelpers.GetDistance(ci.Latitude, ci.Longitude, latitude, longitude);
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

        private int GetFacebookFriendsOnline(string facebookID)
        {
            int count = 0;
            try
            {
                if (facebookFriends.ContainsKey(facebookID))
                {
                    foreach (ClientInfo ci in clients.ToArray())
                    {
                        if (ci.IsOnFacebookChannel) // client on facebook channel?
                        {
                            lock (((System.Collections.IDictionary)facebookFriends).SyncRoot)
                            {
                                try
                                {
                                    if (facebookFriends[facebookID].Contains(ci.FacebookID)) // is one of the client facebook friends?
                                    {
                                        count++;
                                    }
                                }
                                catch
                                {
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log("Error in GetFacebookFriendsOnline: " + ex.Message);
            }
            return count;
        }

        private int Count
        {
            get
            {
                mutex.WaitOne();
                int count = queue.Count;
                mutex.ReleaseMutex();
                return count;
            }
        }

        private AudioMessage Dequeue()
        {
            mutex.WaitOne();
            AudioMessage msg = queue.Dequeue();
            mutex.ReleaseMutex();
            return msg;
        }

        private ClientInfo ExtractClientFromUrl(string url)
        {
            Match m = Regex.Match(url, @"(.+?)_(-*\d+)_(-*\d+)_(.+)_");  // TODO: pass long+lat in message?
            if (m.Success)
            {
                string username = m.Groups[1].Value;
                if (username.IndexOf('/') != -1)    // Remove http://...from username
                {
                    username = username.Substring(username.LastIndexOf('/') + 1);
                }
                //latitude = int.Parse(m.Groups[2].Value) / 100000.0;
                //longitude = int.Parse(m.Groups[3].Value) / 100000.0;
                //channel = m.Groups[4].Value;
                //ext = msg.Filename.Substring(msg.Filename.LastIndexOf(".") + 1).ToUpper();
                // Map username to ClientInfo
                return clients.Find(username);
            }
            return null;
        }

        private void ForwarderThread()
        {
            double latitude = 0;
            double longitude = 0;
            string channel = "";
            string ext = "WAV";
            string username = "";
            ClientInfo client = null;
            while (listenerThread != null)
            {
                if (Count > 0)
                {
                    AudioMessage msg = Dequeue();
                    if (msg.Type == AudioMessage.MessageType.Audio2)
                    {
                        // TODO: handle new version av audio message (which includes info from upload web service)
                    }
                    else if (msg.Type == AudioMessage.MessageType.Audio
                          || msg.Type == AudioMessage.MessageType.Photo)
                    {
                        Log("Parsing latitude and longitude from message");
                        try
                        {
                            Match m = Regex.Match(msg.Filename, @"(.+?)_(-*\d+)_(-*\d+)_(.+)_");  // TODO: pass long+lat in message?
                            if (m.Success)
                            {
                                username = m.Groups[1].Value;
                                if (username.IndexOf('/') != -1)    // Remove http://...from username
                                {
                                    username = username.Substring(username.LastIndexOf('/') + 1);
                                }
                                latitude = int.Parse(m.Groups[2].Value) / 100000.0;
                                longitude = int.Parse(m.Groups[3].Value) / 100000.0;
                                channel = m.Groups[4].Value;
                                ext = msg.Filename.Substring(msg.Filename.LastIndexOf(".") + 1).ToUpper();
                                // TODO: we must receive radius in message here!

                                // Map username to ClientInfo
                                if (msg.Type == AudioMessage.MessageType.Audio)
                                {
                                    client = clients.Find(username);
                                    //Log("Client = " + username);
                                    //Log("Client is null = " + (client == null).ToString());
                                    if (client != null)
                                    {
                                        client.MessagesSent++;
                                        // TODO: increment PhotosSent when message type is photo?
                                    }
                                }
                                else //if(msg.Type == AudioMessage.MessageType.Photo)
                                {
                                    client = clients.Find(username.Substring("photo_".Length));
                                    if (client != null)
                                    {
                                        // TODO: increment PhotosSent when message type is photo?
                                    }
                                }
                            }
                            else
                            {
                                Log("Could not parse latitude or longitude");
                                continue;   // => skip message
                            }
                        }
                        catch (Exception ex)
                        {
                            Log("Audio message parse error: " + ex.Message);
                            continue;
                        }
                    }

                    //foreach (ClientInfo ci in clients.ToArray())
                    Parallel.ForEach(clients.ToArray(), (ci) =>
                    {
                        try
                        {
                            if (DateTime.Now.Subtract(ci.LastContact).TotalSeconds > 200 /* TODO: get timeout from settings */)
                            {
                                Log("Client contact timeout");
                                throw new Exception("Client contact timeout");
                            }
                            StreamWriter sw = new StreamWriter(ci.Client.GetStream());
                            switch (msg.Type)
                            {
                                case AudioMessage.MessageType.Photo:
                                    {
                                        bool blocked = IsBlocked(client);
                                        if (!blocked)
                                        {
                                            // Extract longitude and latitude from message!
                                            try
                                            {
                                                if (IsPeer(latitude, longitude, channel, ci))
                                                {
                                                    string url = msg.Filename;
                                                    sw.WriteLine("FOTO: " + url);
                                                    sw.Flush();
                                                    // TODO: upgrade to ci.PhotoMessagesReceived ci.MessagesReceived++;
                                                }
                                                if(IsWithinRadius(latitude, longitude, ci))
                                                {
                                                    string url = msg.Filename;
                                                    sw.WriteLine("IMG: " + url);
                                                    sw.Flush();
                                                }
                                            }
                                            catch (Exception ex)
                                            {
                                                Log(ex.Message);
                                            }
                                        }
                                    }
                                    break;
                                case AudioMessage.MessageType.Audio:
                                    if (channel.ToLower().StartsWith("facebook"))
                                    {
                                        try
                                        {
                                            if (client != null)
                                            {
                                                if (ci.IsOnFacebookChannel)
                                                {
                                                    lock (((System.Collections.IDictionary)facebookFriends).SyncRoot)
                                                    {
                                                        //Log("On Facebook = " + ci.Name + "(" + ci.DeviceID + ")");
                                                        //Log("Facebook ID = " + ci.FacebookID);
                                                        if (facebookFriends.ContainsKey(ci.FacebookID))
                                                        {
                                                            //Log("Facebook1");
                                                            if (facebookFriends[ci.FacebookID].Contains(client.FacebookID))
                                                            {
                                                                // TODO: following copied from below => put in separate member?
                                                                string url = msg.Filename;
                                                                if (Properties.Settings.Default.UseCompressor)
                                                                {
                                                                    // TODO: use client version info instead?
                                                                    // e.g. WinMo,2 => MP3 ok
                                                                    // e.g. iPhone,4 => MP3 ok
                                                                    if (ext == "MP3" && ci.FileType == ClientInfo.AudioFileType.MP3)
                                                                    {
                                                                        // Make sure we use the MP3 file
                                                                        url = msg.Filename.Substring(0, msg.Filename.LastIndexOf(".")) + ".mp3";
                                                                    }
                                                                    else if (ext == "WAV")
                                                                    {
                                                                        // Make sure we use the WAV file
                                                                        url = msg.Filename.Substring(0, msg.Filename.LastIndexOf(".")) + ".wav";
                                                                    }
                                                                }
                                                                // TODO: upgrade to use GOT2: message which takes url,longitude,latitude,filter,radius if needed?
                                                                sw.WriteLine("GOT: " + url);
                                                                sw.Flush();
                                                                ci.MessagesReceived++;
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            Log(ex.Message);
                                        }
                                    }
                                    else
                                    {
                                        bool blocked = IsBlocked(client);
                                        if (!blocked)
                                        {
                                            // Extract longitude and latitude from message!
                                            try
                                            {
                                                double distance = MathHelpers.GetDistance(ci.Latitude, ci.Longitude, latitude, longitude);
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

                                                    // Fix 2009-12-04: prevent leaks from CHx to ALL
                                                    if (filter == "*")
                                                    {
                                                        filter = "ALL";
                                                    }

                                                    Log("Channel=" + channel + ", Filter=" + filter);
                                                    // Removed 2010-03-17: bool channelOk = Regex.IsMatch(channel, filter.Replace("*", ".+").Replace("?", "."));
                                                    bool channelOk = (channel == filter);   // Do not match "ALL" with "ALL-en", i.e. leaks from language filtered channels to non-filtered
                                                    if (channelOk)
                                                    {
                                                        // TODO: add upgraded GOT which includes position and radius?
                                                        string url = msg.Filename;
                                                        if (Properties.Settings.Default.UseCompressor)
                                                        {
                                                            // TODO: use client version info instead?
                                                            // e.g. WinMo,2 => MP3 ok
                                                            // e.g. iPhone,4 => MP3 ok
                                                            if (ext == "MP3" && ci.FileType == ClientInfo.AudioFileType.MP3)
                                                            {
                                                                // Make sure we use the MP3 file
                                                                url = msg.Filename.Substring(0, msg.Filename.LastIndexOf(".")) + ".mp3";
                                                            }
                                                            else if (ext == "WAV")
                                                            {
                                                                // Make sure we use the WAV file
                                                                url = msg.Filename.Substring(0, msg.Filename.LastIndexOf(".")) + ".wav";
                                                            }
                                                        }
                                                        // TODO: upgrade to use GOT2: message which takes url,longitude,latitude,filter,radius if needed?
                                                        sw.WriteLine("GOT: " + url);
                                                        sw.Flush();
                                                        ci.MessagesReceived++;
                                                    }
                                                }
                                            }
                                            catch (Exception ex)
                                            {
                                                Log(ex.Message);
                                            }
                                        }
                                    }
                                    break;
                                case AudioMessage.MessageType.Status:
                                    // Only send STAT as response to incoming INFO
                                    if (ci.PendingSTAT)
                                    {
                                        if (Properties.Settings.Default.LimitALLChannel)
                                        {
                                            if (ci.ChannelFilter == "ALL")
                                            {
                                                // Korea?
                                                if (MathHelpers.GetDistance(36.491973470593685, 127.94677734375, ci.Latitude, ci.Longitude) <= 200000)
                                                {
                                                    ci.Radius = 200000;
                                                }
                                                // USA?
                                                else if (MathHelpers.GetDistance(39.977120098439634, -95.2734375, ci.Latitude, ci.Longitude) <= 2100000)
                                                {
                                                    ci.Radius = 2100000;
                                                }
                                                // the rest of the globe
                                                else
                                                {
                                                    ci.Radius = 1000000;
                                                }
                                            }
                                        }
                                        //if (!ci.HasPosition)
                                        //{
                                        //    // TODO: set correct "heta linjen" channel name and radius to get 10-20 peers?
                                        //    sw.WriteLine("STAT: " + msg.TotalNumberOfClients + "," + GetClientsWithinRadius(ci.Latitude, ci.Longitude, ci.Radius, ci.ChannelFilter) + "," + "HOTLINE" + "," + 10000 + "," + "1");
                                        //    sw.Flush();
                                        //}
                                        //else
                                        //{
                                        SendSTAT(msg.TotalNumberOfClients, ci, sw);
                                        //}
                                        ci.PendingSTAT = false;
                                    }
                                    break;
                                case AudioMessage.MessageType.Ad:
                                    {
                                        double distance = MathHelpers.GetDistance(ci.Latitude, ci.Longitude, msg.Latitude, msg.Longitude);
                                        Log("AD: Lat=" + msg.Latitude + ", Lon=" + msg.Longitude + ", d=" + distance);
                                        if (distance <= ci.Radius)
                                        {
                                            sw.WriteLine("AD: " + msg.AdUrl);
                                            sw.Flush();
                                        }
                                    }
                                    break;
                                case AudioMessage.MessageType.Message:
                                    {
                                        double distance = MathHelpers.GetDistance(ci.Latitude, ci.Longitude, msg.Latitude, msg.Longitude);
                                        if (distance <= ci.Radius)
                                        {
                                            sw.WriteLine("MSG: " + msg.MessageText);
                                            sw.Flush();
                                        }
                                    }
                                    break;
                                case AudioMessage.MessageType.Text:
                                    {
                                        try
                                        {
                                            if (!IsBlocked(client) && IsPeer(latitude, longitude, channel, ci))
                                            {
                                                sw.WriteLine("TEXT: " + msg.MessageText);
                                                sw.Flush();
                                                // TODO: upgrade to ci.TextMessagesReceived ci.TextMessagesReceived++;
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            Log(ex.Message);
                                        }
                                    }
                                    break;
                            }
                            //sw.Flush();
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
                    });
                    Log("Latency = " + DateTime.Now.Subtract(msg.CreatedAt).TotalSeconds.ToString("0.00") + "s");
                }
                else
                {
                    Thread.Sleep(50);
                }
            }
        }

        private bool IsWithinRadius(double latitude, double longitude, ClientInfo ci)
        {
            double distance = MathHelpers.GetDistance(ci.Latitude, ci.Longitude, latitude, longitude);
            if (distance <= ci.Radius)
            {
                return true;
            }
            return false;
        }

        private bool IsPeer(double latitude, double longitude, string channel, ClientInfo ci)
        {
            double distance = MathHelpers.GetDistance(ci.Latitude, ci.Longitude, latitude, longitude);
            Log("Lat=" + latitude + ", Lon=" + longitude + ", d=" + distance);
            bool isPeer = false;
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

                // Fix 2009-12-04: prevent leaks from CHx to ALL
                if (filter == "*")
                {
                    filter = "ALL";
                }

                Log("Channel=" + channel + ", Filter=" + filter);
                // Removed 2010-03-17: bool channelOk = Regex.IsMatch(channel, filter.Replace("*", ".+").Replace("?", "."));
                isPeer = (channel == filter);   // Do not match "ALL" with "ALL-en", i.e. leaks from language filtered channels to non-filtered
            }
            return isPeer;
        }

        private bool IsBlocked(ClientInfo client)
        {
            // Block client?
            bool blocked = false;
            if (client != null)
            {
                if (client.BlockCounter > Properties.Settings.Default.BlockCounterLimit)
                {
                    client.BlockCounter = 0;
                    client.BlockedAt = DateTime.Now;
                    Log("Blocking client " + client.Name);
                }

                if (DateTime.Now.Subtract(client.BlockedAt) < Properties.Settings.Default.BlockTimeLimit)
                {
                    // No GOT: sent to client since it is blocked
                    blocked = true;
                }
            }
            return blocked;
        }

        private void SendSTAT(int totalNumberOfClients, ClientInfo ci, StreamWriter sw)
        {
            int clientsWithinRadius;
            if (ci.ChannelFilter.ToLower().StartsWith("facebook")) //ci.IsOnFacebookChannel)
            {
                clientsWithinRadius = GetFacebookFriendsOnline(ci.FacebookID) + 1;  // add one to make peers == 1 when no peers (other than "me" :-)

            }
            else
            {
                clientsWithinRadius = GetClientsWithinRadius(ci.Latitude, ci.Longitude, ci.Radius, ci.ChannelFilter);
            }
            sw.WriteLine("STAT: " + totalNumberOfClients + "," + clientsWithinRadius + "," + ci.ChannelFilter + "," + ci.Radius + "," + "1");
            sw.Flush();
            if (DateTime.Now.Subtract(ci.FirstContact).TotalMinutes > 5 && ci.MessagesReceived == 0 && clientsWithinRadius == 1 && totalNumberOfClients > 5 && !ci.IsOnFacebookChannel && !ci.InfoMessageSent)
            {
                sw.WriteLine("MSG: No messages? No peers?   Fix it by setting range to max, uncheck the language filter and/or invite friends on the Facebook channel.");
                sw.Flush();
                ci.InfoMessageSent = true;
            }
        }

        private void doListen()
        {
            while (listenerThread != null)
            {
                try
                {
                    listener.Start();

                    do
                    {
                        try
                        {
                            TcpClient connection = listener.AcceptTcpClient();
                            Log("Connection made...");
                            ClientInfo ci = new ClientInfo(connection);
                            //clients.Add(ci);
                            //LogEvent("Adding new client " + ci.IpAddress);
                            new Thread(new ParameterizedThreadStart(doData)).Start(ci);
                        }
                        catch (Exception ex)
                        {
                            if (listenerThread != null)
                            {
                                LogEvent("doListen error: " + ex.Message);
                            }
                            else
                            {
                                LogEvent("Exiting doListen()");
                            }
                        }
                    } while (listenerThread != null);
                }
                catch (Exception ex)
                {
                    LogEvent("Socket creation error (" + listener.LocalEndpoint + "): " + ex.Message);
                    Thread.Sleep(10000);
                }
            }
        }

        private void doListen2()
        {
            while (listenerThread2 != null)
            {
                try
                {
                    listener2.Start();

                    do
                    {
                        try
                        {
                            TcpClient connection = listener2.AcceptTcpClient();
                            Log("Connection2 made...");
                            ClientInfo ci = new ClientInfo(connection);
                            new Thread(new ParameterizedThreadStart(doData)).Start(ci);
                        }
                        catch (Exception ex)
                        {
                            if (listenerThread2 != null)
                            {
                                LogEvent("doListen2 error: " + ex.Message);
                            }
                            else
                            {
                                LogEvent("Exiting doListen2()");
                            }
                        }
                    } while (listenerThread2 != null);
                }
                catch (Exception ex)
                {
                    LogEvent("Socket creation error (" + listener2.LocalEndpoint + "): " + ex.Message);
                    Thread.Sleep(10000);
                }
            }
        }

        public void Start()
        {
            listener = new TcpListener(IPAddress.Any, port);
            listenerThread = new Thread(new ThreadStart(doListen));
            new Thread(new ThreadStart(ForwarderThread)).Start();
            listenerThread.Start();
            Log("SpotCom Server started");
            listener2 = new TcpListener(IPAddress.Any, port2);
            listenerThread2 = new Thread(new ThreadStart(doListen2));
            listenerThread2.Start();
            Log("SpotCom Server secondary port enabled");
        }

        public void Stop()
        {
            listener.Stop();
            Log("SpotCom Server stopped");
            listenerThread = null;
            listener2.Stop();
            Log("SpotCom Server secondary port closed");
            listenerThread2 = null;
            foreach (ClientInfo ci in clients.ToArray())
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
            //connections++;
            try
            {
                NetworkStream stream = ci.Client.GetStream();
                StreamReader sr = new StreamReader(stream);
                StreamWriter sw = new StreamWriter(stream);
                sw.WriteLine("Welcome to SpotCom Server " + System.Reflection.Assembly.GetExecutingAssembly().GetName().Version);
                sw.Flush();
                //sw.WriteLine("MSG: Updating Skreeky server today. Sorry for the interruptions. Please email info@skreeky.com for more info.");
                //sw.Flush();

                //LogEvent("Adding new client " + ci.IpAddress);
                //clients.Add(ci);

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
                            // Remove possible facebook ID from collection
                            if (ci.FacebookID != "")
                            {
                                lock (((System.Collections.IDictionary)facebookFriends).SyncRoot)
                                {
                                    facebookFriends.Remove(ci.FacebookID);
                                }
                            }

                            sw.WriteLine("Bye!");
                            sw.Flush();
                            break;
                        }
                        else if (command.StartsWith("INFO:"))
                        {
                            Match m = Regex.Match(command, @"INFO:\s*([-\d\.]+),([-\d\.]+),(\d+),(.+?),(.+?),(.+?),(.+?)");
                            if (m.Success)  // new INFO
                            {
                                string d = System.Globalization.NumberFormatInfo.CurrentInfo.NumberDecimalSeparator;
                                ci.Latitude = double.Parse(m.Groups[1].Value.Replace(".", d));
                                ci.Longitude = double.Parse(m.Groups[2].Value.Replace(".", d));
                                ci.Radius = int.Parse(m.Groups[3].Value);
                                ci.GotINFO = true;
                                ci.LastContact = DateTime.Now;
                                ci.PendingSTAT = true;
                                // TODO: why not send STAT as direct response here?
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

                                if (Properties.Settings.Default.RunRules)
                                {
                                    foreach (Rule rule in Rules)
                                    {
                                        rule.Update(ci.Latitude, ci.Longitude, ci.ChannelFilter, ci);   // TODO: pass only ClientInfo as parameter?
                                    }
                                }

                                // Fix: send stat immediately (2010-06-15)
                                SendSTAT(Connections, ci, sw);
                            }
                            else
                            {
                                m = Regex.Match(command, @"INFO:\s*([-\d\.]+),([-\d\.]+),(\d+),(.+?),(.+?),(.+?)");
                                string d = System.Globalization.NumberFormatInfo.CurrentInfo.NumberDecimalSeparator;
                                ci.Latitude = double.Parse(m.Groups[1].Value.Replace(".", d));
                                ci.Longitude = double.Parse(m.Groups[2].Value.Replace(".", d));
                                ci.Radius = int.Parse(m.Groups[3].Value);
                                ci.GotINFO = true;
                                ci.LastContact = DateTime.Now;
                                ci.PendingSTAT = true;
                                // TODO: why not send STAT as direct response here?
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

                                if (Properties.Settings.Default.RunRules)
                                {
                                    foreach (Rule rule in Rules)
                                    {
                                        rule.Update(ci.Latitude, ci.Longitude, ci.ChannelFilter, ci);   // TODO: pass only ClientInfo as parameter?
                                    }
                                }

                                SendSTAT(Connections, ci, sw);
                            }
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
                        else if (command.StartsWith("TEXT:"))
                        {
                            Match m = Regex.Match(command, @"TEXT:\s*(.+)");
                            Enqueue(AudioMessage.FromText(m.Groups[1].Value, ci.Latitude, ci.Longitude));
                            Log("Got TEXT message: " + command);
                        }
                        else if (command.StartsWith("BLCK:"))
                        {
                            Match m = Regex.Match(command, @"BLCK:\s*(.+)");
                            string url = m.Groups[1].Value.Trim();
                            // TODO: handle BLCK: id
                            // 1. check so it is a new block (needed?)
                            // 2. increment block counter on client given by id
                            ClientInfo clientToBlock = ExtractClientFromUrl(url);
                            if (clientToBlock != null)
                            {
                                clientToBlock.BlockCounter++;
                            }
                            Log("Got BLCK (block) message: " + command);
                        }
                        else if (command.StartsWith(@"HELO:"))
                        {
                            // HELO: WinMo,5,en,01234567890ABCDEF012,MP3
                            Match m = Regex.Match(command, @"HELO:\s*(.+),(.+),(.+),(.+),(.+)");
                            if (m.Success)  // new HELO
                            {
                                string clientType = m.Groups[1].Value;
                                string clientVersion = m.Groups[2].Value;
                                string language = m.Groups[3].Value;    // TODO: add to database and client info!
                                string deviceID = m.Groups[4].Value;
                                string audioFormat = m.Groups[5].Value;
                                Log("Got new HELO message: " + command);
                                // Send welcome message
                                if (Properties.Settings.Default.ShowWelcomeMessage)
                                {
                                    sw.WriteLine("MSG: " + Properties.Settings.Default.WelcomeMessageText);
                                    sw.Flush();
                                }
                                // TODO: switch based on type (iPhone, WinMo, Win, etc.) and version 
                                ci.Name = Guid.NewGuid().ToString();
                                ci.Platform = clientType;
                                ci.LastContact = DateTime.Now;
                                ci.Version = int.Parse(clientVersion);
                                ci.DeviceID = deviceID;
                                switch (audioFormat)
                                {
                                    case "MP3":
                                        ci.FileType = ClientInfo.AudioFileType.MP3;
                                        break;
                                    case "WAV":
                                        ci.FileType = ClientInfo.AudioFileType.WAV;
                                        break;
                                }
                                sw.WriteLine("HELO: " + Properties.Settings.Default.ServerAddress + "," + Properties.Settings.Default.ServerPort + "," + Properties.Settings.Default.ServiceUrl + "," + ci.Name);
                                sw.Flush();
                                sw.WriteLine("STAT: " + clients.Count + "," + "1" + "," + "ALL" + "," + "100" + "," + "1"); // New: 2010-03-17
                                sw.Flush();
                                if (ci.Platform == "WinMo" && ci.Version <= 8)
                                {
                                    sw.WriteLine("MSG: Hello Windows Mobile User! Please, upgrade to the latest version at www.skreeky.com.");
                                    sw.Flush();
                                }

                                // Bugfix: 2010-08-15 => first remove client if it already exists
                                ClientInfo oldClient = clients.FindByDeviceID(ci.DeviceID);
                                if (oldClient != null)
                                {
                                    LogEvent("Removing (already existing) client " + ci.IpAddress);
                                    clients.Remove(oldClient);
                                }

                                // Clsient is added to collection first when we have received the HELO response
                                LogEvent("Adding new client " + ci.IpAddress);
                                clients.Add(ci);
                            }
                            else // old HELO
                            {
                                m = Regex.Match(command, @"HELO:\s*(.+),(.+)");
                                string clientType = m.Groups[1].Value;
                                string clientVersion = m.Groups[2].Value;
                                Log("Got HELO message: " + command);
                                // Send welcome message
                                if (Properties.Settings.Default.ShowWelcomeMessage)
                                {
                                    sw.WriteLine("MSG: " + Properties.Settings.Default.WelcomeMessageText);
                                    sw.Flush();
                                }
                                // TODO: switch based on type (iPhone, WinMo, Win, etc.) and version 
                                ci.Name = Guid.NewGuid().ToString();
                                ci.Platform = clientType;
                                ci.LastContact = DateTime.Now;
                                ci.Version = int.Parse(clientVersion);
                                sw.WriteLine("HELO: " + Properties.Settings.Default.ServerAddress + "," + Properties.Settings.Default.ServerPort + "," + Properties.Settings.Default.ServiceUrl + "," + ci.Name);
                                sw.Flush();
                                sw.WriteLine("STAT: " + clients.Count + "," + "1" + "," + "ALL" + "," + "100" + "," + "1"); // New: 2010-03-17
                                sw.Flush();
                                if (ci.Platform == "WinMo" && ci.Version <= 6)
                                {
                                    sw.WriteLine("MSG: Hello Windows Mobile User! Please, upgrade to the latest version at www.skreeky.com.");
                                    sw.Flush();
                                }

                                // Clsient is added to collection first when we have received the HELO response
                                LogEvent("Adding new client " + ci.IpAddress);
                                clients.Add(ci);
                            }
                        }
                        else if (command.StartsWith(@"FBID:"))  // facebook ID
                        {
                            Match m = Regex.Match(command, @"FBID:\s*(.+)");
                            Log("Got facebook ID message: " + command);
                            ci.FacebookID = m.Groups[1].Value;
                            if (facebookFriends.ContainsKey(ci.FacebookID))
                            {
                                lock (((System.Collections.IDictionary)facebookFriends).SyncRoot)
                                {
                                    // Clear previously stored facebook friends from list
                                    facebookFriends.Remove(ci.FacebookID);
                                }
                            }
                        }
                        else if (command.StartsWith(@"FBFR:"))  // facebook friend ID
                        {
                            if (ci.FacebookID != "")
                            {
                                Match m = Regex.Match(command, @"FBFR:\s*(.+)");
                                if (m.Success)
                                {
                                    Log("Got facebook friend ID message: " + command);
                                    // Add facebook ID to collection
                                    lock (((System.Collections.IDictionary)facebookFriends).SyncRoot)
                                    {
                                        try
                                        {
                                            string id = m.Groups[1].Value;
                                            if (!facebookFriends.ContainsKey(ci.FacebookID))
                                            {
                                                facebookFriends.Add(ci.FacebookID, new List<string>());
                                            }
                                            if (!facebookFriends[ci.FacebookID].Contains(id))
                                            {
                                                facebookFriends[ci.FacebookID].Add(id);
                                            }
                                        }
                                        catch
                                        {
                                        }
                                    }
                                }
                            }
                            else
                            {
                                Log("Unable to handle facebook friend ID (no FBID received).");
                            }
                        }
                        else if (ci.Platform == "joh" && command.StartsWith(@"DAT3:")) // Check status
                        {
                            foreach (ClientInfo client in Clients.ToArray())
                            {
                                sw.WriteLine(client.ToShortString());
                            }
                            sw.Flush();
                        }
                        else if (ci.Platform == "joh" && command.StartsWith(@"DAT2:")) // Check status
                        {
                            queue.Enqueue(new AudioMessage(command.Substring(5).TrimStart()));
                        }
                        else if (ci.Platform == "joh" && command.StartsWith(@"DAT1:")) // Check status
                        {
                            sw.WriteLine("Connections: " + Connections);
                            sw.WriteLine("Facebook stat:");
                            lock (((System.Collections.IDictionary)facebookFriends).SyncRoot)
                            {
                                try
                                {
                                    foreach (string key in facebookFriends.Keys)
                                    {
                                        sw.WriteLine(key);
                                        foreach (string id in facebookFriends[key])
                                        {
                                            sw.WriteLine("\t" + id);
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    sw.WriteLine("Error: " + ex.Message);
                                }
                            }
                            sw.WriteLine("Client stat:");
                            foreach (ClientInfo c in clients.ToArray())
                            {
                                sw.WriteLine(c.DeviceID);
                                sw.WriteLine("\t" + c.ChannelFilter);
                            }
                            sw.Flush();
                        }
                        else
                        {
                            Log("Command: " + command);
                        }
                    }
                    catch (Exception ex)
                    {
                        Log("Command error: " + command + " => " + ex.Message);
                    }
                } while (ci.Client.Connected);

                stream.Close();
                ci.Client.Close();

                // Remove possible facebook ID from collection
                if (ci.FacebookID != "")    // TODO: move to member
                {
                    lock (((System.Collections.IDictionary)facebookFriends).SyncRoot)
                    {
                        facebookFriends.Remove(ci.FacebookID);
                    }
                }
            }
            finally
            {
                //connections--;
            }
        }

        public void SetResponse(string response)
        {
            this.response = response;
            responseEvent.Set();
        }
    }
}
