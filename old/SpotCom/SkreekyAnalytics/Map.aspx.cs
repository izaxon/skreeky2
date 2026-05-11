using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;

public partial class Map : System.Web.UI.Page
{
    private DateTime start;
    private DateTime stop;

    protected void Page_Load(object sender, EventArgs e)
    {
        stop = DateTime.UtcNow;
        start = stop - TimeSpan.FromDays(4);
        if (Request["start"] != null)
        {
            start = DateTime.Parse(Request["start"]);
            if (Request["stop"] != null)
            {
                stop = DateTime.Parse(Request["stop"]);
            }
            else if (Request["days"] != null)
            {
                stop = start + TimeSpan.FromDays(double.Parse(Request["days"]));
            }
        }
        else if (Request["days"] != null)
        {
            start = stop - TimeSpan.FromDays(double.Parse(Request["days"]));
        }
        CreateMap();
    }

    private void CreateMap()
    {
        {
            using (DataClassesSkreekyDataContext context = new DataClassesSkreekyDataContext())
            {
                var positions = (from data in context.Clients
                                 where data.Timestamp > start && data.Timestamp < stop
                                 select new
                                 {
                                     Latitude = (int)(data.Latitude * 10),// Math.Round(data.Latitude, 1, MidpointRounding.AwayFromZero),
                                     Longitude = (int)(data.Longitude * 10)//Math.Round(data.Longitude, 1, MidpointRounding.AwayFromZero)
                                 }).Distinct();
                StringBuilder text = new StringBuilder();
                text.Append(@"<script type=""text/javascript"">
    if (GBrowserIsCompatible()) { 
      function createMarker(point,html) {
        var marker = new GMarker(point);
        GEvent.addListener(marker, ""click"", function() {
          marker.openInfoWindowHtml(html);
        });
        return marker;
      }
      var map = new GMap2(document.getElementById(""map""));
      map.addControl(new GLargeMapControl());
      map.addControl(new GMapTypeControl());
      map.setCenter(new GLatLng(0.0,0.0),1);
      // Set up three markers with info windows");
                foreach (var x in positions)
                {
                    text.Append(@"
      var point = new GLatLng(" + (x.Latitude / 10.0).ToString().Replace(",", ".") + "," + (x.Longitude / 10.0).ToString().Replace(",", ".") + @");
      var marker = createMarker(point,'<div style=""width:120px"">");
                    text.Append("");
                    text.Append(@"</div>'");
                    text.Append(@");
                ");
                    text.Append(@"map.addOverlay(marker);");
                }

                text.Append(@"// display a warning if the browser was not compatible
            } else {
              alert(""Sorry, the Google Maps API is not compatible with this browser"");
            }
        </script>");
                LabelScript.Text = text.ToString();
            }
        }
    }
}