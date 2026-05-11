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
    public partial class Page1 : PhoneApplicationPage
    {
        public Page1()
        {
            InitializeComponent();
        }

        private void checkBoxLanguageFilter_Checked(object sender, RoutedEventArgs e)
        {
            if (App.IsTrial && checkBoxLanguageFilter.IsChecked.GetValueOrDefault(false))
            {
                if (MessageBox.Show("Language filter cannot be used in trial mode. Purchase Skreeky now?", "Skreeky", MessageBoxButton.OKCancel) == MessageBoxResult.OK)
                {
                    MarketplaceDetailTask task = new MarketplaceDetailTask();
                    task.Show();
                }
                checkBoxLanguageFilter.IsChecked = false;
            }
        }

        private void sliderRange_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (App.IsTrial && e.NewValue != 100.0 &&
                sliderRange.Value != sliderRange.Maximum)
            {
                if (MessageBox.Show("Range cannot be less than infinity in trial mode. Purchase Skreeky now?", "Skreeky", MessageBoxButton.OKCancel) == MessageBoxResult.OK)
                {
                    MarketplaceDetailTask task = new MarketplaceDetailTask();
                    task.Show();
                }
                sliderRange.Value = sliderRange.Maximum;
            }
        }
    }
}