using System;
using System.Collections.Generic;
using NUnit.Framework;
using Ritmo.NBack;

namespace Ritmo.Tests.EditMode
{
    public class AnswerJudgeTests
    {
        // Sequência do exemplo da §4.1.
        private static readonly string[] Example = { "E", "A", "D", "G", "C", "A" };

        [Test]
        public void N3_SondaG_PedeSim()
        {
            Assert.IsTrue(AnswerJudge.ExpectedYes(Example, "G", 3));
            Assert.IsTrue(AnswerJudge.IsCorrect(Example, "G", 3, true));
            Assert.IsFalse(AnswerJudge.IsCorrect(Example, "G", 3, false));
        }

        [Test]
        public void N3_SondaD_PedeNao()
        {
            Assert.IsFalse(AnswerJudge.ExpectedYes(Example, "D", 3));
            Assert.IsFalse(AnswerJudge.IsCorrect(Example, "D", 3, true));
            Assert.IsTrue(AnswerJudge.IsCorrect(Example, "D", 3, false));
        }

        [Test]
        public void N1_ASegundaSondaEJulgadaContraAPrimeira()
        {
            var played = new List<string>(Example) { "D" };

            Assert.IsTrue(AnswerJudge.ExpectedYes(played, "D", 1));
            Assert.IsFalse(AnswerJudge.ExpectedYes(played, "A", 1));
        }

        [Test]
        public void MenosSonsTocadosQueN_Recusa()
        {
            Assert.Throws<InvalidOperationException>(() => AnswerJudge.ExpectedYes(new[] { "E", "A" }, "E", 3));
        }

        [Test]
        public void NMenorQueUm_Recusa()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => AnswerJudge.ExpectedYes(Example, "A", 0));
        }

        [Test]
        public void ConcordaComOGabaritoDoGerador()
        {
            string[] ids = { "gota", "tambor", "toc", "chocalho", "assobio" };

            for (int n = 1; n <= 3; n++)
            {
                for (int seed = 0; seed < 50; seed++)
                {
                    PhaseSequence sequence = SequenceGenerator.Generate(ids, 5, 6, n, 3, seed);
                    var played = new List<string>(sequence.Blocks);
                    foreach (Probe probe in sequence.Probes)
                    {
                        Assert.AreEqual(probe.ExpectedYes, AnswerJudge.ExpectedYes(played, probe.StimulusId, n));
                        played.Add(probe.StimulusId);
                    }
                }
            }
        }
    }
}
