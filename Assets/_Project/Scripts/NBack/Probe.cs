namespace Ritmo.NBack
{
    /// <summary>Uma sonda: o som a mais que o jogador julga contra o de N passos atrás.</summary>
    public readonly struct Probe
    {
        public Probe(int timestamp, int referenceTimestamp, string stimulusId, bool expectedYes, ProbeKind kind)
        {
            Timestamp = timestamp;
            ReferenceTimestamp = referenceTimestamp;
            StimulusId = stimulusId;
            ExpectedYes = expectedYes;
            Kind = kind;
        }

        /// <summary>Timestamp da sonda (a primeira vem logo depois do último bloco).</summary>
        public int Timestamp { get; }

        /// <summary>Timestamp contra o qual ela é julgada: Timestamp - N.</summary>
        public int ReferenceTimestamp { get; }

        public string StimulusId { get; }

        /// <summary>Gabarito: true se a resposta certa é Sim.</summary>
        public bool ExpectedYes { get; }

        public ProbeKind Kind { get; }
    }
}
