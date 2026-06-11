using NAudio.CoreAudioApi;
using System;

namespace BiliBiliPipTool.Audio
{
    public class AudioController : IDisposable
    {
        private readonly MMDeviceEnumerator _deviceEnumerator;
        private readonly MMDevice _defaultDevice;

        public AudioController()
        {
            _deviceEnumerator = new MMDeviceEnumerator();
            _defaultDevice = _deviceEnumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
        }

        public void MuteSystem()
        {
            if (_defaultDevice != null)
            {
                _defaultDevice.AudioEndpointVolume.Mute = true;
            }
        }

        public void UnmuteSystem()
        {
            if (_defaultDevice != null)
            {
                _defaultDevice.AudioEndpointVolume.Mute = false;
            }
        }

        public bool IsMuted()
        {
            if (_defaultDevice != null)
            {
                return _defaultDevice.AudioEndpointVolume.Mute;
            }
            return false;
        }

        public void Dispose()
        {
            _defaultDevice?.Dispose();
            _deviceEnumerator?.Dispose();
        }
    }
}
