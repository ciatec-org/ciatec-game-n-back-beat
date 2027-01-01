using System;
using Agentes;
using UnityEngine;
using UnityEngine.UI;

namespace Ritmo.UI
{
    /// <summary>Painel Sim/Não da pausa, com o fundo escurecido (§10.1, §10.3, L-41).</summary>
    public sealed class AnswerPanel : MonoBehaviour
    {
        // Valores fixados pelo design (L-41).
        private const float DimAlpha = 0.35f;
        private const float DimSeconds = 0.25f;

        [SerializeField] private Button yesButton;
        [SerializeField] private Button noButton;
        [SerializeField] private Image dimOverlay;

        private float dimElapsed;
        private bool awaitingAnswer;

        /// <summary>True para Sim, false para Não. Sai uma vez a cada Show.</summary>
        public event Action<bool> Answered;

        public bool IsOpen { get; private set; }

        /// <summary>Troca o que veio do Inspector; usado pelos testes.</summary>
        public void Configure(Button yes, Button no, Image dim)
        {
            yesButton = yes;
            noButton = no;
            dimOverlay = dim;
            AddListeners();
            Hide();
        }

        [ContextMenu("Mostrar (teste)")]
        public void Show()
        {
            awaitingAnswer = true;
            if (IsOpen)
            {
                return;
            }

            IsOpen = true;
            dimElapsed = 0f;
            SetDimAlpha(0f);
            SetVisible(true);
        }

        [ContextMenu("Esconder (teste)")]
        public void Hide()
        {
            IsOpen = false;
            awaitingAnswer = false;
            SetVisible(false);
        }

        /// <summary>Um passo do escurecimento; o Update chama a cada quadro.</summary>
        public void Tick(float deltaSeconds)
        {
            if (!IsOpen || dimElapsed >= DimSeconds)
            {
                return;
            }

            dimElapsed += deltaSeconds;
            SetDimAlpha(DimAlpha * Mathf.Clamp01(dimElapsed / DimSeconds));
        }

        private void Awake()
        {
            if (yesButton == null || noButton == null || dimOverlay == null)
            {
                return;
            }

            AddListeners();
            Hide();
        }

        private void Update()
        {
            Tick(Relogio.Atual.DeltaTempo);
        }

        private void AddListeners()
        {
            yesButton.onClick.AddListener(AnswerYes);
            noButton.onClick.AddListener(AnswerNo);
        }

        private void AnswerYes()
        {
            Answer(true);
        }

        private void AnswerNo()
        {
            Answer(false);
        }

        private void Answer(bool yes)
        {
            if (!awaitingAnswer)
            {
                return;
            }

            awaitingAnswer = false;
            Answered?.Invoke(yes);
        }

        private void SetVisible(bool visible)
        {
            dimOverlay.gameObject.SetActive(visible);
            yesButton.gameObject.SetActive(visible);
            noButton.gameObject.SetActive(visible);
        }

        private void SetDimAlpha(float alpha)
        {
            Color color = dimOverlay.color;
            color.a = alpha;
            dimOverlay.color = color;
        }
    }
}
