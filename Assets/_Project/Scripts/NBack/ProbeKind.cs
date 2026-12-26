namespace Ritmo.NBack
{
    public enum ProbeKind
    {
        /// <summary>Igual ao estímulo de N passos atrás: a resposta certa é Sim.</summary>
        Match,

        /// <summary>Não é o de N passos atrás, mas é o som de N-1 ou N+1 passos atrás (ou o diferente mais recente em N+2, N+3... quando nenhum dos dois servir).</summary>
        Distractor,

        /// <summary>Não é o de N passos atrás nem uma isca: qualquer outro som da fase.</summary>
        Other
    }
}
