using System;
using System.Collections.Generic;
using System.Text;

namespace Skreeky
{
    public class Compressor
    {
        //private Thread thread = null;
        //public delegate void FinishedDelegate(string filename);
        //public event FinishedDelegate Finished;
        private string lamePath;
        private string ffmpegPath;

        public Compressor(string lamePath, string ffmpegPath)
        {
            this.lamePath = lamePath;
            this.ffmpegPath = ffmpegPath;
        }

        public bool Compress(string inputWavFilename, string outputMp3Filename)
        {
            // TODO: compress WAV file using LAME

            try
            {
                System.Diagnostics.Process p = new System.Diagnostics.Process();
                p.StartInfo.CreateNoWindow = true;
                p.StartInfo.Arguments = "--silent -b 64 \"" + inputWavFilename + "\" \"" + outputMp3Filename + "\"";
                p.StartInfo.FileName = lamePath;
                p.Start();
                p.WaitForExit();    // TODO: add timeout?
                //p.PriorityClass = System.Diagnostics.ProcessPriorityClass.BelowNormal;
            }
            catch
            {
                return false;
            }

            return true;
        }

        public bool CompressFFMPEG(string inputAudioFilename, string outputMp3Filename)
        {
            // TODO: compress WAV/3GP file using FFMPEG (and LAME)
            try
            {
                System.Diagnostics.Process p = new System.Diagnostics.Process();
                p.StartInfo.CreateNoWindow = true;
                p.StartInfo.Arguments = "-i \"" + inputAudioFilename + "\" -ab 640000 -acodec libmp3lame -y \"" + outputMp3Filename + "\"";
                p.StartInfo.FileName = ffmpegPath;
                p.Start();
                p.WaitForExit();
            }
            catch
            {
                return false;
            }

            return true;
        }
    }
}
