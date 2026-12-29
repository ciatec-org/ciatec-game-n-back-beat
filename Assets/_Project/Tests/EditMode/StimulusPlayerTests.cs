using System.Collections.Generic;
using NUnit.Framework;
using Ritmo.Audio;
using Ritmo.NBack;
using UnityEditor;
using UnityEngine;

namespace Ritmo.Tests.EditMode
{
    public class StimulusPlayerTests
    {
        private sealed class FakeAudioClock : IAudioClock
        {
            public double DspTime { get; set; } = 100.0;
        }

        private readonly List<Object> created = new List<Object>();
        private readonly FakeAudioClock clock = new FakeAudioClock();
        private AudioClip gota;
        private AudioClip toc;
        private GameObject host;
        private StimulusPlayer player;

        [SetUp]
        public void SetUp()
        {
            gota = AudioClip.Create("gota", 441, 1, 44100, false);
            toc = AudioClip.Create("toc", 441, 1, 44100, false);

            var bank = ScriptableObject.CreateInstance<StimulusBank>();
            var serialized = new SerializedObject(bank);
            SerializedProperty entries = serialized.FindProperty("entries");
            entries.arraySize = 2;
            SetEntry(entries, 0, "gota", gota);
            SetEntry(entries, 1, "toc", toc);
            serialized.ApplyModifiedPropertiesWithoutUndo();

            host = new GameObject("StimulusPlayer");
            var source = host.AddComponent<AudioSource>();
            player = host.AddComponent<StimulusPlayer>();
            player.Configure(bank, source, clock);

            created.AddRange(new Object[] { gota, toc, bank, host });
        }

        [TearDown]
        public void TearDown()
        {
            foreach (Object obj in created)
            {
                Object.DestroyImmediate(obj);
            }

            created.Clear();
        }

        private static void SetEntry(SerializedProperty entries, int index, string id, AudioClip clip)
        {
            SerializedProperty entry = entries.GetArrayElementAtIndex(index);
            entry.FindPropertyRelative("id").stringValue = id;
            entry.FindPropertyRelative("clip").objectReferenceValue = clip;
        }

        private void Advance(double seconds)
        {
            for (int frame = 0; frame <= seconds * 60; frame++)
            {
                player.Tick();
                clock.DspTime += 1.0 / 60;
            }
        }

        [Test]
        public void Play_AgendaOSomDoBancoEmCadaTimestamp_EPara()
        {
            string[] ids = { "gota", "toc", "toc", "gota", "toc", "gota" };
            var scheduled = new List<AudioClip>();
            int finished = 0;
            player.StimulusScheduled += (timestamp, _) =>
                scheduled.Add(host.GetComponents<AudioSource>()[timestamp % 2].clip);
            player.Finished += () => finished++;

            player.Play(ids, 60);
            Advance(8);

            CollectionAssert.AreEqual(new[] { gota, toc, toc, gota, toc, gota }, scheduled);
            Assert.AreEqual(1, finished);
            Assert.IsFalse(player.IsPlaying);
        }

        [Test]
        public void Play_DuasVezes_UsaSoDoisAudioSources()
        {
            player.Play(new[] { "gota" }, 60);
            player.Play(new[] { "toc" }, 60);

            Assert.AreEqual(2, host.GetComponents<AudioSource>().Length);
        }

        [Test]
        public void Play_IdInexistente_FalhaAntesDeTocar()
        {
            Assert.Throws<KeyNotFoundException>(() => player.Play(new[] { "gota", "violino" }, 60));

            Assert.IsFalse(player.IsPlaying);
        }
    }
}
