using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;

public partial class _Default : System.Web.UI.Page 
{
    //private int chart = 0;
    private DateTime start;
    private DateTime stop;

    protected void Page_Load(object sender, EventArgs e)
    {
        stop = DateTime.UtcNow;
        start = stop - TimeSpan.FromDays(4);
        if (Request["start"] != null)
        {
            start = DateTime.Parse(Request["start"]);
            if(Request["stop"] != null)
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
        CreateCharts();
        //DateTime now = DateTime.Now;
        CreateMap();
        //Response.Write(DateTime.Now.Subtract(now).TotalMilliseconds);
        CreateLists();
    }

    private void CreateLists()
    {
        //chart = int.Parse(Request["chart"]);
        using (DataClassesSkreekyDataContext context = new DataClassesSkreekyDataContext())
        {
            var channels = from c in context.Clients
                           where c.Timestamp > start && c.Timestamp < stop
                           group c by c.ChannelFilter into g
                           orderby g.Count() descending
                           select new { Channel = g.Key, Count = g.Count() };
            var top15 = channels.Take(15);
            GridViewChannels.DataSource = top15;
            GridViewChannels.DataBind();
            chartChannels.Series["Series1"].XValueMember = "Channel";
            chartChannels.Series["Series1"].YValueMembers = "Count";
            //chartChannels.Series["Series1"].ChartType = System.Web.UI.DataVisualization.Charting.SeriesChartType.Pie;
            chartChannels.DataSource = top15;
            chartChannels.DataBind();

            var languages = from c in context.Clients
                            where ((c.Timestamp > start) && (c.Timestamp < stop) && (c.ChannelFilter.Contains("-")))
                            group c by c.ChannelFilter.Substring(c.ChannelFilter.LastIndexOf("-") + 1) into g
                            orderby g.Count() descending
                            select new { Language = g.Key, Count = g.Count() };
            chartLanguages.DataSource = languages.Take(10);
            chartLanguages.DataBind();

            var graphAll = from c in context.Connections
                           where c.Timestamp > start && c.Timestamp < stop
                           group c by c.Timestamp.Hour into g
                           orderby g.Key
                           select new { Hour = (int)g.Key, Average = g.Average(p => p.ConnectionCount) };
            var graphLast24 = from c in context.Connections
                              where c.Timestamp > stop.Subtract(TimeSpan.FromDays(1)) && c.Timestamp < stop
                              group c by c.Timestamp.Hour into g
                              orderby g.Key
                              select new { Hour = (int)g.Key, Average = g.Average(p => p.ConnectionCount) };
            var graph = from c1 in graphAll
                        join c2 in graphLast24 on c1.Hour equals c2.Hour
                        orderby c1.Hour
                        select new { Hour = c1.Hour, Count1 = c1.Average, Count2 = c2.Average };
            chart24Hours.DataSource = graph;
            chart24Hours.DataBind();

            var graph2All = from c in context.FileUploads
                            where c.Timestamp > start && c.Timestamp < stop
                            group c by c.Timestamp.Hour into g
                            orderby g.Key
                            select new { Hour = (int)g.Key, Count = Math.Round(g.Count() / (stop - start).TotalDays, MidpointRounding.AwayFromZero) };
            var graph2Last24 = from c in context.FileUploads
                               where c.Timestamp > stop.Subtract(TimeSpan.FromDays(1)) && c.Timestamp < stop
                               group c by c.Timestamp.Hour into g
                               orderby g.Key
                               select new { Hour = (int)g.Key, Count = g.Count() };
            var graph2 = from c1 in graph2All
                         join c2 in graph2Last24 on c1.Hour equals c2.Hour
                         orderby c1.Hour
                         select new { Hour = c1.Hour, Count1 = c1.Count, Count2 = c2.Count };
            chart24Messages.DataSource = graph2;
            chart24Messages.DataBind();
        }
    }

    private void CreateCharts()
    {
        //chart = int.Parse(Request["chart"]);
        using(DataClassesSkreekyDataContext context = new DataClassesSkreekyDataContext())
        {
            var uploads = from upload in context.FileUploads
                          let day = upload.Timestamp.Date
                          group upload by day into g
                          //where (uploadsPerDay.Timestamp - stop) < TimeSpan.FromDays(14)
                          //where uploadsPerDay.Key > (stop.DayOfYear - 14)
                          //select new { Day = uploadsPerDay.Key, uploadsPerDay.Count };
                          where g.Key > start && g.Key < stop
                          select new { Day = g.Key, Count = g.Count() };
            chart1.Series["Series1"].XValueMember = "Day";
            chart1.Series["Series1"].YValueMembers = "Count";
            //chart1.Series["Series1"].ChartType = (System.Web.UI.DataVisualization.Charting.SeriesChartType)chart++;
            //chart1.Series["Series1"].ChartType = System.Web.UI.DataVisualization.Charting.SeriesChartType.RangeColumn;
            chart1.DataSource = uploads;
            chart1.DataBind();

            var clients = from c in context.Clients
                          where c.Platform == "WinMo" || c.Platform == "Android" || c.Platform == "iPhone" &&
                                c.Timestamp > start && c.Timestamp < stop
                          group c by c.Platform into g
                          select new { Platform = g.Key, Count = g.Count() };
            chart2.Series["Series1"].XValueMember = "Platform";
            chart2.Series["Series1"].YValueMembers = "Count";
            chart2.Series["Series1"].ChartType = System.Web.UI.DataVisualization.Charting.SeriesChartType.Pie;
            chart2.DataSource = clients;
            chart2.DataBind();

            ////var devices = from c in context.Clients
            ////              where c.Timestamp > start && c.Timestamp <= stop
            ////              group c by c.DeviceID into g1
            ////              select new { DeviceID = g1.Key, 
            //var uniqueUsers1 = from c in context.Clients
            //                  where c.Timestamp > start && c.Timestamp <= stop
            //                  group c by c.Timestamp.Date into g1
            //                  //select new { Date = g1.Key, Count = g1.Count() };
            //                  select new { Date = g1.Key, Groups = from o in g1 group o by o.DeviceID into g select g.Count() };
            //                  //select new 
            //                  //{
            //                  //    Date = g1.Key,
            //                  //    Devices = from o in g1
            //                  //              group o by o.DeviceID into g2
            //                  //              select new { Count = g2.Count() }
            //                  //};
            //int c2 = uniqueUsers1.Count();
            //Response.Write(c2.ToString());
            //foreach (var aa in uniqueUsers1)
            //{
            //    Response.Write("</br>" + aa.Groups.First());
            //}
            //var uniqueUsers = from u in uniqueUsers1
            //                  select new { Date = u.Date, Count = u.Groups.Count() };

            /*
            SELECT     DATEPART(dayofyear, Timestamp) AS Expr1, DeviceID
            FROM         dbo.Clients
            GROUP BY DATEPART(dayofyear, Timestamp), DeviceID
            */
            var devices = (from d in context.Clients
                           where d.Timestamp > start && d.Timestamp < stop
                           //group d by d.Timestamp.Date into g
                           select new { d.Timestamp.Date, d.DeviceID }).Distinct();
            //Response.Write(devices.Count() + "</br>");
            var devices2 = from d2 in devices
                           group d2 by d2.Date into g2
                           select new { Date = g2.Key, Count = g2.Count() };
            //Response.Write(devices2.Count());
            chart3.Series["Series1"].XValueMember = "Date";
            chart3.Series["Series1"].YValueMembers = "Count";
            //chart3.Series["Series1"].ChartType = System.Web.UI.DataVisualization.Charting.SeriesChartType.Pie;
            chart3.DataSource = devices2;
            chart3.DataBind();

            var connections = from c in context.Connections
                              where c.Timestamp > start && c.Timestamp < stop
                              group c by c.Timestamp.Date into g
                              select new { Date = g.Key, Max = g.Max(p => p.ConnectionCount), Average = g.Average(p => p.ConnectionCount) };
            chart4.Series["Max"].XValueMember = "Date";
            chart4.Series["Max"].YValueMembers = "Max";
            chart4.Series["Average"].XValueMember = "Date";
            chart4.Series["Average"].YValueMembers = "Average";
            //chart4.Series["Series1"].ChartType = System.Web.UI.DataVisualization.Charting.SeriesChartType.StackedColumn;
            chart4.DataSource = connections;
            chart4.DataBind();
        }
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
