using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Sockets;
using System.Net;
using System.Threading;

namespace Skreeky
{
    public class ClientInfo
    {
        private const string CHANNEL_FACEBOOK = "facebook";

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
        public readonly RuleVariables Variables = new RuleVariables();
        public string DeviceID = "";
        public string FacebookID = "";
        public string TwitterID = "";
        public int MessagesSent = 0;
        public int MessagesReceived = 0;
        public DateTime FirstContact = DateTime.Now;
        public bool InfoMessageSent = false;
        /// <summary>
        /// The number of blocks (BLCK:) received.
        /// </summary>
        public int BlockCounter = 0;
        /// <summary>
        /// Timestamp when send blocking occured.
        /// This is the time when we decided to block the client from sending anything (for a while) due to a high BlockCounter value.
        /// </summary>
        public DateTime BlockedAt = DateTime.MinValue;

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
            // TODO: fix row below...when should this happen? It takes a LONG time!!!
            //IpAddress = Dns.GetHostEntry(((IPEndPoint)client.Client.RemoteEndPoint).Address).AddressList[0].ToString();
            IpAddress = "0.0.0.0";
        }

        public override string ToString()
        {
            return Latitude + "\t" +
                Longitude + "\t" +
                Radius + "\t" +
                ChannelFilter + "\t" +
                this.HasPosition + "\t" +
                this.Name + "\t" +
                this.Platform + "\t" +
                this.Version + "\t" +
                this.DeviceID + "\t" + 
                this.FileType.ToString();
        }

        public string ToShortString()
        {
            return Math.Round(Latitude, 1) + "\t" +
                Math.Round(Longitude, 1) + "\t" +
                Radius + "\t" +
                ChannelFilter + "\t" +
                this.Platform + "," + this.Version + "\t" + 
                MessagesSent + "/" + MessagesReceived + "\t" +
                BlockCounter;
        }

        /// <summary>
        /// Returns true if the client is on the facebook channel
        /// </summary>
        public bool IsOnFacebookChannel
        {
            get
            {
                return (FacebookID != "") && (ChannelFilter.ToLower().StartsWith(CHANNEL_FACEBOOK));
            }
        }
    }

    public class ClientInfoCollection
    {
        private Mutex mutex = new Mutex();
        private List<ClientInfo> clients = new List<ClientInfo>();

        public void Add(ClientInfo ci)
        {
            mutex.WaitOne();
            clients.Add(ci);
            mutex.ReleaseMutex();
        }

        public ClientInfo[] ToArray()
        {
            return clients.ToArray();
        }

        public void Remove(ClientInfo ci)
        {
            mutex.WaitOne();
            clients.Remove(ci);
            mutex.ReleaseMutex();
        }

        public void Clear()
        {
            mutex.WaitOne();
            clients.Clear();
            mutex.ReleaseMutex();
        }

        public int Count
        {
            get 
            {
                mutex.WaitOne();
                int count = clients.Count;
                mutex.ReleaseMutex();
                return count;
            }
        }

        public void Save(string filename)
        {
            System.IO.StreamWriter sw = new System.IO.StreamWriter(filename);
            foreach (ClientInfo ci in this.ToArray())
            {
                sw.WriteLine(ci.ToShortString());
            }
            sw.Close();
        }

        public ClientInfo Find(string usernameGuid) 
        {
            ClientInfo ci = null;
            mutex.WaitOne();
            try
            {
                ci = clients.Find((c) => c.Name == usernameGuid);
            }
            catch
            {
            }
            mutex.ReleaseMutex();
            return ci;
        }

        public ClientInfo FindByDeviceID(string deviceId)
        {
            ClientInfo ci = null;
            mutex.WaitOne();
            try
            {
                ci = clients.Find((c) => c.DeviceID == deviceId);
            }
            catch
            {
            }
            mutex.ReleaseMutex();
            return ci;
        }
    }
}
