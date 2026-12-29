using System;
using Ritmo.Audio;

namespace Ritmo.NBack
{
    /// <summary>
    /// Agenda os timestamps de uma fase, um a cada 60/BPM s no relógio do áudio. Entrega cada um
    /// um pouco antes da hora, para o som ser agendado com precisão, e para depois do último bloco.
    /// </summary>
    public sealed class TimestampScheduler
    {
        // Folgas técnicas do agendamento de áudio; não são valores de design.
        private const double StartDelaySeconds = 0.1;
        private const double LookAheadSeconds = 0.2;

        private readonly IAudioClock clock;
        private double startTime;
        private int nextTimestamp;

        public TimestampScheduler(IAudioClock clock)
        {
            this.clock = clock ?? throw new ArgumentNullException(nameof(clock));
        }

        public int BlockCount { get; private set; }

        /// <summary>Segundos entre um timestamp e o seguinte.</summary>
        public double BeatSeconds { get; private set; }

        /// <summary>Duração da fase: blocos x 60/BPM.</summary>
        public double DurationSeconds => BlockCount * BeatSeconds;

        /// <summary>Instante, no relógio do áudio, em que a fase para.</summary>
        public double EndTime => startTime + DurationSeconds;

        public bool IsFinished => BlockCount > 0 && nextTimestamp >= BlockCount && clock.DspTime >= EndTime;

        public void Start(int bpm, int blockCount)
        {
            if (bpm <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(bpm));
            }

            if (blockCount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(blockCount));
            }

            BeatSeconds = 60.0 / bpm;
            BlockCount = blockCount;
            startTime = clock.DspTime + StartDelaySeconds;
            nextTimestamp = 0;
        }

        // Multiplica em vez de somar batida a batida, para o erro não se acumular.
        public double TimeOf(int timestamp)
        {
            return startTime + timestamp * BeatSeconds;
        }

        /// <summary>
        /// Entrega o próximo timestamp que já está perto, uma única vez. Chame em laço até dar false:
        /// depois de um quadro travado, pode haver mais de um.
        /// </summary>
        public bool TryGetNext(out int timestamp, out double dspTime)
        {
            timestamp = nextTimestamp;
            dspTime = TimeOf(nextTimestamp);
            if (nextTimestamp >= BlockCount)
            {
                return false;
            }

            // Depois de uma travada, empurra o resto da fase: os sons não saem juntos nem se perdem.
            double now = clock.DspTime;
            if (dspTime < now)
            {
                startTime += now + StartDelaySeconds - dspTime;
                dspTime = TimeOf(nextTimestamp);
            }

            if (dspTime - now > LookAheadSeconds)
            {
                return false;
            }

            nextTimestamp++;
            return true;
        }
    }
}
