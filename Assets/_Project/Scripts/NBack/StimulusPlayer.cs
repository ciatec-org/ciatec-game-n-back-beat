using System;
using System.Collections.Generic;
using Ritmo.Audio;
using UnityEngine;

namespace Ritmo.NBack
{
    /// <summary>Toca o som do banco em cada timestamp da fase, agendado no relógio do áudio.</summary>
    public sealed class StimulusPlayer : MonoBehaviour
    {
        [SerializeField] private StimulusBank stimulusBank;
        [SerializeField] private AudioSource audioSource;

        // Cada AudioSource guarda um só agendamento: alternar dois não corta o som que ainda toca.
        private readonly AudioSource[] sources = new AudioSource[2];
        private IAudioClock clock = new DspAudioClock();
        private TimestampScheduler scheduler;
        private AudioClip[] clips;

        /// <summary>Timestamp e instante do áudio em que o som dele vai tocar.</summary>
        public event Action<int, double> StimulusScheduled;

        public event Action Finished;

        public bool IsPlaying { get; private set; }

        /// <summary>Troca o que veio do Inspector; usado pelos testes.</summary>
        public void Configure(StimulusBank bank, AudioSource source, IAudioClock audioClock)
        {
            stimulusBank = bank;
            audioSource = source;
            clock = audioClock;
        }

        public void Play(IReadOnlyList<string> stimulusIds, int bpm)
        {
            PrepareSources();

            // Busca os clipes antes de tocar: um id errado falha aqui, e não no meio da fase.
            var phaseClips = new AudioClip[stimulusIds.Count];
            for (int i = 0; i < phaseClips.Length; i++)
            {
                phaseClips[i] = stimulusBank.GetClip(stimulusIds[i]);
            }

            clips = phaseClips;
            scheduler = new TimestampScheduler(clock);
            scheduler.Start(bpm, clips.Length);
            IsPlaying = true;
        }

        /// <summary>Um passo do agendamento; o Update chama a cada quadro.</summary>
        public void Tick()
        {
            if (!IsPlaying)
            {
                return;
            }

            while (scheduler.TryGetNext(out int timestamp, out double dspTime))
            {
                AudioSource source = sources[timestamp % sources.Length];
                source.clip = clips[timestamp];
                source.PlayScheduled(dspTime);
                StimulusScheduled?.Invoke(timestamp, dspTime);
            }

            if (scheduler.IsFinished)
            {
                IsPlaying = false;
                Finished?.Invoke();
            }
        }

        private void Update()
        {
            Tick();
        }

        private void PrepareSources()
        {
            if (sources[0] == null)
            {
                sources[0] = audioSource;
                sources[1] = audioSource.gameObject.AddComponent<AudioSource>();
                sources[1].outputAudioMixerGroup = audioSource.outputAudioMixerGroup;
                sources[1].volume = audioSource.volume;
                sources[1].spatialBlend = audioSource.spatialBlend;
                sources[0].playOnAwake = false;
                sources[1].playOnAwake = false;
            }

            foreach (AudioSource source in sources)
            {
                source.Stop();
            }
        }
    }
}
