using System.Collections.Generic;
using NUnit.Framework;
using Ritmo.Audio;
using UnityEditor;
using UnityEngine;

namespace Ritmo.Tests.EditMode
{
    public class StimulusBankTests
    {
        private readonly List<Object> created = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (Object obj in created)
            {
                Object.DestroyImmediate(obj);
            }

            created.Clear();
        }

        private AudioClip NewClip(string clipName)
        {
            AudioClip clip = AudioClip.Create(clipName, 441, 1, 44100, false);
            created.Add(clip);
            return clip;
        }

        private StimulusBank NewBank(params (string id, AudioClip clip)[] items)
        {
            var bank = ScriptableObject.CreateInstance<StimulusBank>();
            created.Add(bank);

            var serialized = new SerializedObject(bank);
            SerializedProperty list = serialized.FindProperty("entries");
            list.arraySize = items.Length;
            for (int i = 0; i < items.Length; i++)
            {
                SerializedProperty entry = list.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("id").stringValue = items[i].id;
                entry.FindPropertyRelative("clip").objectReferenceValue = items[i].clip;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            return bank;
        }

        [Test]
        public void GetClip_IdExistente_DevolveOClipeDoId()
        {
            AudioClip gota = NewClip("gota");
            StimulusBank bank = NewBank(("gota", gota), ("tambor", NewClip("tambor")));

            Assert.AreSame(gota, bank.GetClip("gota"));
        }

        [Test]
        public void GetClip_CincoIds_CadaUmResolveOProprioClipe()
        {
            string[] ids = { "gota", "tambor", "toc", "chocalho", "assobio" };
            var clips = new AudioClip[ids.Length];
            var items = new (string id, AudioClip clip)[ids.Length];
            for (int i = 0; i < ids.Length; i++)
            {
                clips[i] = NewClip(ids[i]);
                items[i] = (ids[i], clips[i]);
            }

            StimulusBank bank = NewBank(items);

            Assert.AreEqual(5, bank.Count);
            for (int i = 0; i < ids.Length; i++)
            {
                Assert.AreSame(clips[i], bank.GetClip(ids[i]));
            }
        }

        [Test]
        public void GetClip_IdInexistente_FalhaNomeandoOId()
        {
            StimulusBank bank = NewBank(("gota", NewClip("gota")));

            var ex = Assert.Throws<KeyNotFoundException>(() => bank.GetClip("violino"));

            StringAssert.Contains("violino", ex.Message);
        }

        [Test]
        public void GetClip_IdSemClipe_FalhaNomeandoOId()
        {
            StimulusBank bank = NewBank(("toc", null));

            var ex = Assert.Throws<System.InvalidOperationException>(() => bank.GetClip("toc"));

            StringAssert.Contains("toc", ex.Message);
        }

        [Test]
        public void TryGetClip_IdInexistente_DevolveFalso()
        {
            StimulusBank bank = NewBank(("gota", NewClip("gota")));

            bool found = bank.TryGetClip("violino", out AudioClip clip);

            Assert.IsFalse(found);
            Assert.IsNull(clip);
        }

        [Test]
        public void IdAt_SegueAOrdemDoBanco()
        {
            StimulusBank bank = NewBank(("gota", NewClip("gota")), ("tambor", NewClip("tambor")));

            Assert.AreEqual("gota", bank.IdAt(0));
            Assert.AreEqual("tambor", bank.IdAt(1));
        }
    }
}
