using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WMPLib;

namespace Tetris
{
    public static class MusicManager
    {
        private static WindowsMediaPlayer player = new WindowsMediaPlayer();

        public static bool IsPlaying => player.playState == WMPPlayState.wmppsPlaying;
        public static bool IsMuted
        {
            get => player.settings.mute;
            set => player.settings.mute = value;
        }
        public static int Volume
        {
            get => player.settings.volume; // 0-100
            set => player.settings.volume = Math.Max(0, Math.Min(100, value));
        }

        public static void Init(string url)
        {
            player.URL = url;
            player.settings.setMode("loop", true); // phát lặp lại
        }

        public static void Play() => player.controls.play();
        public static void Pause() => player.controls.pause();
        public static void Resume() => player.controls.play();
        public static void Stop() => player.controls.stop();

        public static void Toggle()
        {
            if (IsPlaying) Pause(); else Play();
        }
    }
}
