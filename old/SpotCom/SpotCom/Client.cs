using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Threading;
using System.Net.Sockets;
using System.Net;

namespace Skreeky
{
    public class ClientInfo2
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

        public BannerManager BannerManager = new BannerManager(); // Should be in the SpotComServer.cs?
        public AudioClipManager AudioClipManager = new AudioClipManager(); // Should be in the SpotComServer.c?

        public ClientInfo2(TcpClient client)
        {
            Client = client;
            IpAddress = Dns.GetHostEntry(((IPEndPoint)client.Client.RemoteEndPoint).Address).AddressList[0].ToString();
        }

    }

    public class ClientInfoCollection2 : List<ClientInfo2>
    {
    }

    /// <summary>
    /// Handles clients and client interactions. The key is the unique ID (possibly an INT?)
    /// </summary>
    public class ClientManager : Dictionary<String, ClientInfo2>
    {


    }

}
