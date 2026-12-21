using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ritmo.Audio
{
    /// <summary>Banco de sons da partida: cada id aponta para um AudioClip.</summary>
    [CreateAssetMenu(fileName = "StimulusBank", menuName = "Ritmo/Stimulus Bank")]
    public sealed class StimulusBank : ScriptableObject
    {
        [Serializable]
        private sealed class Entry
        {
            [SerializeField] private string id;
            [SerializeField] private AudioClip clip;

            public string Id => id;
            public AudioClip Clip => clip;
        }

        [SerializeField] private List<Entry> entries = new List<Entry>();

        public int Count => entries.Count;

        public string IdAt(int index)
        {
            return entries[index].Id;
        }

        public bool TryGetClip(string id, out AudioClip clip)
        {
            int index = FindIndex(id);
            clip = index >= 0 ? entries[index].Clip : null;
            return clip != null;
        }

        public AudioClip GetClip(string id)
        {
            int index = FindIndex(id);
            if (index < 0)
            {
                throw new KeyNotFoundException($"StimulusBank: o id '{id}' não existe no banco.");
            }

            AudioClip clip = entries[index].Clip;
            if (clip == null)
            {
                throw new InvalidOperationException($"StimulusBank: o id '{id}' está sem AudioClip.");
            }

            return clip;
        }

        private int FindIndex(string id)
        {
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].Id == id)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
