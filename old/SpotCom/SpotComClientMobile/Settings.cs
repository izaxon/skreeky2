using System;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Xml.Serialization;

namespace Skreeky
{
    public class Settings
    {
        public static Settings Load(string filename)
        {
            Settings node;
            XmlSerializer s = new XmlSerializer(typeof(Settings));
            TextReader tr = new StreamReader(filename);
            node = (Settings)s.Deserialize(tr);
            tr.Close();
            return node;
        }

        public void Save(string filename)
        {
            XmlSerializer s = new XmlSerializer(typeof(Settings));
            TextWriter w = new StreamWriter(filename);
            s.Serialize(w, this);
            w.Close();
        }

        public double Latitude = 0.0;
        public double Longitude = 0.0;

        public string TwitterUsername = "";
        public string TwitterPassword = "";
        public bool AutoTwitter = false;

        public string FacebookCode = "";

        public string Channel = "ALL";
    }
}
