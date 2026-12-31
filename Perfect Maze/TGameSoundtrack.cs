using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Perfect_maze
{
    public class TGameSoundtrack : IDisposable
    {
        private AudioFileReader FileReader;
        private WaveOutEvent Waveout;
        private TLoopStream LoopStream;
        private bool disposed = false;
        private float volume = 0.5f;
        private string currentFilePath = string.Empty;

        public float Volume
        {
            get => volume;
            set
            {
                volume = Math.Min(1f, Math.Max(0f, value));
                if (Waveout != null)
                    Waveout.Volume = volume;
            }
        }
        public void Play(string filePath)
        {
            if (Waveout != null &&
                Waveout.PlaybackState == PlaybackState.Playing && currentFilePath == filePath)
                return;
            Stop();
            currentFilePath = filePath;
            FileReader = new AudioFileReader(filePath);
            LoopStream = new TLoopStream(FileReader);
            Waveout = new WaveOutEvent();
            Waveout.Init(LoopStream);
            Waveout.Volume = Math.Min(1f, Math.Max(0f, volume));
            Waveout.Play();
        }
        public void Stop()
        {
            Waveout?.Stop();
            Waveout?.Dispose();
            LoopStream?.Dispose();
            FileReader?.Dispose();
            Waveout = null;
            LoopStream = null;
            FileReader = null;
            currentFilePath = string.Empty;
        }
        public void Pause() => Waveout?.Pause();
        public void Resume() => Waveout?.Play();
        public void Dispose()
        {
            if (!disposed)
            {
                Stop();
                disposed = true;
            }
        }
    }
}
