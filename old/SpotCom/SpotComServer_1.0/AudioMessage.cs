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
        }

        public string Filename;
        public int TotalNumberOfClients;
        public string AdUrl;
        public double Latitude;
        public double Longitude;
        public string MessageText;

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
    }
}
