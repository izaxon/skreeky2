using System;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace Skreeky
{
    public class SystemInfo
    {
        /// <summary>
        /// Gets the current language as a two character string (e.g. "en").
        /// </summary>
        /// <returns>The current language (e.g. "en").</returns>
        public static string GetCurrentLanguage()
        {
            return System.Globalization.CultureInfo.CurrentCulture.Name.Substring(0, 2);
        }
    }
}
