namespace Ritmo.NBack
{
    public enum ProbeKind
    {
        /// <summary>Igual ao estímulo de N passos atrás: a resposta certa é Sim.</summary>
        Match,

        /// <summary>Não é o de N passos atrás, mas é o som de N-1 ou N+1 passos atrás (a isca clássica).</summary>
        Distractor,

        /// <summary>Não é o de N passos atrás nem uma isca: qualquer outro som da fase.</summary>
        Other
    }
}
