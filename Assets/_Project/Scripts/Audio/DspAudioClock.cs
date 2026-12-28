using UnityEngine;

namespace Ritmo.Audio
{
    /// <summary>Relógio real: o do motor de áudio da Unity.</summary>
    public sealed class DspAudioClock : IAudioClock
    {
        public double DspTime => AudioSettings.dspTime;
    }
}
