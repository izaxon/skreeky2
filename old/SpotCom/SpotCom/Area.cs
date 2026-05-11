using System;
using System.Collections.Generic;
using System.Text;

namespace Skreeky
{
    interface ISkreekyServerPlugin
    {
        //void GotPosition(PositionInfo newPosition, PositionInfo oldPosition);
    }

    public class MyPlugIn1 : ISkreekyServerPlugin
    {
       // public void GotPosition(SpotComServer.ClientInfo ci, PositionInfo newPosition, PositionInfo oldPosition)
       // {
       // }
    }

    public class MyPlugin2 : ISkreekyServerPlugin
    {
        public readonly List<AreaInfo> Areas = new List<AreaInfo>();

        public ClientAreaInfo.MovementType GetAreaInteraction(SpotComServer.ClientInfo ci, ClientAreaInfo Area)
        {
            // TODO:
            return AreaInfo.MovementType.Unknown;
        }

        //#region ISkreekyServerPlugin Members

        //public void GotPosition(PositionInfo newPosition, PositionInfo oldPosition)
        //{
        //    throw new NotImplementedException();
        //}

        //#endregion
    }

    public class ClientAreaInfo : AreaInfo
    {

        private DateTime enteringTime = new DateTime();

        // TODO: All information for a client should be stored in a DB.
        //  For now, use a hash.
        Dictionary<string, string> openWith = new Dictionary<string, string>();


        // TODO: public ClientAreaInfo() : base(

        public DateTime GetLastVisit(SpotComServer.ClientInfo ci)
        {
            // Info about if this client has been here before. Returns null 
            //  or when this was.
            return DateTime.MinValue;
        }

        public TimeSpan TimeSinceLastVisit(SpotComServer.ClientInfo ci)
        {
            return TimeSpan.MaxValue;
        }

        public int GetNumberOfVisits(SpotComServer.ClientInfo ci)
        {
            return 0;
        }

        public int GetNumberOfVisitsSince(SpotComServer.ClientInfo ci, DateTime since)
        {
            return 0;
        }

        public int GetNumberOfClientInteractions(SpotComServer.ClientInfo ci)
        {
            // Information about how many times the application has 
            //  interacted with the user.
            return 0;
        }

        public int GetNumberOfClientInteractionsSince(SpotComServer.ClientInfo ci, DateTime since)
        {
            // Information about how many times the application has 
            //  interacted with the user
            return 0;
        }

        public void AddIntractionType(string str)
        {
            // There are different ways for an application to interact
            //  with an area. This should be possible to define by the user.
            //  This should be a dynamic enum (if possible??)
        }

        //public int GetNumberOfClientInteractions(SpotComServer.ClientInfo ci/* TODO: , InteractionType interType*/)
        //{
        //    // Information about how many times the application has 
        //    //  interacted with the user. Preferably the interaction type should be used as input
        //    return 0;
        //}

        public MovementType GetMovement(Position newPos, Position oldPos)
        {
            if ( IsInArea(newPos) && IsInArea(oldPos))
            {
                return MovementType.Inside;
            }
            else if ( !IsInArea(newPos) == !IsInArea(oldPos) )
            {
                return MovementType.Outside;
            }
            else if ( !IsInArea(newPos) && IsInArea(oldPos) )
            {
                return MovementType.ExitingArea;
            }
            else if ( IsInArea(newPos) && !IsInArea(oldPos))
            {
                enteringTime = DateTime.Now;
                return MovementType.EnteringArea;
            }
            else
            {
                // TODO: throw exception?
                return MovementType.Unknown;
            }
        }

        public TimeSpan TimeInArea()
        {
            return enteringTime - DateTime.Now;
        }

    }

    public class AreaInfo
    {
        public enum AreaType { Circle, Polygon };
        private Position circleCentre;
        private float circleRadius;
        private List<Position> polygon;
        private static Guid  = Guid NewGuid();

        public enum MovementType
        {
            EnteringArea,
            ExitingArea,
            Outside,
            Inside,
            Unknown
        };

        protected AreaType areaType = AreaType.Circle;
        protected MovementType movement = MovementType.Unknown;

        public AreaInfo()
        {
            AreaID = NewGuid(); 
        }

        public AreaID()
        { 
            return areaID;
        }

        public AreaInfo(List<Position> polygonList)
        {
            // TODO: Check that it is possible to make a polygon out of it...
            areaType = AreaType.Polygon;
            polygon = polygonList;
        }

        public AreaInfo(Position circleCenter, float circleRadius)
        {
            areaType = AreaType.Circle;
            this.circleCentre = circleCenter;
            this.circleRadius = circleRadius;
        }

        private bool IsPointInPolygon(Position testPosition)
        {
            // TODO: find algorithm on the internet (I have done this before...geofences)
            //int i, j, c = 0;
            //for (i = 0, j = nvert-1; i < nvert; j = i++) {
            //    if ( ((verty[i]>testy) != (verty[j]>testy)) &&
            //        (testx < (vertx[j]-vertx[i]) * (testy-verty[i]) / (verty[j]-verty[i]) + vertx[i]) )
            //        c = !c;
            return false;
        }

        private bool IsPointInCircle(Position pos)
        {
            // This requires that pos and circleCentre is in the same format as 
            //   circleRadius (that is == meters)
            double distance = Math.Sqrt((circleCentre.Y - pos.Y) * (circleCentre.Y - pos.Y) +
                (circleCentre.X - pos.X) * (circleCentre.X - pos.X));

            if (distance > circleRadius)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        protected bool IsInArea(Position pos)
        {
            if (areaType.Equals(AreaType.Circle))
            {
                return IsPointInCircle(pos);
            }
            else if (areaType.Equals(AreaType.Polygon))
            {
                return IsPointInPolygon(pos);
            }
            else
            {
                throw new Exception("Unknown area type");
            }
        }
    }

    public class Position
    {
        public double X;
        public double Y;

        public Position(double x, double y)
        {
            this.X = x;
            this.Y = y;
        }
    }
}
