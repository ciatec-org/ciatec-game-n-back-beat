# Registro do progresso, para cada task estabelecida no backlog

## US-01.1 / T-01.1.1: cenas e Bootstrap
- Classes: SceneNames, SceneLoader, BootstrapLoader (Ritmo.Core). Testes: BootstrapSmokeTests (PlayMode), 3 verdes.
- Montado no Editor: 5 cenas em Assets/_Project/Scenes/; 00_Bootstrap tem o GameObject Bootstrap com BootstrapLoader (sem campos); Build Profiles com as 5 cenas na ordem e sem SampleScene.
- Conferido no Play: 00_Bootstrap abre a 01_Profile sem passo manual.
- Story concluída com T-01.1.2 e T-01.1.3 (ver abaixo).

## US-01.1 / T-01.1.2: PhaseSettings
- Classe: PhaseSettings (Ritmo.Core). Testes: PhaseSettingsTests (EditMode).
- Faixas no OnValidate: N 0-3, blocos 4-12, tentativas 1-5, BPM 60-120, sondas 1-5, distintos 3-5, resposta 5-20 s.
- Lacunas: nenhuma. Tentativas 1-5 vêm da US-07.6; distintos, da L-34; resposta, da L-12.
- Asset PhaseSettings em Assets/_Project/ScriptableObjects/PhaseSettings/ com os valores do S1 (Bpm = 60); BPM 150 volta a 120 no OnValidate.

## US-01.1 / T-01.1.3: ícones universais
- Ícones (Tabler Icons, MIT) importados como Sprite em Assets/_Project/Art/Icons/; origem e licença em LICENSES.md.
- Com esta task, a US-01.1 está concluída.

## US-01.2 / T-01.2.1 e T-01.2.2: build Windows (EM PROGRESSO)
- Classe: WindowsBuild (Ritmo.Editor), menu Ritmo > Build > Windows. Usa as cenas ativas do Build Profiles; saída em ../Builds/Ritmo-Windows/Ritmo.exe (fora do repositório). Testes: WindowsBuildTests (EditMode), 3 verdes. Ritmo.Tests.EditMode.asmdef passou a referenciar Ritmo.Editor.
- Feito: Product Name "Ritmo" no Player Settings; build gerada sem erro (cenário 1).
- Ícone: padrão da Unity mantido por decisão do Lucas (opção c, ver Docs/decisoes-provisorias.md). Por isso o cenário 2 fica incompleto no ponto "mostra o ícone do jogo".
- Pendente: abrir o Ritmo.exe num Windows e conferir o nome e a chegada à 01_Profile (cenário 2).
- A US-01.2 só fecha depois dessa conferência no Windows.

## US-02.1 / T-02.1.1: sons e StimulusBank
- Classe: StimulusBank (Ritmo.Audio): id -> AudioClip; GetClip (falha nomeando o id), TryGetClip, IdAt, Count. Testes: StimulusBankTests (EditMode), 6 verdes.
- Sons: 5 WAV sintetizados por Tools/SynthStimuli/synthesize_stimuli.py em Assets/_Project/Audio/Stimuli/; origem em Assets/ThirdParty/AudioLicenses/Stimuli-5-sons.md.
- Aluno monta: importar os 5 WAV; criar o asset StimulusBank (Create > Ritmo > Stimulus Bank) em Assets/_Project/ScriptableObjects/Stimuli/ e preencher 5 linhas em Entries (id: gota, tambor, toc, chocalho, assobio; clip: o WAV de mesmo nome); marcar Preload Audio Data nos 5 WAV (sugestão da revisão) e commitar Assets/ThirdParty/AudioLicenses/Stimuli-5-sons.md.meta gerado pela Unity.
- Ajuste pós-revisão: pico do assobio reduzido para 0.14 em Tools/SynthStimuli/synthesize_stimuli.py (RMS ~ -22.5 dBFS, alinhado aos outros 4 sons) e assobio.wav regerado.
- Lacunas: nenhuma. Os ids em texto minúsculo são decisão interna.
- Falta para a story: T-02.1.3 (agendador) e T-02.1.4 (StimulusPlayer).

## US-02.1 / T-02.1.2: gerador da sequência
- Classes (Ritmo.NBack, C# puro): SequenceGenerator, PhaseSequence, Probe, ProbeKind, SeededRandom (sorteio próprio com semente, igual em qualquer plataforma). Testes: SequenceGeneratorTests (EditMode), verdes.
- Uso: SequenceGenerator.Generate(ids do StimulusBank, PhaseSettings.DistinctStimuli, BlocksPerPhase, N, ProbesPerPhase, semente). A sonda k fica no timestamp blocos + k (L-05 d) e entra na contagem das seguintes.
- Distrator = som de N-1 ou N+1 passos atrás; se nenhum servir, continua voltando em N+2, N+3... até achar um som diferente do alvo (resposta do Lucas + revisão do PR, ver Docs/decisoes-provisorias.md). N=1 agora está coberto em NaoMatch_AMetadeAproximadaEDistrator.
- Aluno monta: nada no Editor.
- Lacunas: nenhuma aberta. N=0 não é gerado aqui (fica para o treino).
- Falta para a story: T-02.1.3 (agendador) e T-02.1.4 (StimulusPlayer).

## US-02.1 / T-02.1.3: agendador dos timestamps
- Classes: TimestampScheduler (Ritmo.NBack, C# puro); IAudioClock e DspAudioClock (Ritmo.Audio). Testes: TimestampSchedulerTests (EditMode), com relógio falso.
- Uso: Start(PhaseSettings.Bpm, PhaseSettings.BlocksPerPhase); a cada quadro, TryGetNext em laço e PlayScheduled no dspTime entregue; IsFinished quando a fase para.
- O primeiro som sai 0,1 s depois do Start e cada timestamp é entregue até 0,2 s antes (folgas técnicas, no código).
- Aluno monta: nada no Editor.
- Lacunas: nenhuma.
- Falta para a story: T-02.1.4 (StimulusPlayer).

## US-02.1 / T-02.1.4: StimulusPlayer
- Classes (Ritmo.NBack): StimulusPlayer (Play(ids, bpm), eventos StimulusScheduled e Finished); StimulusPreview (provisório, sai quando existir o PhaseController). TimestampScheduler passou a empurrar o resto da fase depois de uma travada. Testes: StimulusPlayerTests e TimestampSchedulerTests (EditMode).
- Aluno monta: na 03_Gameplay, GameObject StimulusPlayer com AudioSource (Play On Awake desmarcado), StimulusPlayer (stimulusBank e audioSource) e StimulusPreview (stimulusPlayer, stimulusBank, phaseSettings). O segundo AudioSource é criado pelo código.
- Lacunas: ABERTA (confirmar) o que fazer numa travada, ver Docs/decisoes-provisorias.md.
- Fica para conferir no Play: 6 sons, um por segundo (cenário 1).

## US-02.2 / T-02.2.1: regra do julgamento
- Classe: AnswerJudge (Ritmo.NBack, C# puro): ExpectedYes e IsCorrect sobre a lista de sons já tocados (blocos e sondas anteriores). Testes: AnswerJudgeTests (EditMode).
- Lacunas: nenhuma. Aluno monta: nada.

## US-02.2 / T-02.2.2: painel Sim/Não
- Classe: AnswerPanel (Ritmo.UI): Show, Hide, evento Answered; fundo a 35% em 0,25 s. Testes: AnswerPanelTests (EditMode).
- Ritmo.UI.asmdef passou a referenciar Agentes.Runtime; Ritmo.Tests.EditMode.asmdef, Ritmo.UI e UnityEngine.UI.
- Aluno monta: na 03_Gameplay, Canvas > AnswerPanel (componente AnswerPanel) com DimOverlay, YesButton e NoButton; ligar yesButton, noButton e dimOverlay; salvar como prefab em Assets/_Project/Prefabs/Gameplay/.
- Lacunas: RESPONDIDA (ícones, cores, lados e saída do painel), ver Docs/decisoes-provisorias.md.
- Falta para a story: T-02.2.3 (PhaseController) e T-02.2.4 (tempo e barra).
