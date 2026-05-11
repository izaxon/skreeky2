using System;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Runtime.InteropServices;

namespace Skreeky
{
    public class DeviceInfo
    {
        /*
        HRESULT GetDeviceUniqueID(
          LPBYTE pbApplicationData,
          DWORD cbApplictionData,
          DWORD dwDeviceIDVersion,
          LPBYTE pbDeviceIDOutput,
          DWORD* pcbDeviceIDOutput
        );
        */
        [DllImport("coredll.dll")]
        private extern static int GetDeviceUniqueID([In, Out] byte[] appdata,
                                                    int cbApplictionData,
                                                    int dwDeviceIDVersion,
                                                    [In, Out] byte[] deviceIDOuput,
                                                    out uint pcbDeviceIDOutput);

        public static string GetDeviceID(string AppString)
        {
            // Call the GetDeviceUniqueID
            byte[] AppData = new byte[AppString.Length];
            for (int count = 0; count < AppString.Length; count++)
            {
                AppData[count] = (byte)AppString[count];
            }
            int appDataSize = AppData.Length;
            byte[] DeviceOutput = new byte[20];
            uint SizeOut = 20;
            GetDeviceUniqueID(AppData, appDataSize, 1, DeviceOutput, out SizeOut);
            string deviceID = "";
            foreach (byte b in DeviceOutput)
            {
                deviceID += b.ToString("X2");
            }
            return deviceID;
        }
    }
}
