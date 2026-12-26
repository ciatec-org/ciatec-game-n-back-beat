using System;
using System.Collections.Generic;

namespace Ritmo.NBack
{
    /// <summary>
    /// Gera a sequência de uma fase (L-06): sorteio com semente, 50% de sondas que pedem Sim
    /// e metade das outras como distrator (o som de N-1 ou N+1 passos atrás; se nenhum servir, continua voltando em N+2, N+3...). As sondas continuam a contagem dos blocos (L-05 d):
    /// a sonda k fica no timestamp blocos + k e é julgada contra o de N antes dela.
    /// </summary>
    public static class SequenceGenerator
    {
        public static PhaseSequence Generate(
            IReadOnlyList<string> availableIds,
            int distinctStimuli,
            int blockCount,
            int n,
            int probeCount,
            int seed)
        {
            Validate(availableIds, distinctStimuli, blockCount, n, probeCount);

            var random = new SeededRandom(seed);
            List<string> pool = PickPool(availableIds, distinctStimuli, random);

            var timeline = new List<string>(blockCount + probeCount);
            for (int i = 0; i < blockCount; i++)
            {
                timeline.Add(pool[random.Next(pool.Count)]);
            }

            List<ProbeKind> plan = PlanKinds(probeCount, random);
            var probes = new Probe[probeCount];
            for (int k = 0; k < probeCount; k++)
            {
                int timestamp = blockCount + k;
                int reference = timestamp - n;
                string target = timeline[reference];

                string chosen = Choose(plan[k], target, pool, timeline, timestamp, n, random);
                probes[k] = new Probe(timestamp, reference, chosen, chosen == target, Classify(chosen, target, timeline, timestamp, n));
                timeline.Add(chosen);
            }

            return new PhaseSequence(seed, n, timeline.GetRange(0, blockCount).ToArray(), probes);
        }

        private static void Validate(IReadOnlyList<string> availableIds, int distinctStimuli, int blockCount, int n, int probeCount)
        {
            if (availableIds == null)
            {
                throw new ArgumentNullException(nameof(availableIds));
            }

            if (distinctStimuli < 2 || distinctStimuli > availableIds.Count)
            {
                throw new ArgumentException(
                    $"Estímulos distintos ({distinctStimuli}) fora de 2 a {availableIds.Count} (ids no banco).",
                    nameof(distinctStimuli));
            }

            var seen = new HashSet<string>();
            foreach (string id in availableIds)
            {
                if (string.IsNullOrEmpty(id) || !seen.Add(id))
                {
                    throw new ArgumentException($"Id vazio ou repetido no banco: '{id}'.", nameof(availableIds));
                }
            }

            if (n < 1 || n > blockCount)
            {
                throw new ArgumentOutOfRangeException(nameof(n), $"N ({n}) precisa ficar entre 1 e o número de blocos ({blockCount}).");
            }

            if (probeCount < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(probeCount), "A fase precisa de ao menos 1 sonda.");
            }
        }

        private static List<string> PickPool(IReadOnlyList<string> availableIds, int distinctStimuli, SeededRandom random)
        {
            var shuffled = new List<string>(availableIds);
            random.Shuffle(shuffled);
            return shuffled.GetRange(0, distinctStimuli);
        }

        // Metade Sim e, das outras, metade distrator; quando a conta não fecha, o resto é sorteado.
        private static List<ProbeKind> PlanKinds(int probeCount, SeededRandom random)
        {
            int matches = probeCount / 2 + (probeCount % 2 == 1 ? random.Next(2) : 0);
            int nonMatches = probeCount - matches;
            int distractors = nonMatches / 2 + (nonMatches % 2 == 1 ? random.Next(2) : 0);

            var plan = new List<ProbeKind>(probeCount);
            for (int i = 0; i < matches; i++)
            {
                plan.Add(ProbeKind.Match);
            }

            for (int i = 0; i < distractors; i++)
            {
                plan.Add(ProbeKind.Distractor);
            }

            for (int i = 0; i < nonMatches - distractors; i++)
            {
                plan.Add(ProbeKind.Other);
            }

            random.Shuffle(plan);
            return plan;
        }

        private static string Choose(
            ProbeKind kind,
            string target,
            List<string> pool,
            List<string> timeline,
            int timestamp,
            int n,
            SeededRandom random)
        {
            if (kind == ProbeKind.Match)
            {
                return target;
            }

            List<string> lures = Lures(target, timeline, timestamp, n);
            if (kind == ProbeKind.Distractor && lures.Count > 0)
            {
                return lures[random.Next(lures.Count)];
            }

            List<string> others = Others(pool, target, lures);
            return others[random.Next(others.Count)];
        }

        // Iscas: sons de N-1 e N+1 passos atrás que não são o de N atrás.
        // Se nenhum servir (comum em N=1 após uma sonda Sim), continua voltando (N+2, N+3...) até achar um diferente.
        private static List<string> Lures(string target, List<string> timeline, int timestamp, int n)
        {
            var lures = new List<string>(2);
            if (n - 1 >= 1)
            {
                AddLure(lures, target, timeline, timestamp - (n - 1));
            }

            AddLure(lures, target, timeline, timestamp - (n + 1));

            for (int distance = n + 2; lures.Count == 0 && timestamp - distance >= 0; distance++)
            {
                AddLure(lures, target, timeline, timestamp - distance);
            }

            return lures;
        }

        private static void AddLure(List<string> lures, string target, List<string> timeline, int index)
        {
            if (index < 0)
            {
                return;
            }

            string id = timeline[index];
            if (id != target && !lures.Contains(id))
            {
                lures.Add(id);
            }
        }

        // Qualquer som da fase que não seja o de N atrás; prefere os que não são isca, e só usa uma isca se não houver outro.
        private static List<string> Others(List<string> pool, string target, List<string> lures)
        {
            var result = new List<string>(pool.Count);
            foreach (string id in pool)
            {
                if (id != target && !lures.Contains(id))
                {
                    result.Add(id);
                }
            }

            if (result.Count == 0)
            {
                foreach (string id in pool)
                {
                    if (id != target)
                    {
                        result.Add(id);
                    }
                }
            }

            return result;
        }

        private static ProbeKind Classify(string chosen, string target, List<string> timeline, int timestamp, int n)
        {
            if (chosen == target)
            {
                return ProbeKind.Match;
            }

            return Lures(target, timeline, timestamp, n).Contains(chosen) ? ProbeKind.Distractor : ProbeKind.Other;
        }
    }
}
