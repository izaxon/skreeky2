using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Threading;

namespace Skreeky
{
    public class User
    {
        public double Latitude = 0;
        public double Longitude = 0;

        /// <summary>
        /// Radius in meters.
        /// </summary>
        public double Radius = 100;

        // TODO: public TcpSocket...
        public string UserID = null;
    }

    public class AudioClip
    {
        private static int uniqueIdCounter = 0;
        private static Mutex mutex = new Mutex();

        public string Filename;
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
            clip.Longitude = longitude;
            clip.Latitude = latitude;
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
        public AudioClip[] GetAudioClips(User user)
        {
            // TODO: check against position here...
            return null;
        }
    }
}
