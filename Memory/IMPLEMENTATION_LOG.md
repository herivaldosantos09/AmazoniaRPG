# Implementation Log

## 2026-12-20 — Demo v0.1.0 (branch `feature/demo-v0.1.0-klara`)

**Status honesto:** código escrito · **não compilado** · **não testado em Play** · **não jogável comprovadamente**. Ambiente sem Unity/compilador C#.

### Feito
- 18 scripts C# em `AmazoniaRPGUnity/Assets/Scripts/V010/` (namespace `AmazoniaRPG.V010`) + `AmazoniaRPG.V010.asmdef` (ref. `UnityEngine.UI`).
- Core puro (sem UnityEngine, exceto `AbilityData`): `CombatUnit`, `CombatFormulas` (+ `ActionType`, `ActionResult`, `Resolve`), `TurnOrder`, `EnemyAI`.
- Progressão/Save: `PlayerProgress`, `RewardService`, `LevelUpService`, `SaveData`, `SaveService` (JSON atômico).
- Unity: `BattleStateMachine`, `BattlePresenter` (placeholders procedurais), `CameraController` (shake/foco), `BattleHUD`, `ResultsPanel`, `MainMenuUI`, `UIFactory`, `GameBootstrap` (auto-boot na cena `DemoV010`).
- Docs: `Docs/DEMO_v010_SPEC.md`, `Docs/SETUP_INSTRUCTIONS.md`, `Docs/ROADMAP_ETAPAS.md`.

### Decisões
- Multiplicador de dano aplicado ao ATQ antes de subtrair DEF×0,5.
- Especial: bloqueado nos 3 turnos próprios seguintes ao uso (recarga só decrementa a partir do turno seguinte).
- Defesa expira no início do próximo turno próprio se não for consumida.
- IA não defende duas vezes seguidas (evita combate travado).
- Empate de VEL: jogador age primeiro.
- UI 100% procedural (sem prefabs/cenas novas) para não depender de serialização de cena feita sem Editor.
- Assembly separado `AmazoniaRPG.V010` para isolar do protótipo; arquivos existentes intocados.

### Não feito / pendente
- Compilação, Play, build, testes automatizados (Unity Test Framework não está no manifest).
- Cena `DemoV010.unity` e `.meta` dos scripts (devem ser gerados pelo Editor).
- Assets 3D originais, Cinemachine, URP, VFX, áudio.
