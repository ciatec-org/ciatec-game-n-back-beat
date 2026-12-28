namespace Ritmo.Audio
{
    /// <summary>Relógio do áudio, em segundos. O teste troca por um relógio falso.</summary>
    public interface IAudioClock
    {
        double DspTime { get; }
    }
}
