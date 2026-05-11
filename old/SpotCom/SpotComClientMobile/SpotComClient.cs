using System;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Text.RegularExpressions;
using System.Net;
using System.Net.Sockets;
using System.IO;

namespace Skreeky
{
    // TODO: sätt upp push notification istället för att använda Socket (som inte finns i WP7) http://msdn.microsoft.com/en-us/library/ff402558(v=VS.92).aspx

    public class SpotComClient
    {
        private TcpClient client;
        private double latitude = 0.0;
        private double longitude = 0.0;
        private DateTime lastPositionAt = DateTime.MinValue;
        private bool bHeloSent = false;
        private string username;
        private int totalClients = -1;
        private int clientsWithinMyRadius = -1;
        private bool canTalk = false;
        private string language;

        private string SERVER_ADDR = "skreeky.com";
        private int SERVER_PORT = 81;
        private string SERVICE_URL = "http://skreeky.com/SpotComWS/Service1.asmx";

        /// <summary>
        /// Play audio file event delegate type.
        /// </summary>
        /// <param name="filename">Path to audio filename.</param>
        public delegate void PlayAudioFileDelegate(string filename);
        
        /// <summary>
        /// Event triggered to play a downloaded audio file.
        /// </summary>
        public event PlayAudioFileDelegate PlayAudioFile;

        /// <summary>
        /// Update UI event delegate.
        /// </summary>
        public delegate void UpdateUIDelegate();

        /// <summary>
        /// Event triggered when SpotComClient state has changed.
        /// These changes could affect the application user interface.
        /// </summary>
        public event UpdateUIDelegate UpdateUIEvent;    // TODO: rename to UpdateUI

        /// <summary>
        /// Ad message delegate.
        /// </summary>
        public delegate void MessageDelegate(string message);

        /// <summary>
        /// Event triggered when an ad message is received.
        /// </summary>
        public event MessageDelegate GotAdMessage;

        /// <summary>
        /// Event triggered when a MSG message is received.
        /// </summary>
        public event MessageDelegate GotMessage;

        /// <summary>
        /// Client disconnected delegate.
        /// </summary>
        public delegate void DisconnectedDelegate();

        /// <summary>
        /// Event triggered when the client is disconnected.
        /// This can be caused by an HELO redirect message.
        /// </summary>
        public event DisconnectedDelegate Disconnected;

        /// <summary>
        /// Constructs a SpotCom client.
        /// </summary>
        /// <param name="language">Current user language (e.g. "en").</param>
        /// <param name="latitude">Start latitude position.</param>
        /// <param name="longitude">Start longitude position.</param>
        public SpotComClient(string language, double latitude, double longitude)
        {
            this.language = language;
            this.latitude = latitude;
            this.longitude = longitude;
        }

        /// <summary>
        /// Sets the current position.
        /// </summary>
        /// <param name="latitude"></param>
        /// <param name="longitude"></param>
        public void SetPosition(double latitude, double longitude)
        {
            this.latitude = latitude;
            this.longitude = longitude;
            lastPositionAt = DateTime.Now;
        }

        /// <summary>
        /// Connects to the SpotCom server.
        /// </summary>
        public void ConnectToServer()
        {
            client = new TcpClient();
            client.Connect(SERVER_ADDR, SERVER_PORT);
            bHeloSent = false;
            new Thread(new ThreadStart(ClientThread)).Start();
        }

        /// <summary>
        /// Sets or gets the communication allowed flag.
        /// </summary>
        public bool CanCommunicate = true;

        /// <summary>
        /// Flag indicating if an audio file can be uploaded (to the SpotCom server).
        /// </summary>
        public bool CanTalk
        {
            get
            {
                return canTalk;
            }
        }

        /// <summary>
        /// Posts the updateUI event to listeners.
        /// </summary>
        private void UpdateUI()
        {
            if(UpdateUIEvent != null)
            {
                UpdateUIEvent();
            }
        }

        /// <summary>
        /// Downloads a file from the internet.
        /// </summary>
        /// <param name="url">URL to file to download.</param>
        /// <returns>Path to downloaded file.</returns>
        private string DownloadFile(string url)
        {
            int totalLength = 0;
            string filename = Path.GetTempFileName() + url.Substring(url.LastIndexOf('.'));

            WebRequest request = WebRequest.Create(url);
            request.Credentials = CredentialCache.DefaultCredentials;
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            Stream dataStream = response.GetResponseStream();
            BinaryReader reader = new BinaryReader(dataStream);
            BinaryWriter writer = new BinaryWriter(new FileStream(filename, FileMode.Create));
            byte[] buffer = new byte[1024];
            int length;
            do
            {
                try
                {
                    length = reader.Read(buffer, 0, buffer.Length);
                    writer.Write(buffer, 0, length);
                    totalLength += length;
                }
                catch (ArgumentException)
                {
                    while (reader.PeekChar() != -1)
                    {
                        writer.Write(reader.Read());
                    }
                    break;
                }
                catch
                {
                    while (reader.PeekChar() != -1)
                    {
                        writer.Write(reader.Read());
                    }
                    break;
                }
            } while (length > 0);

            try
            {
                reader.Close();
                dataStream.Close();
                response.Close();
                writer.Close();
            }
            catch
            {
            }
            return filename;
        }

        /// <summary>
        /// Internal client thread. Handles communication with the SpotCom server.
        /// </summary>
        private void ClientThread()
        {
            try
            {
                StreamReader sr = new StreamReader(client.GetStream());
                while (true)
                {
                    if (!CanCommunicate)
                    {
                        throw new Exception("Data not allowed when roaming");  // stop communication when roaming
                    }
                    string message = sr.ReadLine();
                    if (message.StartsWith("GOT:"))
                    {
                        if (!message.Contains(username))
                        {
                            string filename = DownloadFile(message.Substring(5));
                            if (PlayAudioFile != null)
                            {
                                PlayAudioFile(filename);
                            }
                        }
                    }
                    else if (message.StartsWith("STAT:"))
                    {
                        try
                        {
                            Match m = Regex.Match(message, @"STAT:\s*(\d+),(\d+),(.+),(\d+),(\d+)");
                            if (m.Success)
                            {
                                totalClients = int.Parse(m.Groups[1].Value);
                                clientsWithinMyRadius = int.Parse(m.Groups[2].Value);
                                // TODO: not used when we have a list of predefined channels    ChannelFilter = m.Groups[3].Value;
                                // TODO: handle preferred radius
                                int preferredRadius = int.Parse(m.Groups[4].Value);
                                int canTalkFlag = int.Parse(m.Groups[5].Value);
                                canTalk = (canTalkFlag == 1);
                                UpdateUI();
                            }
                            else
                            {
                                m = Regex.Match(message, @"STAT:\s*(\d+),(\d+),(.+),(\d+)");
                                totalClients = int.Parse(m.Groups[1].Value);
                                clientsWithinMyRadius = int.Parse(m.Groups[2].Value);
                                // TODO: not used when we have a list of predefined channels    ChannelFilter = m.Groups[3].Value;
                                // TODO: handle preferred radius
                                int preferredRadius = int.Parse(m.Groups[4].Value);
                                UpdateUI();
                            }
                        }
                        catch
                        {
                            System.Diagnostics.Debug.WriteLine("Failed to parse STAT message");
                        }
                    }
                    else if (message.StartsWith("AD:"))
                    {
                        try
                        {
                            Match m = Regex.Match(message, @"AD:\s+(.+)");
                            //adQueue.Enqueue(m.Groups[1].Value);
                            if (GotAdMessage != null)
                            {
                                GotAdMessage(m.Groups[1].Value);
                            }
                            UpdateUI();
                        }
                        catch
                        {
                        }
                    }
                    else if (message.StartsWith("HELO:"))
                    {
                        try
                        {
                            Match m = Regex.Match(message, @"HELO:\s+(.+),(.+),(.+),(.+)");
                            if (m.Success)
                            {
                                bool changed = ((SERVER_ADDR != m.Groups[1].Value) || (SERVER_PORT != int.Parse(m.Groups[2].Value)));
                                SERVER_ADDR = m.Groups[1].Value;
                                SERVER_PORT = int.Parse(m.Groups[2].Value);
                                SERVICE_URL = m.Groups[3].Value;
                                username = m.Groups[4].Value;
                                // TODO: save above to disk

                                if (changed)
                                {
                                    // Reconnect
                                    //StopRecording();
                                    SendQuit();
                                    client.Close();
                                    if (Disconnected != null)
                                    {
                                        Disconnected();
                                    }
                                    ConnectToServer();
                                    return;
                                }

                                UpdateUI();
                            }
                        }
                        catch
                        {
                        }
                    }
                    else if (message.StartsWith("MSG:"))
                    {
                        try
                        {
                            Match m = Regex.Match(message, @"MSG:\s+(.+)");
                            if (GotMessage != null)
                            {
                                GotMessage(m.Groups[1].Value);
                            }
                        }
                        catch
                        {
                        }
                    }
                    else
                    {
                        //MessageBox.Show(message);
                        // TODO: add message to log window?
                    }
                }
            }
            catch (Exception ex)
            {
                // TODO: uncheck connected check box...or reconnect?
                SendQuit();
                client.Close();
                if (Disconnected != null)
                {
                    Disconnected();
                }
                UpdateUI();
            }
        }

        /// <summary>
        /// Stops audio recording.
        /// </summary>
        public void SendAudioClip(byte[] audioData)
        {
            // Upload file
            //FileStream fs = new FileStream(audioFilename, FileMode.Open);
            //BinaryReader br = new BinaryReader(fs);
            //byte[] data = br.ReadBytes((int)fs.Length);
            //br.Close();
            SpotComWS.Service1 service = new SpotComWS.Service1();
            service.Url = SERVICE_URL;
            service.Upload(username, latitude, longitude, audioData, ChannelFilter);
        }

        /// <summary>
        /// Sets or gets if the language filter is on.
        /// </summary>
        public bool LanguageFilter = true;

        /// <summary>
        /// Sets or gets the channel name.
        /// </summary>
        public string ChannelName = "ALL";

        /// <summary>
        /// Gets the channel filter string.
        /// </summary>
        private string ChannelFilter
        {
            get
            {
                if (LanguageFilter)
                {
                    return ChannelName + "-" + language;
                }
                else
                {
                    return ChannelName;
                }
            }
        }

        /// <summary>
        /// Sends the quit message to the server.
        /// </summary>
        private void SendQuit()
        {
            Send("QUIT");
        }

        /// <summary>
        /// Sends message to the server.
        /// </summary>
        /// <param name="packet">Message string.</param>
        private void Send(string packet)
        {
            try
            {
                StreamWriter sw = new StreamWriter(client.GetStream());
                sw.WriteLine(packet);
                sw.Flush();
            }
            catch
            {
                // TODO: handle exception
            }
        }
    }
}
