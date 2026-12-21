# Registro do progresso, para cada task estabelecida no backlog

## US-01.1 / T-01.1.1: cenas e Bootstrap
- Classes: SceneNames, SceneLoader, BootstrapLoader (Ritmo.Core). Testes: BootstrapSmokeTests (PlayMode), 3 verdes.
- Montado no Editor: 5 cenas em Assets/_Project/Scenes/; 00_Bootstrap tem o GameObject Bootstrap com BootstrapLoader (sem campos); Build Profiles com as 5 cenas na ordem e sem SampleScene.
- Conferido no Play: 00_Bootstrap abre a 01_Profile sem passo manual.
- Falta para a story: T-01.1.2 (PhaseSettings + asset do S1 + teste EditMode do limite de BPM) e T-01.1.3 (ícones).

## US-01.2 / T-01.1.2: PhaseSettings
- Classe: PhaseSettings (Ritmo.Core). Testes: PhaseSettingsTests (EditMode).
- Faixas no OnValidate: N 0-3, blocos 4-12, tentativas 1-5, BPM 60-120, sondas 1-5, distintos 3-5, resposta 5-20 s.
- Lacunas: nenhuma. Tentativas 1-5 vêm da US-07.6; distintos, da L-34; resposta, da L-12.
- Aluno monta: asset PhaseSettings em Assets/_Project/ScriptableObjects/PhaseSettings/ com os valores do S1 e confere que BPM 150 volta a 120.
- Falta: T-01.1.3 (ícones).

## US-01.2 / T-01.2.1 e T-01.2.2: build Windows (EM PROGRESSO)
- Classe: WindowsBuild (Ritmo.Editor), menu Ritmo > Build > Windows. Usa as cenas ativas do Build Profiles; saída em ../Builds/Ritmo-Windows/Ritmo.exe (fora do repositório). Testes: WindowsBuildTests (EditMode), 3 verdes. Ritmo.Tests.EditMode.asmdef passou a referenciar Ritmo.Editor.
- Feito: Product Name "Ritmo" no Player Settings; build gerada sem erro (cenário 1).
- Pendente: (1) ícone do jogo no Player Settings (Default Icon), aguardando a escolha da arte, ver Docs/decisoes-provisorias.md; (2) abrir o Ritmo.exe num Windows e conferir nome, ícone e chegada à 01_Profile (cenário 2).
- A US-01.2 só fecha quando os dois itens pendentes estiverem feitos.

# T-01.1.3: Desenhar ou escolher os ícones universais do jogo (play, pausa, volume, silenciar, recarregar, voltar ao início, porta, pasta e a escada do [Mais fácil]) e importá-los

- ícones importados em Assets/_Project/Art/Icons/ como Sprite; origem em LICENSES.md

## US-02.1 / T-02.1.1: sons e StimulusBank
- Classe: StimulusBank (Ritmo.Audio): id -> AudioClip; GetClip (falha nomeando o id), TryGetClip, IdAt, Count. Testes: StimulusBankTests (EditMode), 6.
- Sons: 5 WAV sintetizados por Tools/SynthStimuli/synthesize_stimuli.py em Assets/_Project/Audio/Stimuli/; origem em Assets/ThirdParty/AudioLicenses/Stimuli-5-sons.md.
- Aluno monta: importar os 5 WAV; criar o asset StimulusBank (Create > Ritmo > Stimulus Bank) em Assets/_Project/ScriptableObjects/Stimuli/ e preencher 5 linhas em Entries (id: gota, tambor, toc, chocalho, assobio; clip: o WAV de mesmo nome).
- Lacunas: nenhuma. Os ids em texto minúsculo são decisão interna.
- Falta para a story: T-02.1.2 (gerador), T-02.1.3 (agendador), T-02.1.4 (StimulusPlayer).

## US-02.1 / T-02.1.2: gerador da sequência
- Classes (Ritmo.NBack, C# puro): SequenceGenerator, PhaseSequence, Probe, ProbeKind, SeededRandom (sorteio próprio com semente, igual em qualquer plataforma). Testes: SequenceGeneratorTests (EditMode).
- Uso: SequenceGenerator.Generate(ids do StimulusBank, PhaseSettings.DistinctStimuli, BlocksPerPhase, N, ProbesPerPhase, semente). A sonda k fica no timestamp blocos + k (L-05 d) e entra na contagem das seguintes.
- Distrator = som de N-1 ou N+1 passos atrás (resposta do Lucas, ver Docs/decisoes-provisorias.md). Em N=1 a isca é mais rara, porque a sonda Sim repete o som.
- Aluno monta: nada no Editor. Só rodar SequenceGeneratorTests.
- Lacunas: nenhuma aberta. N=0 não é gerado aqui (fica para o treino).
- Falta para a story: T-02.1.3 (agendador) e T-02.1.4 (StimulusPlayer).
