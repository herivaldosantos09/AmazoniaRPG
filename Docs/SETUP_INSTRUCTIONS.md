# Como abrir e rodar a demo v0.1.0

> O código desta branch **não foi compilado nem executado** (o ambiente onde foi escrito não tem Unity). Os passos abaixo são o caminho esperado; reporte qualquer erro do Console.

## Requisitos
- Unity **6000.3.30f1** (Unity Hub)
- Pacote `com.unity.ugui` (já está no `Packages/manifest.json`)
- Input Manager clássico (projeto já configurado: `activeInputHandler: 0`)

## Passos
1. `git clone https://github.com/herivaldosantos09/AmazoniaRPG` e `git checkout feature/demo-v0.1.0-klara`.
2. No Unity Hub: **Add → pasta `AmazoniaRPGUnity`** e abrir com 6000.3.30f1.
3. Aguarde a importação; verifique o **Console** (deve ficar sem erros vermelhos).
4. **File → New Scene** (modelo *Basic (Built-in)* ou *Standard*), depois **File → Save As…** em `Assets/Scenes/DemoV010.unity`.
   - O nome `DemoV010` ativa o auto-boot: o `GameBootstrap` é criado sozinho ao apertar Play.
   - Alternativa: em qualquer cena, crie um GameObject vazio e adicione o componente `GameBootstrap`.
5. Pressione **Play**: Menu → **Jogar** → combate → resultados.
6. Para build: **File → Build Profiles**, adicione `DemoV010` como primeira cena.

## Onde fica o save
`Application.persistentDataPath/amazonia_v010_save.json` (o caminho exato é impresso no Console ao iniciar). Para resetar, apague o arquivo.

## Estrutura
```
AmazoniaRPGUnity/Assets/Scripts/V010/
  AmazoniaRPG.V010.asmdef
  Core/        CombatUnit, CombatFormulas, TurnOrder, AbilityData, EnemyAI
  Combat/      BattleStateMachine, BattlePresenter, CameraController
  UI/          UIFactory, BattleHUD, ResultsPanel, MainMenuUI
  Progression/ PlayerProgress, RewardService, LevelUpService
  Save/        SaveData, SaveService
  Boot/        GameBootstrap
```
O protótipo anterior (`Assets/Scripts/Battle/*`, cena `BattlePrototype`) não foi alterado e continua no assembly `AmazoniaRPG.Battle`.

## Problemas prováveis
- Erro de fonte: `LegacyRuntime.ttf` é a fonte embutida no Unity 2022.2+; se faltar, troque em `UIFactory.DefaultFont`.
- Avisos de `.meta`: o Unity gera os `.meta` dos novos scripts na primeira importação — faça commit deles.
