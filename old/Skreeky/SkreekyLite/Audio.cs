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
using System.Runtime.InteropServices;
using System.IO;

namespace SkreekyLite
{
    public class Audio
    {
        public enum WaveFormats
        {
            Pcm = 1,
            Float = 3
        }

        [StructLayout(LayoutKind.Sequential)]
        public class WaveFormat
        {
            public short wFormatTag;
            public short nChannels;
            public int nSamplesPerSec;
            public int nAvgBytesPerSec;
            public short nBlockAlign;
            public short wBitsPerSample;
            public short cbSize;

            public WaveFormat(int rate, int bits, int channels)
            {
                wFormatTag = (short)WaveFormats.Pcm;
                nChannels = (short)channels;
                nSamplesPerSec = rate;
                wBitsPerSample = (short)bits;
                cbSize = 0;

                nBlockAlign = (short)(channels * (bits / 8));
                nAvgBytesPerSec = nSamplesPerSec * nBlockAlign;
            }
        }

        public class WaveStream     // TODO: rename to WaveFile?/WaveHelper?
        {
            // TODO: move to wave out stream implementation?
            public static byte[] CreateWAVFileHeader(WaveFormat format, int length)
            {
                MemoryStream temp = new MemoryStream();
                BinaryWriter bw = new BinaryWriter(temp);

                // Write header
                WriteChars(bw, "RIFF");
                bw.Write(length - 8 + 36);
                WriteChars(bw, "WAVEfmt ");
                bw.Write((int)16);

                //m_wfmt.Write(bw);
                bw.Write((Int16)format.wFormatTag);
                bw.Write((Int16)format.nChannels);
                bw.Write((Int32)format.nSamplesPerSec);
                bw.Write((Int32)format.nAvgBytesPerSec);
                bw.Write((Int16)format.nBlockAlign);
                bw.Write((Int16)format.wBitsPerSample);

                WriteChars(bw, "data");
                bw.Write(length);

                bw.Close();
                return temp.ToArray();
            }

            private static void WriteChars(BinaryWriter wrtr, string text)
            {
                for (int i = 0; i < text.Length; i++)
                {
                    char c = (char)text[i];
                    wrtr.Write(c);
                }
            }
        }
    }
}
