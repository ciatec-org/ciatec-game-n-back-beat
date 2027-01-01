using System;
using System.Collections.Generic;

namespace Ritmo.NBack
{
    /// <summary>
    /// Julga uma sonda contra o som de N passos atrás (§4.1). A lista de sons já tocados inclui
    /// as sondas anteriores: a sonda k ocupa o timestamp fim + k (L-05 d).
    /// </summary>
    public static class AnswerJudge
    {
        /// <summary>True se a resposta certa é Sim.</summary>
        public static bool ExpectedYes(IReadOnlyList<string> playedBefore, string probeId, int n)
        {
            if (playedBefore == null)
            {
                throw new ArgumentNullException(nameof(playedBefore));
            }

            if (n < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(n), "Esta regra vale para N a partir de 1.");
            }

            if (playedBefore.Count < n)
            {
                throw new InvalidOperationException(
                    $"Só {playedBefore.Count} sons tocaram: não há som {n} passos atrás.");
            }

            return playedBefore[playedBefore.Count - n] == probeId;
        }

        public static bool IsCorrect(IReadOnlyList<string> playedBefore, string probeId, int n, bool answeredYes)
        {
            return ExpectedYes(playedBefore, probeId, n) == answeredYes;
        }
    }
}
