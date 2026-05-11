using System;
using System.Collections.Generic;
using System.Text;

namespace Skreeky
{
    public class Task
    {
        public enum TaskType
        {
            SendAudio,
            SendMessage,
            SendAd,
        }

        private string uriOrText = null;

        public string UriOrText
        {
            get { return uriOrText; }
            set { uriOrText = value; }
        }

        private TaskType type;

        public TaskType Type
        {
            get { return type; }
            set { type = value; }
        }

        public static Skreeky.SpotComServer server = null;

        public Task()
        {
        }

        public Task(TaskType type, string uriOrText)
        {
            this.type = type;
            this.uriOrText = uriOrText;
        }

        public void Do(double latitude, double longitude)
        {
            switch (type)
            {
                case TaskType.SendAd:
                    server.Enqueue(new AudioMessage(uriOrText, latitude, longitude));
                    break;
                case TaskType.SendAudio:
                    server.Enqueue(new AudioMessage(uriOrText));
                    break;
                case TaskType.SendMessage:
                    server.Enqueue(AudioMessage.FromMessage(uriOrText, latitude, longitude));
                    break;
            }
        }
    }
}
