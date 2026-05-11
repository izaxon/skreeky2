using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Configuration;
using System.Messaging;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace SpotComWS
{
    /// <summary>
    /// Summary description for Service1
    /// </summary>
    [WebService(Namespace = "http://skreeky.com")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    public class Service1 : System.Web.Services.WebService
    {
        private static int counter = 0;
        private static int photoCounter = 0;

        //[WebMethod]
        //public void Test()
        //{
        //    GetPhotos(12, 57, 100, 10);
        //}

        public class PhotoInfo
        {
            public double Distance { get; set; }
            public DateTime Timestamp { get; set; }
            public string Url { get; set; }
        }

        [WebMethod]
        public PhotoInfo[] GetPhotos(double latitude, double longitude, double radius, int count)
        {
            // TODO: limit count
            List<string> photos = new List<string>();
            string baseUrl = ConfigurationSettings.AppSettings["BaseUrl"];
            const double kEarthRadiusKms = 6376.5;
            const double kEarthOmkretsInMeters = kEarthRadiusKms * 2.0 * Math.PI * 1000.0;
            const double kMetersPerDegree = kEarthOmkretsInMeters / 360.0;
            //radius = radius * radius / 40064731.1;
            using (SkreekyDataClassesDataContext dc = new SkreekyDataClassesDataContext())
            {
                var list = from photo in dc.Photos
                           let dist = kMetersPerDegree * Math.Sqrt((latitude - photo.Latitude) * (latitude - photo.Latitude) + (longitude - photo.Longitude) * (longitude - photo.Longitude))
                           where dist <= radius
                           orderby photo.Timestamp descending
                           //select /*photo.Timestamp.Ticks + "|" + */baseUrl + photo.PhotoFilename;       // TODO: select better format for the timestamp
                           select new PhotoInfo
                           {
                               Url = baseUrl + photo.PhotoFilename,
                               Timestamp = photo.Timestamp,
                               Distance = dist,
                           };
                return list.Take(count).ToArray();
            }
        }

        [WebMethod]
        public void SharePhoto(string username, double latitude, double longitude, byte[] photoFile, string filter, string ext)
        {
            if (photoFile.Length > int.Parse(ConfigurationSettings.AppSettings["PhotoFileLengthLimit"]))
            {
                return;  // skip too large files
            }
            string path = ConfigurationSettings.AppSettings["AudioFilesPath"];
            // TODO: create better filename?
            filter = filter.Replace("*", "MANYMANY").Replace("?", "ANYANY");
            string filename = "photo_" + username + "_" + (latitude * 100000).ToString("0") + "_" + (longitude * 100000).ToString("0") + "_" + filter + "_";
            lock (this)
            {
                filename += (photoCounter + 1).ToString("00000") + "." + ext;
                photoCounter++;
            }
            BinaryWriter bw = new BinaryWriter(new FileStream(Server.MapPath(Path.Combine(path, filename)), FileMode.Create));
            bw.Write(photoFile);
            bw.Close();

            System.Messaging.MessageQueue queue = new MessageQueue(ConfigurationSettings.AppSettings["QueueName"]);
            queue.Formatter = new XmlMessageFormatter(new string[] { "System.String" });
            queue.Send(filename);   // TODO: send filename|latitude|longitude|filter|username
            LogPhotoToDatabase(username, latitude, longitude, filename);
        }

        [WebMethod]
        public void Upload(string username, double latitude, double longitude, byte[] audioFile, string filter)
        {
            // TODO: check username?
            // TODO: add challange code or encrypted data (to ensure client is valid)?

            if (audioFile.Length > int.Parse(ConfigurationSettings.AppSettings["AudioFileLengthLimit"]))
            {
                return;  // skip too large files
            }
            string path = ConfigurationSettings.AppSettings["AudioFilesPath"];
            // TODO: create better filename?
            filter = filter.Replace("*", "MANYMANY").Replace("?", "ANYANY");
            string filename = username + "_" + (latitude * 100000).ToString("0") + "_" + (longitude * 100000).ToString("0") + "_" + filter + "_";
            lock (this)
            {
                filename += (counter + 1).ToString("00000") + ".wav";
                counter++;
            }
            BinaryWriter bw = new BinaryWriter(new FileStream(Server.MapPath(Path.Combine(path, filename)), FileMode.Create));
            bw.Write(audioFile);
            bw.Close();

            System.Messaging.MessageQueue queue = new MessageQueue(ConfigurationSettings.AppSettings["QueueName"]);
            queue.Formatter = new XmlMessageFormatter(new string[] { "System.String" });
            queue.Send(filename);   // TODO: send filename|latitude|longitude|filter|username

            //try
            //{
            //    DataSetSkreeky.ClientContactsDataTable table = new DataSetSkreeky.ClientContactsDataTable();
            //    DataSetSkreekyTableAdapters.ClientContactsTableAdapter adapter = new SpotComWS.DataSetSkreekyTableAdapters.ClientContactsTableAdapter();
            //    //adapter.Fill(table);
            //    table.AddClientContactsRow(DateTime.Now, latitude, longitude, username, filename, HttpContext.Current.Request.UserHostAddress);
            //    adapter.Update(table);
            //}
            //catch
            //{
            //}

            //System.Threading.Mutex mutex = new System.Threading.Mutex(false, "logfilewrite");
            //try
            //{
            //    mutex.WaitOne(100);
            //    StreamWriter sw = new StreamWriter(Server.MapPath(ConfigurationSettings.AppSettings["LogFile"]), true);
            //    sw.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\t" + latitude + "\t" + longitude + "\t" + username + "\t" + filename + "\t" + HttpContext.Current.Request.UserHostAddress);
            //    sw.Close();
            //}
            //catch
            //{
            //}
            //finally
            //{
            //    mutex.ReleaseMutex();
            //}

            LogToDatabase(username, latitude, longitude, filename);
        }

        private static void LogToDatabase(string username, double latitude, double longitude, string filename)
        {
            if (ConfigurationSettings.AppSettings["UseDatabase"] != "0")
            {
                //try
                //{
                using (SkreekyDataClassesDataContext context = new SkreekyDataClassesDataContext())
                {
                    FileUpload fu = new FileUpload();
                    fu.Filename = filename;
                    fu.IpAddress = HttpContext.Current.Request.UserHostAddress;
                    fu.Latitude = latitude;
                    fu.Longitude = longitude;
                    fu.Timestamp = DateTime.UtcNow;
                    fu.Username = username;
                    context.FileUploads.InsertOnSubmit(fu);
                    context.SubmitChanges();
                }
                //}
                //catch (Exception ex)
                //{
                //}
            }
        }

        private static void LogPhotoToDatabase(string username, double latitude, double longitude, string photoFilename)
        {
            if (ConfigurationSettings.AppSettings["UseDatabase"] != "0")
            {
                try
                {
                    using (SkreekyDataClassesDataContext context = new SkreekyDataClassesDataContext())
                    {
                        Photo fu = new Photo();
                        fu.PhotoFilename = photoFilename;
                        fu.IpAddress = HttpContext.Current.Request.UserHostAddress;
                        fu.Latitude = latitude;
                        fu.Longitude = longitude;
                        fu.Timestamp = DateTime.UtcNow;
                        fu.Username = username;
                        context.Photos.InsertOnSubmit(fu);
                        context.SubmitChanges();
                    }
                }
                catch (Exception ex)
                {
                }
            }
        }

        [WebMethod]
        public void Upload2(string username, double latitude, double longitude, byte[] audioFile, string filter, string ext)
        {
            // TODO: check username?
            // TODO: add challange code or encrypted data (to ensure client is valid)?

            if (audioFile.Length > int.Parse(ConfigurationSettings.AppSettings["AudioFileLengthLimit"]))
            {
                return;  // skip too large files
            }

            ext = ext.ToUpper();
            if (ext != "WAV" && ext != "MP3")
            {
                return;
            }

            string path = ConfigurationSettings.AppSettings["AudioFilesPath"];
            filter = filter.Replace("*", "MANYMANY").Replace("?", "ANYANY");
            // TODO: do not have information in the filename => todo fix GOT: message
            string filename = username + "_" + (latitude * 100000).ToString("0") + "_" + (longitude * 100000).ToString("0") + "_" + filter + "_";
            lock (this)
            {
                filename += (counter + 1).ToString("00000") + "." + ext.ToLower();
                counter++;
            }
            BinaryWriter bw = new BinaryWriter(new FileStream(Server.MapPath(Path.Combine(path, filename)), FileMode.Create));
            bw.Write(audioFile);
            bw.Close();

            System.Messaging.MessageQueue queue = new MessageQueue(ConfigurationSettings.AppSettings["QueueName"]);
            queue.Formatter = new XmlMessageFormatter(new string[] { "System.String" });
            queue.Send(filename + "|" +
                latitude + "|" +
                longitude + "|" +
                filter + "|" +
                username);

            //try
            //{
            //    DataSetSkreeky.ClientContactsDataTable table = new DataSetSkreeky.ClientContactsDataTable();
            //    DataSetSkreekyTableAdapters.ClientContactsTableAdapter adapter = new SpotComWS.DataSetSkreekyTableAdapters.ClientContactsTableAdapter();
            //    //adapter.Fill(table);
            //    table.AddClientContactsRow(DateTime.Now, latitude, longitude, username, filename, HttpContext.Current.Request.UserHostAddress);
            //    adapter.Update(table);
            //}
            //catch
            //{
            //}

            //System.Threading.Mutex mutex = new System.Threading.Mutex(false, "logfilewrite");
            //try
            //{
            //    mutex.WaitOne(100);
            //    StreamWriter sw = new StreamWriter(Server.MapPath(ConfigurationSettings.AppSettings["LogFile"]), true);
            //    sw.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\t" + latitude + "\t" + longitude + "\t" + username + "\t" + filename + "\t" + HttpContext.Current.Request.UserHostAddress);
            //    sw.Close();
            //}
            //catch
            //{
            //}
            //finally
            //{
            //    mutex.ReleaseMutex();
            //}

            LogToDatabase(username, latitude, longitude, filename);
        }
    }
}
