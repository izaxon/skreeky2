using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Net.Sockets;
using System.Net;
using System.Threading;

namespace SpotCom
{
    public class SpotComServer
    {
        private TcpListener listener;
        private TcpClient connection;
        private Thread listenerThread;
        private int port;

        public delegate void RequestDelegate(string url);
        public event RequestDelegate Request;

        public delegate void LogEventDelegate(string message);
        public event LogEventDelegate LogEvent;

        public SpotComServer(int port)
        {
            this.port = port;
        }

        private void Log(string message)
        {
            if (LogEvent != null)
            {
                LogEvent(message);
            }
        }

        private void doListen()
        {
            try
            {
                listener = new TcpListener(IPAddress.Parse("127.0.0.1"), port);
                listener.Start();

                do
                {
                    connection = new TcpClient();
                    connection = listener.AcceptTcpClient();
                    // TODO: retrieve IP address
                    Log("Connection made...");
                    new Thread(new ParameterizedThreadStart(doData)).Start(connection);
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
        }

        private AutoResetEvent responseEvent = new AutoResetEvent(false);
        private string response;

        private void doData(object connection)
        {
            doData(connection as TcpClient);
        }

        private void doData(TcpClient connection)
        {
            NetworkStream stream = connection.GetStream();
            
            byte[] bufferIn = new byte[connection.ReceiveBufferSize];
            int bytesRead = stream.Read(bufferIn, 0, (int)connection.ReceiveBufferSize);
            string request = Encoding.UTF7.GetString(bufferIn, 0, bytesRead);
            Log("Request: " + request);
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
            connection.Close();
        }

        public void SetResponse(string response)
        {
            this.response = response;
            responseEvent.Set();
        }
    }
}
