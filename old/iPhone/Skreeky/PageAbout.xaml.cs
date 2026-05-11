using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using Microsoft.Phone.Controls;
using Microsoft.Phone.Tasks;

namespace Skreeky
{
    public partial class PageAbout : PhoneApplicationPage
    {
        public PageAbout()
        {
            InitializeComponent();
        }

        private void buttonNews_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Uri("/PageNews.xaml", UriKind.Relative));
        }

        private void HyperlinkButton_Click(object sender, RoutedEventArgs e)
        {
            WebBrowserTask task = new WebBrowserTask();
            task.Uri = new Uri("http://skreeky.com/privacy.html");
            task.Show();
        }
    }
}