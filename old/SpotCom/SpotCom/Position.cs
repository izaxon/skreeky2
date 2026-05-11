using System;
using System.Collections.Generic;
using System.Text;

namespace Skreeky
{
    /// <summary>
    /// Position. Can be different types (LatLong and Meters)
    /// </summary>
    /// <returns></returns>
    public class Position
    {
        public double X;
        public double Y;

        public enum PositionTypeEnum { LatLong, Meters };

        PositionTypeEnum PositionType = PositionTypeEnum.LatLong;

        /// <summary>
        /// 2D position
        /// </summary>
        /// <returns></returns>
        public Position(double x, double y, Position.PositionTypeEnum positionType)
        {
            this.X = x;
            this.Y = y;
            this.PositionType = positionType;

        }

        /// <summary>
        /// Returns true if the position as input argument is within the 
        /// radius of the input radius. Makes sure it is the same position type.
        /// </summary>
        /// <returns></returns>
        public bool WithinRadius(Position pos, double radius)
        {
            if (this.PositionType == pos.PositionType)
            {
                double distance;

                // If it is meters, use a simple formula...
                if (this.PositionType == PositionTypeEnum.Meters)
                {
                    distance = Math.Sqrt((this.Y - pos.Y) * (this.Y - pos.Y) + (this.X - pos.X) * (this.X - pos.X));
                }
                else if (this.PositionType == PositionTypeEnum.LatLong)
                {
                    // If lat/long, use more advanced...
                    distance = GetDistance(this.X, pos.X, this.Y, pos.Y);
                }
                else
                {
                    // TODO: return error if wrong types, but for now return that it did not work
                    return false;
                }

                // Return depending on if the position is in or out
                if (distance < radius)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// http://www.codeproject.com/csharp/distancebetweenlocations.asp
        /// </summary>
        /// <param name="Lat1"></param>
        /// <param name="Long1"></param>
        /// <param name="Lat2"></param>
        /// <param name="Long2"></param>
        /// <returns></returns>
        public static double GetDistance(double Lat1, double Long1, double Lat2, double Long2)
        {
            /*
                The Haversine formula according to Dr. Math.
                http://mathforum.org/library/drmath/view/51879.html
                
                dlon = lon2 - lon1
                dlat = lat2 - lat1
                a = (sin(dlat/2))^2 + cos(lat1) * cos(lat2) * (sin(dlon/2))^2
                c = 2 * atan2(sqrt(a), sqrt(1-a)) 
                d = R * c
                
                Where
                    * dlon is the change in longitude
                    * dlat is the change in latitude
                    * c is the great circle distance in Radians.
                    * R is the radius of a spherical Earth.
                    * The locations of the two points in 
                        spherical coordinates (longitude and 
                        latitude) are lon1,lat1 and lon2, lat2.
            */
            double dDistance = Double.MinValue;
            double dLat1InRad = Lat1 * (Math.PI / 180.0);
            double dLong1InRad = Long1 * (Math.PI / 180.0);
            double dLat2InRad = Lat2 * (Math.PI / 180.0);
            double dLong2InRad = Long2 * (Math.PI / 180.0);

            double dLongitude = dLong2InRad - dLong1InRad;
            double dLatitude = dLat2InRad - dLat1InRad;

            // Intermediate result a.
            double a = Math.Pow(Math.Sin(dLatitude / 2.0), 2.0) +
                       Math.Cos(dLat1InRad) * Math.Cos(dLat2InRad) *
                       Math.Pow(Math.Sin(dLongitude / 2.0), 2.0);

            // Intermediate result c (great circle distance in Radians).
            double c = 2.0 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1.0 - a));

            // Distance.
            // const Double kEarthRadiusMiles = 3956.0;
            const Double kEarthRadiusKms = 6376.5;
            dDistance = kEarthRadiusKms * c;

            return dDistance * 1000.0;    // km => m
        }

        /// <summary>
        /// Converts this instance of position in Latitude/Longitude to
        /// meters (with rought convertion). User has to know what units 
        /// that are used.
        /// </summary>
        /// <returns></returns>
        public Position ConvLatLongToMeter()
        {
            // Check if LatLong type, if so, convert to meter
            if (PositionType == PositionTypeEnum.LatLong)
            {
                Double latitudeFactor = 6325727 - 6434098; // Corresponds to 1deg latitude change. Made this by inserting Lat:12 and 13 in http://rl.se/rt90
                Double longitudeFactor = 1268816 - 1334149; // Corresponds to 1deg latitude change. Made this by inserting Lat:12 and 13 in http://rl.se/rt90

                this.X = Math.Abs(X * latitudeFactor);
                this.Y = Math.Abs(Y * longitudeFactor);
                PositionType = PositionTypeEnum.Meters;
            }
            return this;

        }

    }

}
