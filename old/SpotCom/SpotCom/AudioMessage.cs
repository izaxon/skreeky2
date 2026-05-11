using System;
using System.Collections.Generic;
using System.Text;

namespace Skreeky
{
    public class AudioMessage
    {
        public enum MessageType
        {
            Audio,
            Status,
            Ad,
            Message,
            Audio2,
            Photo,
            Text,
        }

        public string Filename;
        public int TotalNumberOfClients;
        public string AdUrl;
        public double Latitude;
        public double Longitude;
        public string MessageText;
        public string Username;
        public string Filter;
        public double Radius;
        public DateTime CreatedAt = DateTime.Now;

        public MessageType Type;

        public AudioMessage(MessageType type)
        {
            Type = type;
        }

        public AudioMessage(string filename)
        {
            Filename = filename;
            Type = MessageType.Audio;
        }

        /// <summary>
        /// TODO: New constructor to be used by new web service method
        /// </summary>
        /// <param name="filename"></param>
        /// <param name="latitude"></param>
        /// <param name="longitude"></param>
        /// <param name="filter"></param>
        /// <param name="username"></param>
        /// <param name="radius"></param>
        public AudioMessage(string filename, double latitude, double longitude, string filter, string username, double radius)
        {
            Filename = filename;
            Type = MessageType.Audio2;
            Latitude = latitude;
            Longitude = longitude;
            Filter = filter;
            Username = username;
            Radius = radius;
        }

        public AudioMessage(int numberOfClients)
        {
            TotalNumberOfClients = numberOfClients;
            Type = MessageType.Status;
        }

        public AudioMessage(string adUrl, double latitude, double longitude)
        {
            AdUrl = adUrl;
            Type = MessageType.Ad;
            Latitude = latitude;
            Longitude = longitude;
        }

        public static AudioMessage FromMessage(string messageText, double latitude, double longitude)
        {
            AudioMessage msg = new AudioMessage(MessageType.Message);
            msg.Latitude = latitude;
            msg.Longitude = longitude;
            msg.MessageText = messageText;
            return msg;
        }

        public static AudioMessage FromText(string messageText, double latitude, double longitude)
        {
            AudioMessage msg = new AudioMessage(MessageType.Text);
            msg.Latitude = latitude;
            msg.Longitude = longitude;
            msg.MessageText = messageText;
            return msg;
        }
    }
}
