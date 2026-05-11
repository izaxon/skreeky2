using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Threading;
using System.Net.Sockets;
using System.Net;


namespace Skreeky
{
    public class Client
    {
        public enum AudioFileType
        {
            WAV,
            MP3,
        }

        public double Latitude = 0;
        public double Longitude = 0;
        public double Radius = 100;
        public string UserID = null;
        public TcpClient ClientTcp;
        public string IpAddress;
        public AudioFileType FileType = AudioFileType.WAV;
        public string ChannelFilter = "*";
        public bool HasPosition = false;

        /// <summary>
        /// Indicates if the server has received a valid INFO packet.
        /// </summary>
        public bool GotINFO = false;

        public DateTime LastContact = DateTime.MinValue;

        /// <summary>
        /// Indicates if the server should send a STAT to the client.
        /// </summary>
        public bool PendingSTAT = false;

        public BannerManager BannerManager = new BannerManager(); // These should not be here... where???
        public AudioClipManager AudioClipManager = new AudioClipManager(); // These should not be here... where???

        public Client(TcpClient clientTcp)
        {
            ClientTcp = clientTcp;
            IpAddress = ClientTcp.Client.LocalEndPoint.ToString(); //.RemoteEndPoint.ToString();

        }
    }

    public class Banner
    {
        private static int uniqueIdCounter = 0;
        private static Mutex mutex = new Mutex();

        public string Filename;
        public Position BannerPosition;
        public double PublishRadius = 1000; // The radius within which the Banners should be published

        public DateTime CreatedAt;

        public Banner()
        {
            CreatedAt = DateTime.Now.ToUniversalTime();
            CreateFilename();
        }

        private void CreateFilename()
        {
            Filename = GetUniqueId().ToString().PadLeft(10, '0') + ".jpg";
        }

        public int GetUniqueId()
        {
            mutex.WaitOne();
            uniqueIdCounter++;
            int ret = uniqueIdCounter;
            mutex.ReleaseMutex();
            return ret;
        }

    }

    public class BannerManager : Queue<Banner>
    {
        public string BannerPath = "c:\\temp";

        public void PublishBanner(double latitude, double longitude, byte[] bannerData, double publishRadius)
        {
            Banner bannerItem = new Banner();
            bannerItem.BannerPosition.X = latitude;
            bannerItem.BannerPosition.Y = longitude;
            bannerItem.PublishRadius = publishRadius;
            try
            {
                BinaryWriter bw = new BinaryWriter(new FileStream(Path.Combine(BannerPath, bannerItem.Filename), FileMode.Create, FileAccess.Write));
                bw.Write(bannerData);
                bw.Close();

                Enqueue(bannerItem);
            }
            catch
            {
                // TODO: log
            }
        }

        /// <summary>
        /// Gets banners to be publised for  a specific user.
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public Banner[] GetBanners(Client user)
        {
            List<Banner> bannersWinInRadius = new List<Banner>();

            Position userPos = new Position(user.Latitude, user.Longitude, Position.PositionTypeEnum.LatLong);

            foreach (Banner banner in user.BannerManager.ToArray())
            {
                if (banner.BannerPosition.WithinRadius(userPos, banner.PublishRadius))
                {
                    bannersWinInRadius.Add(banner);
                }
            }

            return bannersWinInRadius.ToArray();
        }
    }


    public class AudioClip
    {
        private static int uniqueIdCounter = 0;
        private static Mutex mutex = new Mutex();

        public string Filename;
        public Position ClipPosition;
        public double Latitude;
        public double Longitude;
        // TODO: public User Creator;

        /// <summary>
        /// UTC creation time.
        /// </summary>
        public DateTime CreatedAt;

        public AudioClip()
        {
            CreatedAt = DateTime.Now.ToUniversalTime();
            CreateFilename();
        }

        private void CreateFilename()
        {
            Filename = GetUniqueId().ToString().PadLeft(10, '0') + ".wav";
        }

        public int GetUniqueId()
        {
            mutex.WaitOne();
            uniqueIdCounter++;
            int ret = uniqueIdCounter;
            mutex.ReleaseMutex();
            return ret;
        }
    }

    public class AudioClipManager : Queue<AudioClip>
    {
        public string AudioClipPath = "c:\\temp";

        public void Upload(double latitude, double longitude, byte[] audioData)
        {
            AudioClip clip = new AudioClip();
            clip.ClipPosition.X = longitude;
            clip.ClipPosition.Y = latitude;
            try
            {
                BinaryWriter bw = new BinaryWriter(new FileStream(Path.Combine(AudioClipPath, clip.Filename), FileMode.Create, FileAccess.Write));
                bw.Write(audioData);
                bw.Close();

                Enqueue(clip);
            }
            catch
            {
                // TODO: log
            }
        }

        /// <summary>
        /// Gets audio clips for a specific user.
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public AudioClip[] GetAudioClips(Client user)
        {
            List<AudioClip> clipsWinInRadius = new List<AudioClip>();

            Position userPos = new Position(user.Latitude, user.Longitude, Position.PositionTypeEnum.LatLong);

            foreach (AudioClip clip in user.AudioClipManager.ToArray())
            {
                if (clip.ClipPosition.WithinRadius(userPos, user.Radius))
                {
                    clipsWinInRadius.Add(clip);
                }
            }

            return clipsWinInRadius.ToArray();
        }
    }
}
