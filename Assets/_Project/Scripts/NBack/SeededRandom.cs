using System;
using System.Collections.Generic;

namespace Ritmo.NBack
{
    /// <summary>
    /// Sorteio com semente (SplitMix64). Dá a mesma sequência em qualquer plataforma e versão
    /// da Unity, o que a reescuta e a comparação entre sessões exigem.
    /// </summary>
    public sealed class SeededRandom
    {
        private ulong state;

        public SeededRandom(int seed)
        {
            state = unchecked((ulong)(uint)seed);
        }

        /// <summary>Inteiro de 0 até maxExclusive - 1.</summary>
        public int Next(int maxExclusive)
        {
            if (maxExclusive <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxExclusive));
            }

            return (int)(NextUInt64() % (ulong)maxExclusive);
        }

        public void Shuffle<T>(IList<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        private ulong NextUInt64()
        {
            unchecked
            {
                state += 0x9E3779B97F4A7C15UL;
                ulong z = state;
                z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
                z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
                return z ^ (z >> 31);
            }
        }
    }
}
