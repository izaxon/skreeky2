using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using System.IO;
using System.Xml.Serialization;

namespace Skreeky
{
    public class Rule
    {
        public string Name = null;
        public Task EnteringTask = null;
        public Task ExitingTask = null;
        public Task BeenInsideTask = null;
        public Task BeenOutsideTask = null;

        public double Latitude = 0;
        public double Longitude = 0;
        public double Radius = 0;
        public string Channel = "";

        public TimeSpan OutsideTimeout = TimeSpan.MaxValue;
        public TimeSpan InsideTimeout = TimeSpan.MaxValue;

        public Rule()
        {
        }

        public Rule(string name, double latitude, double longitude, double radius, string channel, Task enter, Task exit, Task inside, Task outside)
        {
            this.Name = name;
            this.Latitude = latitude;
            this.Longitude = longitude;
            this.Radius = radius;
            this.Channel = channel;
            this.EnteringTask = enter;
            this.ExitingTask = exit;
            this.BeenInsideTask = inside;
            this.BeenOutsideTask = outside;
        }

        public void Update(double latitude, double longitude, string channel, ClientInfo ci)    // TODO: take lat, lon and channel from ci
        {
            // Channel filter ok?
            if (channel == Channel)
            {
                bool wasOutside = (MathHelpers.GetDistance(ci.Variables.LastLatitude, ci.Variables.LastLongitude, Latitude, Longitude) > Radius);
                bool isInside = (MathHelpers.GetDistance(latitude, longitude, Latitude, Longitude) <= Radius);

                if (wasOutside)
                {
                    if (isInside)
                    {
                        // Entering
                        OnEntered(ci);
                    }
                    else
                    {
                        if (DateTime.Now.Subtract(ci.Variables.ExitedAt) > OutsideTimeout)
                        {
                            // Been outside 
                            OnBeenOutside(ci);
                        }
                    }
                }
                else
                {
                    if (isInside)
                    {
                        // Been inside
                        if (DateTime.Now.Subtract(ci.Variables.EnteredAt) > InsideTimeout)
                        {
                            OnBeenInside(ci);
                        }
                    }
                    else
                    {
                        // Exiting
                        OnExited(ci);
                    }
                }

                // Save for next round
                ci.Variables.LastLatitude = latitude;
                ci.Variables.LastLongitude = longitude;
            }
        }

        public virtual void OnEntered(ClientInfo ci)
        {
            ci.Variables.EnteredAt = DateTime.Now;
            if (EnteringTask != null)
            {
                EnteringTask.Do(ci.Latitude, ci.Longitude);
            }
        }

        public virtual void OnBeenOutside(ClientInfo ci)
        {
            ci.Variables.ExitedAt = DateTime.Now;
            if (BeenOutsideTask != null)
            {
                BeenOutsideTask.Do(ci.Latitude, ci.Longitude);
            }
        }

        public virtual void OnBeenInside(ClientInfo ci)
        {
            ci.Variables.EnteredAt = DateTime.Now;
            if (BeenInsideTask != null)
            {
                BeenInsideTask.Do(ci.Latitude, ci.Longitude);
            }
        }

        public virtual void OnExited(ClientInfo ci)
        {
            ci.Variables.ExitedAt = DateTime.Now;
            if (ExitingTask != null)
            {
                ExitingTask.Do(ci.Latitude, ci.Longitude);
            }
        }
    }

    public class RuleCollection : List<Rule>
    {
        public static RuleCollection Load(string filename)
        {
            RuleCollection node;
            XmlSerializer s = new XmlSerializer(typeof(RuleCollection));
            TextReader tr = new StreamReader(filename);
            node = (RuleCollection)s.Deserialize(tr);
            tr.Close();
            return node;
        }

        public void Save(string filename)
        {
            XmlSerializer s = new XmlSerializer(typeof(RuleCollection));
            TextWriter w = new StreamWriter(filename);
            s.Serialize(w, this);
            w.Close();
        }
    }

    public class RuleVariables
    {
        public double LastLatitude = 0;
        public double LastLongitude = 0;
        public DateTime EnteredAt = DateTime.MaxValue;
        public DateTime ExitedAt = DateTime.MaxValue;
    }
}
