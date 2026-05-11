<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" EnableViewState="False" %>

<%@ Register Assembly="System.Web.DataVisualization, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI.DataVisualization.Charting" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server" enableviewstate="False">
    <title>Skreeky Analytics</title>
    <script src="http://maps.google.com/maps?file=api&amp;v=2&amp;sensor=false&amp;key=ABQIAAAAr2AlfnvacE3qhq83mnO6EBQUI0Mk4Xx68j5SWL3fzY58eVOoMRTeZEc9Ad5-UvlKVW-py1bFOnrPjA" type="text/javascript"></script> 
</head>
<body onunload="GUnload()">
    <form id="form1" runat="server" enableviewstate="False">
    <div>
        <asp:Chart runat="server" ID="chart1" Width="590px">
            <Titles>
                <asp:Title Name="Title1" Text="Uploads per day">
                </asp:Title>
            </Titles>
            <Series>
                <asp:Series Name="Series1">
                </asp:Series>
            </Series>
            <ChartAreas>
                <asp:ChartArea Name="ChartArea1">
                </asp:ChartArea>
            </ChartAreas>
        </asp:Chart>
        <br />
    </div>
    <div>
        <div style="width:280px;float:left">         
            <asp:Chart ID="chart2" runat="server" Width="280px">
                <Titles>
                    <asp:Title Name="Title1" Text="Platforms">
                    </asp:Title>
                </Titles>
                <Series>
                    <asp:Series Name="Series1">
                    </asp:Series>
                </Series>
                <ChartAreas>
                    <asp:ChartArea Name="ChartArea1">
                    </asp:ChartArea>
                </ChartAreas>
            </asp:Chart>
        </div>
        <div style="width:280px;float:left">
            <asp:Chart ID="chart3" runat="server">
                <Titles>
                    <asp:Title Name="Title1" Text="Unique clients">
                    </asp:Title>
                </Titles>
                <Series>
                    <asp:Series Name="Series1">
                    </asp:Series>
                </Series>
                <ChartAreas>
                    <asp:ChartArea Name="ChartArea1">
                    </asp:ChartArea>
                </ChartAreas>
            </asp:Chart>
        </div>
    </div>
    <div style="clear:both;"></div>
    <div>
        <asp:Chart ID="chart4" runat="server" Width="590px">
            <Legends>
                <asp:Legend Name="Legend1">
                </asp:Legend>
            </Legends>
            <Titles>
                <asp:Title Name="Title1" Text="Connections">
                </asp:Title>
            </Titles>
            <Series>
                <asp:Series Name="Max" Legend="Legend1">
                </asp:Series>
                <asp:Series ChartArea="ChartArea1" Name="Average" Legend="Legend1">
                </asp:Series>
            </Series>
            <ChartAreas>
                <asp:ChartArea Name="ChartArea1">
                </asp:ChartArea>
            </ChartAreas>
        </asp:Chart>
    </div>
    <div>
        <asp:GridView ID="GridViewChannels" runat="server" Visible=false>
        </asp:GridView>
            <asp:Chart ID="chartChannels" runat="server" Width="590px">
                <Titles>
                    <asp:Title Name="Title1" Text="Channels">
                    </asp:Title>
                </Titles>
                <Series>
                    <asp:Series Name="Series1" IsValueShownAsLabel="True" ChartType="Bar">
                    </asp:Series>
                </Series>
                <ChartAreas>
                    <asp:ChartArea Name="ChartArea1">
                        <AxisX Interval="1">
                            <MajorGrid Enabled="False" />
                        </AxisX>
                    </asp:ChartArea>
                </ChartAreas>
            </asp:Chart>
    </div>
    <div>
        <asp:Chart ID="chartLanguages" runat="server" Width="590px">
            <Titles>
                <asp:Title Name="Title1" Text="Languages">
                </asp:Title>
            </Titles>
            <Series>
                <asp:Series Name="Series1" XValueMember="Language" 
                    YValueMembers="Count">
                </asp:Series>
            </Series>
            <ChartAreas>
                <asp:ChartArea Name="ChartArea1">
                        <AxisY IsLogarithmic="True">
                        </AxisY>
                        <AxisX Interval="1"></AxisX>
                </asp:ChartArea>
            </ChartAreas>
        </asp:Chart>
    </div>
    <div>
        <asp:Chart ID="chart24Hours" runat="server" Width="590px">
            <Legends>
                <asp:Legend Name="Legend1">
                </asp:Legend>
            </Legends>
            <Titles>
                <asp:Title Name="Title1" Text="Average users per hour of day">
                </asp:Title>
            </Titles>
            <Series>
                <asp:Series Name="Average" ChartType="Line" XValueMember="Hour" 
                    YValueMembers="Count1" BorderWidth="2" IsValueShownAsLabel="False" 
                    MarkerColor="Blue" MarkerSize="10" MarkerStyle="Diamond" Legend="Legend1">
                </asp:Series>
                <asp:Series Name="Last 24h" ChartType="Line" XValueMember="Hour" 
                    YValueMembers="Count2" BorderWidth="2" IsValueShownAsLabel="False" 
                    MarkerColor="Orange" MarkerSize="10" MarkerStyle="Diamond" Legend="Legend1">
                </asp:Series>
            </Series>
            <ChartAreas>
                <asp:ChartArea Name="ChartArea1">
                    <AxisX Interval="1"></AxisX>
                </asp:ChartArea>
            </ChartAreas>
        </asp:Chart>
    </div>
    <div>
        <asp:Chart ID="chart24Messages" runat="server" Width="590px">
            <Legends>
                <asp:Legend Name="Legend1">
                </asp:Legend>
            </Legends>
            <Titles>
                <asp:Title Name="Title1" Text="Average messages per hour of day">
                </asp:Title>
            </Titles>
            <Series>
                <asp:Series Name="Average" ChartType="Line" XValueMember="Hour" 
                    YValueMembers="Count1" BorderWidth="2" IsValueShownAsLabel="False" 
                    MarkerColor="Blue" MarkerSize="10" MarkerStyle="Diamond" Legend="Legend1">
                </asp:Series>
                <asp:Series Name="Last 24h" ChartType="Line" XValueMember="Hour" 
                    YValueMembers="Count2" BorderWidth="2" IsValueShownAsLabel="False" 
                    MarkerColor="Orange" MarkerSize="10" MarkerStyle="Diamond" Legend="Legend1">
                </asp:Series>
            </Series>
            <ChartAreas>
                <asp:ChartArea Name="ChartArea1">
                    <AxisX Interval="1"></AxisX>
                </asp:ChartArea>
            </ChartAreas>
        </asp:Chart>
    </div>
    <div>
        <noscript><b>JavaScript must be enabled in order for you to use Google Maps.</b> 
          However, it seems JavaScript is either disabled or not supported by your browser. 
          To view Google Maps, enable JavaScript by changing your browser options, and then 
          try again.
        </noscript>
        <div id="map" style="width: 590px; height: 400px"></div>
        <asp:Label ID="LabelScript" runat="server"></asp:Label>
    </div>
    </form>
</body>
</html>
