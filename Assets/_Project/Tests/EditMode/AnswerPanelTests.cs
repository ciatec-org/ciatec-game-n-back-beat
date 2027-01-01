using System.Collections.Generic;
using NUnit.Framework;
using Ritmo.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Ritmo.Tests.EditMode
{
    public class AnswerPanelTests
    {
        private GameObject root;
        private AnswerPanel panel;
        private Button yes;
        private Button no;
        private Image dim;
        private List<bool> answers;

        [SetUp]
        public void SetUp()
        {
            root = new GameObject("AnswerPanel");
            dim = NewChild("DimOverlay").AddComponent<Image>();
            dim.color = Color.black;
            yes = NewChild("Yes").AddComponent<Button>();
            no = NewChild("No").AddComponent<Button>();
            panel = root.AddComponent<AnswerPanel>();
            panel.Configure(yes, no, dim);
            answers = new List<bool>();
            panel.Answered += answers.Add;
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(root);
        }

        private GameObject NewChild(string childName)
        {
            var child = new GameObject(childName, typeof(RectTransform));
            child.transform.SetParent(root.transform);
            return child;
        }

        private bool AllVisible(bool visible)
        {
            return dim.gameObject.activeSelf == visible
                && yes.gameObject.activeSelf == visible
                && no.gameObject.activeSelf == visible;
        }

        [Test]
        public void ForaDaPausa_NadaAparece()
        {
            Assert.IsTrue(AllVisible(false));

            panel.Show();
            Assert.IsTrue(AllVisible(true));

            panel.Hide();
            Assert.IsTrue(AllVisible(false));
        }

        [Test]
        public void Show_EscureceAte35PorCentoEmUmQuartoDeSegundo()
        {
            panel.Show();
            Assert.AreEqual(0f, dim.color.a, 0.01f);

            panel.Tick(0.125f);
            Assert.AreEqual(0.175f, dim.color.a, 0.01f);

            panel.Tick(0.125f);
            panel.Tick(1f);
            Assert.AreEqual(0.35f, dim.color.a, 0.01f);
        }

        [Test]
        public void Clique_EntregaSimOuNao_UmaVezPorPergunta()
        {
            panel.Show();
            yes.onClick.Invoke();
            no.onClick.Invoke();
            panel.Show();
            no.onClick.Invoke();

            CollectionAssert.AreEqual(new[] { true, false }, answers);
        }

        [Test]
        public void CliqueComOPainelFechado_NaoVale()
        {
            yes.onClick.Invoke();

            Assert.IsEmpty(answers);
        }
    }
}
