# Decisões provisórias

Registro das lacunas das stories: a pergunta, a resposta e quem respondeu. Sem resposta, a linha fica `ABERTA` e o trabalho segue no que não depende dela.

## Perguntas

### US-01.2 / T-01.2.1 (build Windows): ícone do jogo — RESPONDIDA
- Pergunta: qual a arte do ícone do jogo no Player Settings (Default Icon)? O Product Name já está como "Ritmo".
- Opções: (a) um ícone provisório até o design fechar; (b) um ícone definitivo feito pelo time; (c) deixar o ícone padrão da Unity nesta entrega.
- Recomendação: (a), trocável depois no Inspector sem mexer em código.
- Efeito: o cenário 2 da US-01.2 (a build abre com nome e ícone) só fecha com o ícone definido e a build aberta num Windows.
- Resposta: (c).
- Quem respondeu: Lucas (desenvolvedor).

### US-02.1 / T-02.1.2 (gerador da sequência): distrator e sonda "outra" — RESPONDIDA
- Pergunta: nas sondas que pedem Não, "metade é distrator (o som de outra distância)" (L-06). E a outra metade? Com os 5 sons já tocados na fase, quase nunca sobra um som novo.
- Opções: (a) distrator = som que já tocou na fase; "outra" = som da fase que ainda não tocou; (b) distrator = som de N-1 ou N+1 passos atrás (a isca clássica do N-back), "outra" = qualquer outro som que não seja o de N atrás; (c) como (a), mas o mediador escolhe a proporção no painel.
- Resposta: (b).
- Quem respondeu: Lucas (desenvolvedor).
- Como ficou no código: a sonda "outra" prefere um som que não seja isca e só usa uma isca se não houver outro. Quando nem N-1 nem N+1 servem como isca (por serem iguais ao de N atrás ou não existirem — comum em N=1 após uma sonda Sim), o gerador continua voltando (N+2, N+3...) até achar o primeiro som diferente do alvo. Só se todos os sons anteriores forem iguais ao alvo é que a sonda sorteada como distrator vira "outra".

## Decisões internas (o jogador não percebe; sem pergunta)

- **US-01.2:** a build Windows sai em `../Builds/Ritmo-Windows/Ritmo.exe`, pasta irmã do projeto, fora do repositório; usa as cenas ativas do Build Profiles.
- **US-02.1 / T-02.1.1:** os ids dos sons são texto minúsculo (`gota`, `tambor`, `toc`, `chocalho`, `assobio`); os 5 WAV ficam em `Assets/_Project/Audio/Stimuli/` e são gerados por `Tools/SynthStimuli/synthesize_stimuli.py`.
- **US-01.1 / T-01.1.3:** os ícones ficam em `Assets/_Project/Art/Icons/`, importados como Sprite.
- **US-02.1 / T-02.1.2:** o sorteio usa `SeededRandom` (SplitMix64), e não `System.Random`, para a mesma semente dar a mesma sequência em qualquer plataforma. A sonda k fica no timestamp blocos + k (L-05 d). N=0 não é gerado aqui e fica para a story do treino.


## US-02.1 / T-02.1.4: travada durante a fase — RESPONDIDA
- Pergunta: se o jogo travar no meio da fase, o que acontece com os sons atrasados? (sugestão do revisor: três tocaram juntos depois de 2,5 s)
- Opções: (a) o resto da fase é empurrado e segue um som por batida; (b) a fase recomeça com a mesma semente; (c) os sons atrasados são pulados.
- Recomendação: (a), porque mantém os 6 sons, um por batida. A (c) deixaria a criança sem um som que conta no gabarito.
- Resposta: (a) Quem respondeu: Lucas
- Como está no código: (a).

## US-02.2 / T-02.2.2: aparência e saída do painel Sim/Não — RESPONDIDA
- Pergunta: quais ícones, cores e lados para Sim e Não, e como o painel sai da tela? A story pede ícones e cores distintas, mas não diz quais, e só descreve a entrada.
- Opções: (a) Sim à esquerda, verde #8FE39A com o ícone "check"; Não à direita, azul #3F6FC4 com o ícone "x"; o painel some de uma vez; (b) o mesmo, com polegar para cima e para baixo; (c) o mesmo de (a), com o escurecimento saindo em 0,25 s.
- Recomendação: (a). Verde para Sim segue a fala do tutorial ("toque no verde"), e o par evita o vermelho de erro.
- Como está no código: o painel some de uma vez.
- Resposta: (a)  Quem respondeu: Lucas
