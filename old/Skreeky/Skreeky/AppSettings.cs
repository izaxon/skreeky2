using System;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.IO.IsolatedStorage;
using System.Diagnostics;
using System.Collections.Generic;
using System.ComponentModel;
using SkreekyLib;

namespace Skreeky
{
    /// <summary>
    /// http://msdn.microsoft.com/en-us/library/ff769510(v=VS.92).aspx
    /// </summary>
    public class AppSettings : INotifyPropertyChanged
    {
        private IsolatedStorageSettings isolatedStore;

        /// <summary>
        /// Constructor that gets the application settings.
        /// </summary>
        public AppSettings()
        {
            try
            {
                // Get the settings for this application.
                isolatedStore = IsolatedStorageSettings.ApplicationSettings;

            }
            catch (Exception e)
            {
                Debug.WriteLine("Exception while using IsolatedStorageSettings: " + e.ToString());
            }
        }

        private bool AddOrUpdateValue(string Key, Object value)
        {
            bool valueChanged = false;

            try
            {
                // if new value is different, set the new value.
                if (isolatedStore[Key] != value)
                {
                    isolatedStore[Key] = value;
                    valueChanged = true;
                }
            }
            catch (KeyNotFoundException)
            {
                isolatedStore.Add(Key, value);
                valueChanged = true;
            }
            catch (ArgumentException)
            {
                isolatedStore.Add(Key, value);
                valueChanged = true;
            }
            catch (Exception e)
            {
                Debug.WriteLine("Exception while using IsolatedStorageSettings: " + e.ToString());
            }

            return valueChanged;
        }

        /// <summary>
        /// Get the current value of the setting, or if it is not found, set the 
        /// setting to the default setting.
        /// </summary>
        /// <typeparam name="valueType"></typeparam>
        /// <param name="Key"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        private valueType GetValueOrDefault<valueType>(string Key, valueType defaultValue)
        {
            valueType value;

            try
            {
                value = (valueType)isolatedStore[Key];
            }
            catch (KeyNotFoundException)
            {
                value = defaultValue;
            }
            catch (ArgumentException)
            {
                value = defaultValue;
            }

            return value;
        }

        /// <summary>
        /// Save the settings.
        /// </summary>
        public void Save()
        {
            isolatedStore.Save();
        }

        /// <summary>
        /// Property to get and set a if the application should run when the screen is locked.
        /// </summary>
        public bool RunWhenScreenLocked
        {
            get
            {
                return GetValueOrDefault<bool>("RunWhenScreenLocked", false);
            }
            set
            {
                AddOrUpdateValue("RunWhenScreenLocked", value);
                Save();
            }
        }

        public string Channel
        {
            get
            {
                if (App.IsTrial)
                {
                    return "ALL";
                }
                return GetValueOrDefault<string>("Channel", "ALL");
            }
            set
            {
                AddOrUpdateValue("Channel", value);
                Save();
            }
        }

        public bool LanguageFilter
        {
            get
            {
                if (App.IsTrial)
                {
                    return false;
                }
                return GetValueOrDefault<bool>("LanguageFilter", false);
            }
            set
            {
                AddOrUpdateValue("LanguageFilter", value);
                Save();
            }
        }

        public int Range
        {
            get
            {
                if (App.IsTrial)
                {
                    return 100;
                }
                return GetValueOrDefault<int>("Range", 100);
            }
            set
            {
                AddOrUpdateValue("Range", value);
                Save();
                NotifyPropertyChanged("RangeText");
            }
        }

        public string RangeText
        {
            get
            {
                return SkreekyClient.GetRangeText(Range);
            }
        }

        public bool LocationAllowed
        {
            get
            {
                return GetValueOrDefault<bool>("LocationAllowed", true);
            }
            set
            {
                AddOrUpdateValue("LocationAllowed", value);
                Save();
            }
        }

        /// <summary>
        /// Property to get and set a if the application lock screen question has been asked.
        /// </summary>
        public bool LockScreenQuestionAsked
        {
            get
            {
                return GetValueOrDefault<bool>("LockScreenQuestionAsked", false);
            }
            set
            {
                AddOrUpdateValue("LockScreenQuestionAsked", value);
                Save();
            }
        }

        /// <summary>
        /// Media element volume in this app.
        /// </summary>
        public double Volume
        {
            get
            {
                return GetValueOrDefault<double>("Volume", 0.7);
            }
            set
            {
                AddOrUpdateValue("Volume", value);
                Save();
            }
        }

        #region INotifyPropertyChanged Members

        public event PropertyChangedEventHandler PropertyChanged;

        #endregion

        private void NotifyPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
