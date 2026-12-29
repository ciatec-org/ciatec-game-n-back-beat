using Ritmo.Audio;
using Ritmo.Core;
using UnityEngine;

namespace Ritmo.NBack
{
    /// <summary>Provisório: toca uma fase pelo menu do componente, até existir o PhaseController.</summary>
    public sealed class StimulusPreview : MonoBehaviour
    {
        [SerializeField] private StimulusPlayer stimulusPlayer;
        [SerializeField] private StimulusBank stimulusBank;
        [SerializeField] private PhaseSettings phaseSettings;

        [ContextMenu("Tocar fase de teste")]
        private void PlayPreview()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning("Aperte Play antes de tocar a fase de teste.");
                return;
            }

            var ids = new string[phaseSettings.BlocksPerPhase];
            for (int i = 0; i < ids.Length; i++)
            {
                ids[i] = stimulusBank.IdAt(i % stimulusBank.Count);
            }

            stimulusPlayer.Play(ids, phaseSettings.Bpm);
        }
    }
}
