using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using mshtml;
using System.Runtime.InteropServices;
using System.Threading;

namespace CreateMapVideo
{
    public partial class Form1 : Form
    {
        private DateTime date;
        private const int days = 6;
        private DateTime stopAt = new DateTime(2011, 04, 01);
        private int index;

        public Form1()
        {
            InitializeComponent();
            date = new DateTime(2010, 03, 11);
            webBrowser1.DocumentCompleted += webBrowser1_DocumentCompleted;
            index = 1;
        }

        void webBrowser1_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e)
        {
            //Bitmap bmp = new Bitmap(590, 400);
            //webBrowser1.DrawToBitmap(bmp, new Rectangle(webBrowser1.Location.X, webBrowser1.Location.Y, webBrowser1.Width, webBrowser1.Height));
            //bmp.Save("map" + index++ + ".bmp");
            new Thread(new ThreadStart(() =>
                {
                    Thread.Sleep(5000);
                    date = date.AddDays(1);
                    webBrowser1.Invoke(new Action(() =>
                        {
                            Image img = ControlExtensions.DrawToImage(webBrowser1);
                            img.Save("6_map" + index++ + ".bmp");
                            Navigate();
                        }));
                })).Start();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Navigate();
        }

        private void Navigate()
        {
            if (date > stopAt) Close();
            else
            {
                string url = "http://localhost:61669/SkreekyAnalytics/Map.aspx?start=" + date.ToString("yyyy-MM-dd") + "&days=" + days;
                webBrowser1.Navigate(url);
            }
        }
    }


    public static class Utilities { public static Image CaptureScreen() { return CaptureWindow(User32.GetDesktopWindow()); } public static Image CaptureWindow(IntPtr handle) { IntPtr hdcSrc = User32.GetWindowDC(handle); RECT windowRect = new RECT(); User32.GetWindowRect(handle, ref windowRect); int width = windowRect.right - windowRect.left; int height = windowRect.bottom - windowRect.top; IntPtr hdcDest = Gdi32.CreateCompatibleDC(hdcSrc); IntPtr hBitmap = Gdi32.CreateCompatibleBitmap(hdcSrc, width, height); IntPtr hOld = Gdi32.SelectObject(hdcDest, hBitmap); Gdi32.BitBlt(hdcDest, 0, 0, width, height, hdcSrc, 0, 0, 13369376); Gdi32.SelectObject(hdcDest, hOld); Gdi32.DeleteDC(hdcDest); User32.ReleaseDC(handle, hdcSrc); Image image = Image.FromHbitmap(hBitmap); Gdi32.DeleteObject(hBitmap); return image; } }
    public class Gdi32 { [DllImport("gdi32.dll")]    public static extern bool BitBlt(IntPtr hObject, int nXDest, int nYDest, int nWidth, int nHeight, IntPtr hObjectSource, int nXSrc, int nYSrc, int dwRop);    [DllImport("gdi32.dll")] public static extern IntPtr CreateCompatibleBitmap(IntPtr hDC, int nWidth, int nHeight);    [DllImport("gdi32.dll")] public static extern IntPtr CreateCompatibleDC(IntPtr hDC);    [DllImport("gdi32.dll")] public static extern bool DeleteDC(IntPtr hDC);    [DllImport("gdi32.dll")] public static extern bool DeleteObject(IntPtr hObject);    [DllImport("gdi32.dll")] public static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);}
    public static class User32 { [DllImport("user32.dll")]    public static extern IntPtr GetDesktopWindow();    [DllImport("user32.dll")] public static extern IntPtr GetWindowDC(IntPtr hWnd);    [DllImport("user32.dll")] public static extern IntPtr GetWindowRect(IntPtr hWnd, ref RECT rect);    [DllImport("user32.dll")] public static extern IntPtr ReleaseDC(IntPtr hWnd, IntPtr hDC);}
    [StructLayout(LayoutKind.Sequential)]
    public struct RECT { public int left; public int top; public int right; public int bottom;}
    public static class ControlExtensions { public static Image DrawToImage(this Control control) { return Utilities.CaptureWindow(control.Handle); } }
}
