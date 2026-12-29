using System;
using System.Collections.Generic;
using NUnit.Framework;
using Ritmo.Audio;
using Ritmo.Core;
using Ritmo.NBack;
using UnityEngine;

namespace Ritmo.Tests.EditMode
{
    public class TimestampSchedulerTests
    {
        private const double Tolerance = 1e-9;

        private sealed class FakeAudioClock : IAudioClock
        {
            public double DspTime { get; set; } = 100.0;
        }

        // Avança o relógio em quadros de 1/60 s e junta o que o agendador entrega.
        private static List<(int timestamp, double dspTime)> Run(FakeAudioClock clock, TimestampScheduler scheduler, double seconds)
        {
            var delivered = new List<(int, double)>();
            double start = clock.DspTime;
            for (int frame = 0; frame <= seconds * 60; frame++)
            {
                clock.DspTime = start + frame / 60.0;
                while (scheduler.TryGetNext(out int timestamp, out double dspTime))
                {
                    delivered.Add((timestamp, dspTime));
                }
            }

            return delivered;
        }

        [Test]
        public void FaseDoAsset_SeisBlocosA60Bpm_SeisSonsUmPorSegundo()
        {
            var settings = ScriptableObject.CreateInstance<PhaseSettings>();
            var clock = new FakeAudioClock();
            var scheduler = new TimestampScheduler(clock);

            scheduler.Start(settings.Bpm, settings.BlocksPerPhase);
            var delivered = Run(clock, scheduler, 10);

            Assert.AreEqual(6, delivered.Count);
            Assert.AreEqual(6.0, scheduler.DurationSeconds, Tolerance);
            for (int i = 0; i < delivered.Count; i++)
            {
                Assert.AreEqual(i, delivered[i].timestamp);
                Assert.AreEqual(delivered[0].dspTime + i, delivered[i].dspTime, Tolerance);
            }

            UnityEngine.Object.DestroyImmediate(settings);
        }

        [Test]
        public void Fase_ParaSoDepoisDaUltimaBatida()
        {
            var clock = new FakeAudioClock();
            var scheduler = new TimestampScheduler(clock);
            scheduler.Start(60, 6);
            Run(clock, scheduler, 5.5);

            clock.DspTime = scheduler.EndTime - 0.001;
            Assert.IsFalse(scheduler.IsFinished);

            clock.DspTime = scheduler.EndTime;
            Assert.IsTrue(scheduler.IsFinished);
            Assert.IsFalse(scheduler.TryGetNext(out _, out _));
        }

        [TestCase(60, 4)]
        [TestCase(90, 6)]
        [TestCase(120, 12)]
        public void Intervalo_E60DivididoPeloBpm(int bpm, int blocks)
        {
            var clock = new FakeAudioClock();
            var scheduler = new TimestampScheduler(clock);

            scheduler.Start(bpm, blocks);
            var delivered = Run(clock, scheduler, 15);

            Assert.AreEqual(blocks, delivered.Count);
            Assert.AreEqual(blocks * 60.0 / bpm, scheduler.DurationSeconds, Tolerance);
            for (int i = 1; i < delivered.Count; i++)
            {
                Assert.AreEqual(60.0 / bpm, delivered[i].dspTime - delivered[i - 1].dspTime, Tolerance);
            }
        }

        [Test]
        public void Timestamp_SoSaiPertoDaHora_EUmaVezSo()
        {
            var clock = new FakeAudioClock();
            var scheduler = new TimestampScheduler(clock);
            scheduler.Start(60, 6);

            Assert.IsTrue(scheduler.TryGetNext(out int first, out double firstTime));
            Assert.AreEqual(0, first);
            Assert.Greater(firstTime, clock.DspTime);
            Assert.IsFalse(scheduler.TryGetNext(out _, out _));
        }

        [Test]
        public void QuadroTravado_NaoJuntaSons_EOsRestantesSeguemUmPorBatida()
        {
            var clock = new FakeAudioClock();
            var scheduler = new TimestampScheduler(clock);
            scheduler.Start(60, 6);
            var delivered = Run(clock, scheduler, 1.5);
            Assert.AreEqual(2, delivered.Count);

            clock.DspTime += 2.5;
            var afterHitch = Run(clock, scheduler, 0);
            Assert.AreEqual(1, afterHitch.Count);
            Assert.Greater(afterHitch[0].dspTime, clock.DspTime);
            delivered.AddRange(afterHitch);
            delivered.AddRange(Run(clock, scheduler, 10));

            Assert.AreEqual(6, delivered.Count);
            for (int i = 1; i < delivered.Count; i++)
            {
                Assert.GreaterOrEqual(delivered[i].dspTime - delivered[i - 1].dspTime, 1.0 - Tolerance);
            }

            Assert.AreEqual(delivered[5].dspTime + 1.0, scheduler.EndTime, Tolerance);
        }

        [Test]
        public void AntesDoStart_NaoEntregaNemTermina()
        {
            var scheduler = new TimestampScheduler(new FakeAudioClock());

            Assert.IsFalse(scheduler.TryGetNext(out _, out _));
            Assert.IsFalse(scheduler.IsFinished);
        }

        [Test]
        public void ValoresInvalidos_Falham()
        {
            var scheduler = new TimestampScheduler(new FakeAudioClock());

            Assert.Throws<ArgumentOutOfRangeException>(() => scheduler.Start(0, 6));
            Assert.Throws<ArgumentOutOfRangeException>(() => scheduler.Start(60, 0));
            Assert.Throws<ArgumentNullException>(() => new TimestampScheduler(null));
        }
    }
}
