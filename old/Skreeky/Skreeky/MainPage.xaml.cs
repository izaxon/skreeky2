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
using System.Diagnostics;
using Microsoft.Xna.Framework.Audio;
using System.IO;
using System.Globalization;
using Microsoft.Phone.Shell;
using Microsoft.Devices.Sensors;
using System.Device.Location;
using Microsoft.Phone.Tasks;
using System.Windows.Media.Imaging;
using Microsoft.Xna.Framework.Media;
using SkreekyLib;
// TODO: handle LaunchingEvents
// Done: prevent app to go to sleep
// TODO: move SkreekyClient to app
// Done: raise volume? Possible?
// TODO: flytta range och language filter till settings?
// TODO: lägg + och - nere i appbar?
// TODO: visa statustexter i grått? Vilken stil? Använd Expression Blend?
// Done: fixa ikon
// TODO: byt till pivot-vy och lägg photo i andra bilden? -eller- få bildanimering att fungera
namespace Skreeky
{
    public partial class MainPage : PhoneApplicationPage
    {
        private readonly SkreekyClient sc;    // TODO: put in App class?
        private Microphone mic;
        private MemoryStream audioStream;
        private byte[] audioBuffer;
        private DateTime recordingStartedAt;
        private readonly string[] CHANNELS = { "ALL", "CH1", "CH2", "CH3", "CH4", "CH5" };
        private int channelIndex = 0;
        private LocalizedStrings strings = new LocalizedStrings();
        private AppSettings settings = new AppSettings();   // TODO: move somewhere else?
        //private static bool lockScreenQuestionAsked = false;
        private GeoCoordinateWatcher watcher;
        private bool ageQuestionAsked;

        // Icon bar button positions
        private const int POS_PLUS = 1;
        private const int POS_MINUS = 0;
        private const int POS_SETTINGS = 2;

        // Menu bar item positions
        //private const int POS_RESET = 0;
        private const int POS_HELP = 1;

        // Constructor
        public MainPage()
        {
            InitializeComponent();
            sc = (SkreekyClient)Resources["sc"];
            sc.PlayAudioFile += sc_PlayAudioFile;
            sc.Updated += sc_Updated;
            sc.ShowPhoto += sc_ShowPhoto;
            sc.GotMessage += sc_GotMessage;
            mic = Microphone.Default;
            sc.Channel = settings.Channel;  // TODO: set channel textblock instead?
            ageQuestionAsked = false;
            mediaElement1.Volume = settings.Volume;
#if SHOW_RANGE_AND_LANGUAGE_FILTER
            checkBoxLanguageFilter.IsChecked = settings.LanguageFilter;
            sliderRange.Value = settings.Range;
#endif
            // TODO: is the method to localize the appbar improved in final release of the WP7 SDK?
            //((ApplicationBarMenuItem)this.ApplicationBar.MenuItems[POS_SETTINGS]).Text = AppResources.MenuItemSettings;
            //((ApplicationBarMenuItem)this.ApplicationBar.MenuItems[POS_RESET]).Text = AppResources.MenuItemReset;
            ((ApplicationBarMenuItem)this.ApplicationBar.MenuItems[POS_HELP]).Text = AppResources.MenuItemHelp;
            ((ApplicationBarIconButton)this.ApplicationBar.Buttons[POS_PLUS]).Text = AppResources.ButtonPlus;
            ((ApplicationBarIconButton)this.ApplicationBar.Buttons[POS_MINUS]).Text = AppResources.ButtonMinus;
            ((ApplicationBarIconButton)this.ApplicationBar.Buttons[POS_SETTINGS]).Text = AppResources.MenuItemSettings;
            
#if TRIAL
            adControl1.ApplicationId = "test_client";
            adControl1.AdUnitId = "Image480_80";
#else
            adControl1.AdUnitId = "77380";
#endif
            if (App.IsTrial)
            {
                adControl1.Visibility = System.Windows.Visibility.Visible;
            }
        }

        void sc_GotMessage(string messageText)
        {
            Dispatcher.BeginInvoke(() =>
                MessageBox.Show(messageText, "Skreeky", MessageBoxButton.OK)
            );
        }

        void sc_ShowPhoto(string url)
        {
            LoadImage(url);
            //Dispatcher.BeginInvoke(() =>
            //    {
            //        BitmapImage image = new BitmapImage(new Uri(url, UriKind.Absolute));
            //        imagePhoto.Source = image;
            //        PhotoStoryboard.Begin();
            //    });
        }

        void sc_Updated()
        {
            Dispatcher.BeginInvoke(() =>
                {
                    statusPeers.Text = sc.Peers.ToString();
                    statusTotal.Text = sc.TotalUsers.ToString();
                    //statusChannel.Text = sc.Channel;
                    buttonTalk.IsEnabled = sc.CanTalk;
                    textBlockRange.Text = sc.RangeText;
                    switch (sc.State)
                    {
                        case SkreekyClient.ClientState.NoNetwork:
                            statusText.Text = "No network";
                            progressBar.Visibility = System.Windows.Visibility.Collapsed;
                            break;
                        case SkreekyClient.ClientState.Connected:
                            statusText.Text = "Connected";
                            progressBar.Visibility = System.Windows.Visibility.Collapsed;
                            //if(!lockScreenQuestionAsked)
                            //{
                            //    lockScreenQuestionAsked = true;
                            //    if (MessageBox.Show(AppResources.LockedScreenQuestion, "Skreeky", MessageBoxButton.OKCancel) == MessageBoxResult.OK)
                            //    {
                            //        PhoneApplicationService.Current.ApplicationIdleDetectionMode = IdleDetectionMode.Disabled;
                            //    }
                            //}
                            break;
                        case SkreekyClient.ClientState.Connecting:
                            progressBar.Visibility = System.Windows.Visibility.Visible;
                            statusText.Text = "Connecting...";
                            break;
                        case SkreekyClient.ClientState.Disconnected:
                            statusText.Text = "Disconnected";
                            break;
                        case SkreekyClient.ClientState.Uploading:
                            //statusText.Text = "Uploading...";
                            progressBar.Visibility = System.Windows.Visibility.Visible;
                            break;
                        case SkreekyClient.ClientState.Downloading:
                            //statusText.Text = "Downloading...";
                            progressBar.Visibility = System.Windows.Visibility.Visible;
                            break;
                    }
                    statusMessages.Text = sc.MessagesReceived.ToString();
                }
            );
        }

        void sc_PlayAudioFile(string url)
        {
            Dispatcher.BeginInvoke(() =>
                {
                    mediaElement1.Volume = 1.0;
                    mediaElement1.AutoPlay = true;
                    mediaElement1.Source = new Uri(url, UriKind.Absolute);
                    //mediaElement1.Play();
                });
        }

        private void buttonTalk_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            StartRecording();
        }

        private void StartRecording()
        {
            audioStream = new MemoryStream();
            mic.Stop();
            mic.BufferDuration = TimeSpan.FromMilliseconds(100);
            audioBuffer = new byte[mic.GetSampleSizeInBytes(mic.BufferDuration)];
            mic.BufferReady += new EventHandler<EventArgs>(mic_BufferReady);
            recordingStartedAt = DateTime.Now;
            mic.Start();
        }

        void mic_BufferReady(object sender, EventArgs e)
        {
            int length = mic.GetData(audioBuffer);
            // TODO: compress audio here (skip samples and go to 8 bit from 16 bit?)
            if (length > 0)
            {
                audioStream.Write(audioBuffer, 0, length);
            }
            if (DateTime.Now.Subtract(recordingStartedAt).TotalSeconds >= 10)
            {
                StopRecording();
            }
        }

        private void buttonTalk_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            StopRecording();
        }

        private void StopRecording()
        {
            if (mic.State == MicrophoneState.Started)
            {
                mic.Stop();
                audioStream.Close();

                // prepend data with header
                // TODO: put merging of WAV header to audio data into Audio class?
                byte[] audioData = audioStream.GetBuffer();
                byte[] wavHeader = Audio.WaveStream.CreateWAVFileHeader(new Audio.WaveFormat(Microphone.Default.SampleRate, 16, 1), audioData.Length);
                byte[] wavFileData = new byte[wavHeader.Length + audioData.Length];
                wavHeader.CopyTo(wavFileData, 0);
                audioData.CopyTo(wavFileData, wavHeader.Length);

                sc.UploadAudioFile(wavFileData);
                audioStream = null;
            }
        }

        private void sliderRange_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            // TODO: replace this with databinding
            sc.Range = (int)e.NewValue;
            UpdateRange();
        }

        private void UpdateRange()
        {
            if (textBlockRange != null)
            {
                textBlockRange.Text = sc.RangeText;
            }
        }

        private void buttonPlus_Click(object sender, RoutedEventArgs e)
        {
            if (App.IsTrial)
            {
                if (MessageBox.Show("Channel cannot be changed in trial mode. Purchase Skreeky now?", "Skreeky", MessageBoxButton.OKCancel) == MessageBoxResult.OK)
                {
                    MarketplaceDetailTask task = new MarketplaceDetailTask();
                    task.Show();
                }
            }
            else
            {
                channelIndex++;
                if (channelIndex >= CHANNELS.Length)
                {
                    channelIndex = 0;
                }
                UpdateChannel();
            }
        }

        private void buttonMinus_Click(object sender, RoutedEventArgs e)
        {
            if (App.IsTrial)
            {
                if (MessageBox.Show("Channel cannot be changed in trial mode. Purchase Skreeky now?", "Skreeky", MessageBoxButton.OKCancel) == MessageBoxResult.OK)
                {
                    MarketplaceDetailTask task = new MarketplaceDetailTask();
                    task.Show();
                }
            }
            else
            {
                channelIndex--;
                if (channelIndex < 0)
                {
                    channelIndex = CHANNELS.Length - 1;
                }
                UpdateChannel();
            }
        }

        private void UpdateChannel()
        {
            //if (checkBoxLanguageFilter.IsChecked.Value)
            if (settings.LanguageFilter)
            {
                string langCode = CultureInfo.CurrentCulture.Name.Substring(0, 2);
                sc.Channel = CHANNELS[channelIndex] + "-" + langCode;
            }
            else
            {
                sc.Channel = CHANNELS[channelIndex];
            }
            textBlockChannel.Text = sc.Channel;
        }


        private void checkBoxLanguageFilter_Checked(object sender, RoutedEventArgs e)
        {
            UpdateChannel();
        }

        private void checkBoxLanguageFilter_Unchecked(object sender, RoutedEventArgs e)
        {
            UpdateChannel();
        }

        private void menuHelp_Click(object sender, EventArgs e)
        {
            WebBrowserTask task = new WebBrowserTask
            {
                Uri = new Uri("http://skreeky.com/support.html")
            };
            task.Show();
            //NavigationService.Navigate(new Uri("/Help.xaml", UriKind.Relative));
        }

        private void menuSettings_Click(object sender, EventArgs e)
        {
            NavigationService.Navigate(new Uri("/Settings.xaml", UriKind.Relative));
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            buttonPlus_Click(sender, new RoutedEventArgs());
        }

        private void buttonMinus2_Click(object sender, EventArgs e)
        {
            buttonMinus_Click(sender, new RoutedEventArgs());
        }

        private void buttonSettings_Click(object sender, EventArgs e)
        {
            NavigationService.Navigate(new Uri("/Settings.xaml", UriKind.Relative));
        }

        private void menuReset_Click(object sender, EventArgs e)
        {
            settings.Range = 100;
            sc.Range = 100;
            channelIndex = 0;
            UpdateChannel();
        }

        protected override void OnNavigatedTo(System.Windows.Navigation.NavigationEventArgs e)
        {
            // Load state
            PhoneApplicationService pas = PhoneApplicationService.Current;
            sc.LoadState(pas.State);
            object value;
            if (pas.State.TryGetValue("ageQuestionAsked", out value))
            {
                ageQuestionAsked = (bool)value;
            }

#if SHOW_RANGE_AND_LANGUAGE_FILTER
            checkBoxLanguageFilter.IsChecked = settings.LanguageFilter;
            sliderRange.Value = settings.Range;
#endif
            sc.Range = settings.Range;
            // Set channelIndex to right value 
            // TODO: find better way
            for (int n = 0; n < CHANNELS.Length; n++)
            {
                if (settings.Channel == CHANNELS[n])
                {
                    channelIndex = n;
                    break;
                }
            }
            sc.Start();

            UpdateChannel();    // TODO: remove, and rely on settings notifications?
            UpdateRange();    // TODO: remove, and rely on settings notifications?

            if (settings.LocationAllowed)
            {
                if (watcher == null)
                {
                    watcher = new GeoCoordinateWatcher(GeoPositionAccuracy.High); // using high accuracy
                    watcher.MovementThreshold = 3; // use MovementThreshold to ignore noise in the signal
                    watcher.StatusChanged += new EventHandler<GeoPositionStatusChangedEventArgs>(watcher_StatusChanged);
                    watcher.PositionChanged += new EventHandler<GeoPositionChangedEventArgs<GeoCoordinate>>(watcher_PositionChanged);
                }
                watcher.Start();
            }

            base.OnNavigatedTo(e);
        }

        protected override void OnNavigatedFrom(System.Windows.Navigation.NavigationEventArgs e)
        {
            // Save state
            PhoneApplicationService pas = PhoneApplicationService.Current;
            sc.SaveState(pas.State);
            pas.State["ageQuestionAsked"] = ageQuestionAsked;

            settings.Channel = CHANNELS[channelIndex];
#if SHOW_RANGE_AND_LANGUAGE_FILTER
            settings.LanguageFilter = checkBoxLanguageFilter.IsChecked.Value;
            settings.Range = sc.Range;
#endif
            // TODO: event not called, how to handle close (SendQuit)? Using ApplicationLifetimeObjects?
            sc.Stop();

            mediaElement1.AutoPlay = false; // prevents audio file to be played again

            if (watcher != null)
            {
                watcher.Stop();
                watcher = null;
            }

            base.OnNavigatedFrom(e);
        }

        private void PhoneApplicationPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (!ageQuestionAsked)
            {
                ageQuestionAsked = true;
                if (MessageBox.Show(AppResources.QuestionAge13, "Skreeky", MessageBoxButton.OKCancel) == MessageBoxResult.Cancel)
                {
                    throw new QuitException();
                }
            }

            if (!MediaPlayer.GameHasControl)
            {
                if (MessageBox.Show(AppResources.QuestionAudio, "Skreeky", MessageBoxButton.OKCancel) == MessageBoxResult.Cancel)
                {
                    throw new QuitException();
                }
                else
                {
                    MediaPlayer.Stop();
                }
            }
        }

        #region Location handler
        private void watcher_StatusChanged(object sender, GeoPositionStatusChangedEventArgs e)
        {
            Deployment.Current.Dispatcher.BeginInvoke(() => LocationStatusChanged(e));
        }

        // Call the custom method from the StatusChanged event handler.
        private void LocationStatusChanged(GeoPositionStatusChangedEventArgs e)
        {
            switch (e.Status)
            {
                case GeoPositionStatus.Disabled:
                    // The Location Service is disabled or unsupported.
                    // Check to see if the user has disabled the Location Service.
                    if (watcher.Permission == GeoPositionPermission.Denied)
                    {
                        // The user has disabled the Location Service on their device.
                        // TODO: StatusTextBlock.Text = "you have disabled the Location Service on your device.";
                    }
                    else
                    {
                        // TODO: StatusTextBlock.Text = "location is not functioning on this device";
                    }
                    break;
                case GeoPositionStatus.Initializing:
                    // The Location Service is initializing.
                    // Disable the Start Location button.
                    //StartLocationButton.IsEnabled = false;
                    break;
                case GeoPositionStatus.NoData:
                    // The Location Service is working, but it cannot get location data.
                    // Alert the user and enable the Stop Location button.
                    //StatusTextBlock.Text = "Location data is not available.";
                    //StopLocationButton.IsEnabled = true;
                    break;
                case GeoPositionStatus.Ready:
                    // The Location Service is working and is receiving location data.
                    // Show the current position and enable the Stop Location button.
                    //StatusTextBlock.Text = "Location data is available.";
                    //StopLocationButton.IsEnabled = true;
                    Dispatcher.BeginInvoke(() =>
                    {
                        AppSettings settings = new AppSettings();
                        if (settings.RunWhenScreenLocked)
                        {
                            PhoneApplicationService.Current.ApplicationIdleDetectionMode = IdleDetectionMode.Disabled;
                        }
                        else
                        {
                            if (!settings.LockScreenQuestionAsked)
                            {
                                settings.LockScreenQuestionAsked = true;
                                if (MessageBox.Show(AppResources.LockedScreenQuestion, "Skreeky", MessageBoxButton.OKCancel) == MessageBoxResult.OK)
                                {
                                    PhoneApplicationService.Current.ApplicationIdleDetectionMode = IdleDetectionMode.Disabled;
                                }
                            }
                        }
                    });
                    break;
            }
        }

        // Call the custom method from the PositionChanged event handler.
        private void watcher_PositionChanged(object sender, GeoPositionChangedEventArgs<GeoCoordinate> e)
        {
            if (!e.Position.Location.IsUnknown)
            {
                Deployment.Current.Dispatcher.BeginInvoke(() => LocationChanged(e));
            }
        }

        private void LocationChanged(GeoPositionChangedEventArgs<GeoCoordinate> e)
        {
            if (!e.Position.Location.IsUnknown)
            {
                sc.UpdatePosition(e.Position.Location.Latitude, e.Position.Location.Longitude);
            }
        }
        #endregion

        private void mediaElement1_MediaOpened(object sender, RoutedEventArgs e)
        {
            sc.MediaDownloaded();
        }

        private void imagePhoto_Click(object sender, RoutedEventArgs e)
        {
            PhotoStoryboardReverse.Begin();
        }

        private void LoadImage(string url)
        {
            try
            {
                WebClient imageLoader = new WebClient();
                imageLoader.OpenReadCompleted += new OpenReadCompletedEventHandler((sender, e) =>
                {
                    try
                    {
                        BitmapImage bitmap = new BitmapImage();
                        bitmap.SetSource(e.Result);
                        imagePhoto.Source = bitmap;
                        PhotoStoryboard.Begin();
                        sc.MediaDownloaded();
                    }
                    catch
                    {
                        sc.MediaDownloaded();
                    }
                });
                imageLoader.OpenReadAsync(new Uri(url, UriKind.Absolute));
            }
            catch
            {
                sc.MediaDownloaded();
            }
        }

        private void menuAbout_Click(object sender, EventArgs e)
        {
            NavigationService.Navigate(new Uri("/PageAbout.xaml", UriKind.Relative));
        }

        private void menuNews_Click(object sender, EventArgs e)
        {
            NavigationService.Navigate(new Uri("/PageNews.xaml", UriKind.Relative));
        }
    }
}
