using System;
using System.IO;
using System.Windows.Forms;
using WMPLib;

namespace Tetris
{
    public static class SoundManager
    {
        private static WindowsMediaPlayer movePlayer = new WindowsMediaPlayer();
        private static WindowsMediaPlayer clearPlayer = new WindowsMediaPlayer();
        private static WindowsMediaPlayer tetrisPlayer = new WindowsMediaPlayer();
        private static WindowsMediaPlayer HdropPlayer = new WindowsMediaPlayer();
        private static WindowsMediaPlayer lvup = new WindowsMediaPlayer();
        private static WindowsMediaPlayer Gov = new WindowsMediaPlayer();
        private static WindowsMediaPlayer beat = new WindowsMediaPlayer();

        public static bool IsMuted { get; set; } = false;

        public static void Init()
        {
            try
            {
                string musicPath = Application.StartupPath + "\\Resources\\";

                if (File.Exists(musicPath + "move.mp3"))
                {
                    movePlayer.URL = musicPath + "move.mp3";
                    movePlayer.controls.stop();
                    movePlayer.settings.setMode("loop", false);
                    movePlayer.settings.volume = 100;
                }

                if (File.Exists(musicPath + "clear.mp3"))
                {
                    clearPlayer.URL = musicPath + "clear.mp3";
                    clearPlayer.controls.stop();
                    clearPlayer.settings.setMode("loop", false);
                    clearPlayer.settings.volume = 100;
                }

                if (File.Exists(musicPath + "tetris.mp3"))
                {
                    tetrisPlayer.URL = musicPath + "tetris.mp3";
                    tetrisPlayer.controls.stop();
                    tetrisPlayer.settings.setMode("loop", false);
                    tetrisPlayer.settings.volume = 100;
                }

                if (File.Exists(musicPath + "hdrop.mp3"))
                {
                    HdropPlayer.URL = musicPath + "hdrop.mp3";
                    HdropPlayer.controls.stop();
                    HdropPlayer.settings.setMode("loop", false);
                    HdropPlayer.settings.volume = 100;
                }
                if (File.Exists(musicPath + "levelup.mp3"))
                {
                    lvup.URL = musicPath + "levelup.mp3";
                    lvup.controls.stop();
                    lvup.settings.setMode("loop", false);
                    lvup.settings.volume = 100;
                }
                if (File.Exists(musicPath + "gov.mp3"))
                {
                    Gov.URL = musicPath + "gov.mp3";
                    Gov.controls.stop();
                    Gov.settings.setMode("loop", false);
                    Gov.settings.volume = 100;
                }
                if (File.Exists(musicPath + "beat_record.mp3"))
                {
                    beat.URL = musicPath + "beat_record.mp3";
                    beat.controls.stop();
                    beat.settings.setMode("loop", true);
                    beat.settings.volume = 100;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error load SFX: " + ex.Message);
                return;
            }
        }

        public static void PlayMove()
        {
            movePlayer.controls.stop();
            movePlayer.controls.play();
        }

        public static void PlayClear()
        {
            clearPlayer.controls.stop();
            clearPlayer.controls.play();
        }

        public static void PlayTetris()
        {
            tetrisPlayer.controls.stop();
            tetrisPlayer.controls.play();
        }

        public static void PlayHDrop() 
        {
            HdropPlayer.controls.stop();
            HdropPlayer.controls.play();
        }public static void PlayLvUp()
        {
            lvup.controls.stop();
            lvup.controls.play();
        }
        public static void PlayGov()
        {
            Gov.controls.stop();
            Gov.controls.play();
        }

        public static void StopGov()
        {
            Gov.controls.stop();
        }

        public static void PlayBeat()
        {
            beat.controls.stop();
            beat.controls.play();
        }





        public static void SetMuted(bool muted)
        {
            IsMuted = muted;
            movePlayer.settings.mute = muted;
            clearPlayer.settings.mute = muted;
            tetrisPlayer.settings.mute = muted;
            HdropPlayer.settings.mute = muted;
            lvup.settings.mute = muted;
            Gov.settings.mute = muted;
            beat.settings.mute = muted;
        }
        public static void SetVolume(int volume)
        {
            movePlayer.settings.volume = volume;
            clearPlayer.settings.volume = volume;
            tetrisPlayer.settings.volume = volume;
            HdropPlayer.settings.volume = volume;
            lvup.settings.volume = volume;
            Gov.settings.volume = volume;
            beat.settings.volume = volume;
        }
        public static int GetVolume
        {
             get => movePlayer.settings.volume;
        }
    }
}