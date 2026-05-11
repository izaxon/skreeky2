<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Map.aspx.cs" Inherits="Map" %>

<%@ Register Assembly="System.Web.DataVisualization, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI.DataVisualization.Charting" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Skreeky Map</title>
    <script src="http://maps.google.com/maps?file=api&amp;v=2&amp;sensor=false&amp;key=ABQIAAAAr2AlfnvacE3qhq83mnO6EBQUI0Mk4Xx68j5SWL3fzY58eVOoMRTeZEc9Ad5-UvlKVW-py1bFOnrPjA" type="text/javascript"></script> 
</head>
<body onunload="GUnload()">
    <form id="form1" runat="server">
    <div>
        <noscript><b>JavaScript must be enabled in order for you to use Google Maps.</b> 
          However, it seems JavaScript is either disabled or not supported by your browser. 
          To view Google Maps, enable JavaScript by changing your browser options, and then 
          try again.
        </noscript>
        <div id="map" style="width: 640px; height: 480px"></div>
        <asp:Label ID="LabelScript" runat="server"></asp:Label>
    </div>
    </form>
</body>
</html>
