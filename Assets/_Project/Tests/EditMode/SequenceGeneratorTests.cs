using System;
using System.Collections.Generic;
using NUnit.Framework;
using Ritmo.NBack;

namespace Ritmo.Tests.EditMode
{
    public class SequenceGeneratorTests
    {
        private static readonly string[] Ids = { "gota", "tambor", "toc", "chocalho", "assobio" };

        private static PhaseSequence Generate(int n, int seed, int distinct = 5, int blocks = 6, int probes = 3)
        {
            return SequenceGenerator.Generate(Ids, distinct, blocks, n, probes, seed);
        }

        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        public void Sonda_TemGabaritoCalculavelDaSequencia(int n)
        {
            for (int seed = 0; seed < 100; seed++)
            {
                PhaseSequence sequence = Generate(n, seed);

                foreach (Probe probe in sequence.Probes)
                {
                    string where = $"N={n}, semente {seed}, timestamp {probe.Timestamp}";
                    Assert.AreEqual(probe.Timestamp - n, probe.ReferenceTimestamp, where);
                    Assert.GreaterOrEqual(probe.ReferenceTimestamp, 0, where);

                    bool expectedYes = sequence.StimulusAt(probe.ReferenceTimestamp) == probe.StimulusId;
                    Assert.AreEqual(expectedYes, probe.ExpectedYes, where);
                    Assert.AreEqual(probe.ExpectedYes, probe.Kind == ProbeKind.Match, where);
                }
            }
        }

        [TestCase(3)]
        [TestCase(5)]
        public void Match_EmDuzentasSondas_FicaEm50PorCentoMaisOuMenos10(int probesPerPhase)
        {
            int total = 0;
            int matches = 0;

            for (int seed = 0; total < 200; seed++)
            {
                foreach (Probe probe in Generate(2, seed, probes: probesPerPhase).Probes)
                {
                    total++;
                    if (probe.ExpectedYes)
                    {
                        matches++;
                    }
                }
            }

            double percent = 100.0 * matches / total;
            Assert.That(percent, Is.InRange(40.0, 60.0), $"{matches} Sim em {total} sondas");
        }

        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        public void Distrator_ESomDeNMenos1OuNMais1PassosAtras(int n)
        {
            for (int seed = 0; seed < 100; seed++)
            {
                PhaseSequence sequence = Generate(n, seed);

                foreach (Probe probe in sequence.Probes)
                {
                    string target = sequence.StimulusAt(probe.ReferenceTimestamp);
                    var expectedLures = new HashSet<string>();
                    if (n - 1 >= 1)
                    {
                        string nearer = sequence.StimulusAt(probe.Timestamp - (n - 1));
                        if (nearer != target)
                        {
                            expectedLures.Add(nearer);
                        }
                    }

                    int fartherTimestamp = probe.Timestamp - (n + 1);
                    if (fartherTimestamp >= 0)
                    {
                        string farther = sequence.StimulusAt(fartherTimestamp);
                        if (farther != target)
                        {
                            expectedLures.Add(farther);
                        }
                    }

                    for (int distance = n + 2; expectedLures.Count == 0 && probe.Timestamp - distance >= 0; distance++)
                    {
                        string earlier = sequence.StimulusAt(probe.Timestamp - distance);
                        if (earlier != target)
                        {
                            expectedLures.Add(earlier);
                        }
                    }

                    bool isLure = probe.StimulusId != target && expectedLures.Contains(probe.StimulusId);
                    string where = $"N={n}, semente {seed}, timestamp {probe.Timestamp}";

                    if (probe.Kind == ProbeKind.Distractor)
                    {
                        Assert.IsFalse(probe.ExpectedYes, where);
                        Assert.IsTrue(isLure, where);
                    }
                    else if (probe.Kind == ProbeKind.Other)
                    {
                        Assert.IsFalse(probe.ExpectedYes, where);
                        Assert.IsFalse(isLure, where);
                    }
                }
            }
        }

        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        public void NaoMatch_AMetadeAproximadaEDistrator(int n)
        {
            int distractors = 0;
            int others = 0;

            for (int seed = 0; seed < 67; seed++)
            {
                foreach (Probe probe in Generate(n, seed).Probes)
                {
                    distractors += probe.Kind == ProbeKind.Distractor ? 1 : 0;
                    others += probe.Kind == ProbeKind.Other ? 1 : 0;
                }
            }

            double share = (double)distractors / (distractors + others);
            Assert.That(share, Is.InRange(0.30, 0.70), $"{distractors} distratores e {others} outras");
        }

        [Test]
        public void MesmaSemente_GeraAMesmaSequencia()
        {
            PhaseSequence first = Generate(2, 1234);
            PhaseSequence second = Generate(2, 1234);

            Assert.AreEqual(1234, first.Seed);
            CollectionAssert.AreEqual(first.Blocks, second.Blocks);
            Assert.AreEqual(first.Probes.Count, second.Probes.Count);
            for (int i = 0; i < first.Probes.Count; i++)
            {
                Assert.AreEqual(first.Probes[i].StimulusId, second.Probes[i].StimulusId);
                Assert.AreEqual(first.Probes[i].ExpectedYes, second.Probes[i].ExpectedYes);
            }
        }

        [Test]
        public void SementesDiferentes_GeramSequenciasDiferentes()
        {
            PhaseSequence baseline = Generate(2, 0);
            bool anyDifferent = false;

            for (int seed = 1; seed <= 20; seed++)
            {
                anyDifferent |= !AreEqual(baseline.Blocks, Generate(2, seed).Blocks);
            }

            Assert.IsTrue(anyDifferent);
        }

        [TestCase(3)]
        [TestCase(4)]
        [TestCase(5)]
        public void Fase_UsaNoMaximoOsEstimulosDistintosPedidos(int distinct)
        {
            for (int seed = 0; seed < 50; seed++)
            {
                PhaseSequence sequence = Generate(2, seed, distinct: distinct, blocks: 12, probes: 5);
                var used = new HashSet<string>(sequence.Blocks);
                foreach (Probe probe in sequence.Probes)
                {
                    used.Add(probe.StimulusId);
                }

                Assert.LessOrEqual(used.Count, distinct, $"semente {seed}");
                CollectionAssert.IsSubsetOf(used, Ids);
            }
        }

        [Test]
        public void Sequencia_TemOsBlocosEAsSondasPedidos_ESondasContinuamOsBlocos()
        {
            PhaseSequence sequence = Generate(1, 7, blocks: 8, probes: 4);

            Assert.AreEqual(8, sequence.Blocks.Count);
            Assert.AreEqual(4, sequence.Probes.Count);
            for (int k = 0; k < 4; k++)
            {
                Assert.AreEqual(8 + k, sequence.Probes[k].Timestamp);
                Assert.AreEqual(sequence.Probes[k].StimulusId, sequence.StimulusAt(8 + k));
            }
        }

        [Test]
        public void ValoresInvalidos_FalhamComArgumentException()
        {
            Assert.Catch<ArgumentException>(() => Generate(0, 1));
            Assert.Catch<ArgumentException>(() => Generate(7, 1, blocks: 6));
            Assert.Catch<ArgumentException>(() => Generate(1, 1, distinct: 6));
            Assert.Catch<ArgumentException>(() => Generate(1, 1, probes: 0));
        }

        [Test]
        public void SeededRandom_DaOsMesmosNumerosEmQualquerPlataforma()
        {
            var random = new SeededRandom(42);

            Assert.AreEqual(413, random.Next(1000));
            Assert.AreEqual(291, random.Next(1000));
            Assert.AreEqual(858, random.Next(1000));
            Assert.AreEqual(764, random.Next(1000));
        }

        private static bool AreEqual(IReadOnlyList<string> a, IReadOnlyList<string> b)
        {
            if (a.Count != b.Count)
            {
                return false;
            }

            for (int i = 0; i < a.Count; i++)
            {
                if (a[i] != b[i])
                {
                    return false;
                }
            }

            return true;
        }
    }
}
