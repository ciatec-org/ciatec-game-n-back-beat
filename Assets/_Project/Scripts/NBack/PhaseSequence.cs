using System;
using System.Collections.Generic;

namespace Ritmo.NBack
{
    /// <summary>A sequência de uma fase: os blocos tocados e as sondas, com a semente que os gerou.</summary>
    public sealed class PhaseSequence
    {
        private readonly string[] blocks;
        private readonly Probe[] probes;

        public PhaseSequence(int seed, int n, string[] blocks, Probe[] probes)
        {
            Seed = seed;
            N = n;
            this.blocks = blocks;
            this.probes = probes;
        }

        public int Seed { get; }

        public int N { get; }

        /// <summary>Estímulo de cada bloco, do timestamp 0 ao último.</summary>
        public IReadOnlyList<string> Blocks => blocks;

        public IReadOnlyList<Probe> Probes => probes;

        /// <summary>Estímulo do timestamp, contando as sondas como continuação dos blocos (L-05 d).</summary>
        public string StimulusAt(int timestamp)
        {
            if (timestamp < 0 || timestamp >= blocks.Length + probes.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(timestamp), $"Timestamp {timestamp} fora da sequência.");
            }

            return timestamp < blocks.Length ? blocks[timestamp] : probes[timestamp - blocks.Length].StimulusId;
        }
    }
}
