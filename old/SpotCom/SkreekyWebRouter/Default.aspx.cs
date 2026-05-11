using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net.Sockets;
using System.IO;
using System.Text;
using System.Threading;
using System.Configuration;

public partial class _Default : System.Web.UI.Page 
{
    private class ClientInfo
    {
        public ClientInfo(string address, int port)
        {
            client = new TcpClient(address, port);
        }
        //public ClientInfo(TcpClient client)
        //{
        //    Client = client;
        //}

        private TcpClient client;
        public DateTime LastContact = DateTime.Now;
        public bool Idle = true;    // set to false if in response waiting state

        public bool Connected
        {
            get
            {
                return client.Connected;
            }
        }

        public NetworkStream GetStream()
        {
            return client.GetStream();
        }
    }

    //private static Dictionary<string, TcpClient> cache = new Dictionary<string, TcpClient>();   // TODO: replace TcpClient with ClientInfo

    private class ClientInfoCache
    {
        private Dictionary<string, ClientInfo> cache = new Dictionary<string, ClientInfo>();
        private Mutex mutex = new Mutex();
        private DateTime lastCleanup = DateTime.MinValue;

        public TimeSpan TimeSinceLastCleanup
        {
            get
            {
                TimeSpan ret;
                mutex.WaitOne();
                try
                {
                    ret = DateTime.Now.Subtract(lastCleanup);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    mutex.ReleaseMutex();
                }
                return ret;
            }
        }

        public bool ContainsKey(string key)
        {
            bool ret;
            mutex.WaitOne();
            try
            {
                ret = cache.ContainsKey(key);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                mutex.ReleaseMutex();
            }
            return ret;
        }

        public ClientInfo this[string key]
        {
            get
            {
                mutex.WaitOne();
                try
                {
                    return cache[key];
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    mutex.ReleaseMutex();
                }
            }
        }

        public void Remove(string key)
        {
            mutex.WaitOne();
            try
            {
                cache.Remove(key);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                mutex.ReleaseMutex();
            }
        }

        public void Add(string key, ClientInfo ci)
        {
            mutex.WaitOne();
            try
            {
                cache.Add(key, ci);
            }
            catch(Exception ex)
            {
                throw ex;
            }
            finally
            {
                mutex.ReleaseMutex();
            }
        }

        /// <summary>
        /// Removes old clients from cache.
        /// </summary>
        public void Cleanup()
        {
            mutex.WaitOne();
            try
            {
                List<string> clientsToRemove = new List<string>();
                foreach (string key in cache.Keys)
                {
                    if (DateTime.Now.Subtract(cache[key].LastContact).TotalMinutes > 5)
                    {
                        clientsToRemove.Add(key);
                    }
                }
                foreach (string key in clientsToRemove)
                {
                    cache.Remove(key);
                }
                lastCleanup = DateTime.Now;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                mutex.ReleaseMutex();
            }
        }
    }

    private static ClientInfoCache cache = new ClientInfoCache();

    // TODO: split this feature into two functions? one for sending commands and another for retrieving (poll) data back?

    protected void Page_Load(object sender, EventArgs e)
    {
        string id = Request["id"];
        string command = Request["command"];
        string listen = Request["listen"];
        if (id == null || (command == null && listen == null))
        {
            // TODO: handle faulty request
            Response.Clear();
            Response.End();
        }
        else
        {
            // Prepare response
            Response.Expires = 0;
            Response.Buffer = false;
            Response.BufferOutput = false;
            Response.Clear();

            // Connect
            ClientInfo client;
            if (cache.ContainsKey(id))
            {
                if (cache[id].Connected)
                {
                    client = cache[id];
                }
                else
                {
                    cache.Remove(id);
                    client = new ClientInfo(ConfigurationManager.AppSettings["Server"], int.Parse(ConfigurationManager.AppSettings["Port"]));
                    cache.Add(id, client);
                }
            }
            else
            {
                client = new ClientInfo(ConfigurationManager.AppSettings["Server"], int.Parse(ConfigurationManager.AppSettings["Port"]));
                cache.Add(id, client);
            }

            if (command != null)
            {
                try
                {
                    StreamWriter sw = new StreamWriter(client.GetStream());
                    sw.WriteLine(command);
                    sw.Flush();
                }
                catch (IOException)
                {
                    cache.Remove(id);
                }
            }
            else if (listen != null)
            {
                try
                {
                    int counter = 0;
                    DateTime lastData = DateTime.Now;
                    try
                    {
                        while (true)
                        {
                            if (client.GetStream().DataAvailable)
                            {
                                lastData = DateTime.Now;
                                byte[] data = new byte[100];
                                int len = client.GetStream().Read(data, 0, data.Length);
                                string temp = Encoding.ASCII.GetString(data, 0, len);
                                Response.Write(temp);
                                Response.Flush();
                                counter += len;
                            }
                            else
                            {
                                Thread.Sleep(100);
                                if (DateTime.Now.Subtract(lastData).TotalSeconds > int.Parse(ConfigurationManager.AppSettings["TimeoutInSeconds"]))
                                {
                                    break;
                                }
                            }
                        }
                    }
                    catch
                    {
                    }
                }
                catch (IOException)
                {
                    cache.Remove(id);
                }
            }
            Response.End();
        }

        // Now and then remove old clients from cache
        if(cache.TimeSinceLastCleanup.TotalMinutes > 10)
        {
            cache.Cleanup();
        }
    }
}
