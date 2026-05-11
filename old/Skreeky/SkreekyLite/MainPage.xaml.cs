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
using System.Device.Location;
using Microsoft.Xna.Framework.Audio;
using System.IO;
using SkreekyLib;

// TODO: write member which changes channel and range automatically
// TODO: test app
namespace SkreekyLite
{
    public partial class MainPage : PhoneApplicationPage
    {
        private GeoCoordinateWatcher watcher;
        
        private Microphone mic;
        private MemoryStream audioStream;
        private byte[] audioBuffer;
        private DateTime recordingStartedAt;

        // Constructor
        public MainPage()
        {
            InitializeComponent();
        }

        protected override void OnNavigatedTo(System.Windows.Navigation.NavigationEventArgs e)
        {
            if (watcher == null)
            {
                watcher = new GeoCoordinateWatcher(GeoPositionAccuracy.High); // using high accuracy
                watcher.MovementThreshold = 3; // use MovementThreshold to ignore noise in the signal
                watcher.StatusChanged += new EventHandler<GeoPositionStatusChangedEventArgs>(watcher_StatusChanged);
                watcher.PositionChanged += new EventHandler<GeoPositionChangedEventArgs<GeoCoordinate>>(watcher_PositionChanged);
            }
            watcher.Start();
            
            App.SkreekyClient.PlayAudioFile += sc_PlayAudioFile;
            App.SkreekyClient.Updated += sc_Updated;
            mic = Microphone.Default;
            App.SkreekyClient.Channel = "ALL";// settings.Channel;  // TODO: set channel textblock instead?
            App.SkreekyClient.Range = 100;
            mediaElement1.Volume = 1.0; // settings.Volume;

            App.SkreekyClient.Start();

            base.OnNavigatedTo(e);
        }

        protected override void OnNavigatedFrom(System.Windows.Navigation.NavigationEventArgs e)
        {
            if (watcher != null)
            {
                watcher.Stop();
                watcher = null;
            }

            App.SkreekyClient.Stop();

            mediaElement1.AutoPlay = false; // prevents audio file to be played again

            base.OnNavigatedFrom(e);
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
                        textBlockInfo.Text = "Location services disabled...";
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
                        //AppSettings settings = new AppSettings();
                        //if (settings.RunWhenScreenLocked)
                        //{
                        //    PhoneApplicationService.Current.ApplicationIdleDetectionMode = IdleDetectionMode.Disabled;
                        //}
                        //else
                        //{
                        //    if (!settings.LockScreenQuestionAsked)
                        //    {
                        //        settings.LockScreenQuestionAsked = true;
                        //        if (MessageBox.Show(AppResources.LockedScreenQuestion, "Skreeky", MessageBoxButton.OKCancel) == MessageBoxResult.OK)
                        //        {
                        //            PhoneApplicationService.Current.ApplicationIdleDetectionMode = IdleDetectionMode.Disabled;
                        //        }
                        //    }
                        //}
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
                App.SkreekyClient.UpdatePosition(e.Position.Location.Latitude, e.Position.Location.Longitude);
            }
        }
        #endregion

        private void buttonTalk_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            StartRecording();
        }

        private void buttonTalk_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            StopRecording();
        }

        #region Audio recording
        // TODO: move to lib? (Audio.cs)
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

        // TODO: move to lib (Audio.cs)?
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

                App.SkreekyClient.UploadAudioFile(wavFileData);
                audioStream = null;
            }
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
        
        #endregion

        void sc_Updated()
        {
            Dispatcher.BeginInvoke(() =>
            {
                textBlockPeers.Text = "peers: " + App.SkreekyClient.Peers.ToString();
                //statusTotal.Text = sc.TotalUsers.ToString();
                //statusChannel.Text = sc.Channel;
                buttonTalk.IsEnabled = App.SkreekyClient.CanTalk;
                //textBlockRange.Text = sc.RangeText;
                switch (App.SkreekyClient.State)
                {
                    case SkreekyClient.ClientState.Connected:
                        textBlockInfo.Text = "Connected";
                        //progressBar.Visibility = System.Windows.Visibility.Collapsed;
                        break;
                    case SkreekyClient.ClientState.Connecting:
                        //progressBar.Visibility = System.Windows.Visibility.Visible;
                        textBlockInfo.Text = "Connecting...";
                        break;
                    case SkreekyClient.ClientState.Disconnected:
                        textBlockInfo.Text = "Disconnected";
                        break;
                    case SkreekyClient.ClientState.Uploading:
                        //statusText.Text = "Uploading...";
                        //progressBar.Visibility = System.Windows.Visibility.Visible;
                        break;
                    case SkreekyClient.ClientState.Downloading:
                        //statusText.Text = "Downloading...";
                        //progressBar.Visibility = System.Windows.Visibility.Visible;
                        break;
                }
                //statusMessages.Text = sc.MessagesReceived.ToString();
            }
            );
        }

        private void mediaElement1_MediaOpened(object sender, RoutedEventArgs e)
        {
            App.SkreekyClient.MediaDownloaded();
        }
    }
}