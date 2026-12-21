# Revisão estática — Demo v0.1.0 (Klara vs Espectro do Igapó)

Data: 2026-12-20 · Branch: feature/demo-v0.1.0-klara

## Ambiente
- Unity Editor: NÃO disponível no servidor. Compilador C# (dotnet/mcs/csc/mono): NÃO disponível.
- **Nada foi compilado nem executado.** Revisão feita por leitura manual dos 18 arquivos em `Assets/Scripts/V010/`.

## Projeto
- Unity 6000.3.30f1 (ProjectVersion.txt). `Packages/manifest.json`: `com.unity.ugui 2.0.0`; **sem URP instalado** (pipeline Built-in → material Standard dos placeholders funciona).
- Input: `activeInputHandler: 0` (Input Manager clássico) — compatível com `StandaloneInputModule` usado no GameBootstrap.
- asmdef `AmazoniaRPG.V010` referencia `UnityEngine.UI`. Scripts V010 ainda sem `.meta` (Unity gera ao abrir).
- Build Settings contém apenas `Assets/Scenes/BattlePrototype.unity` (protótipo antigo, scripts `Assets/Scripts/Battle/`).

## Resultado da análise
- Namespaces/usings: todos em `AmazoniaRPG.V010`; `Random`/`Object` resolvem para UnityEngine (sem `using System` conflitante).
- Nenhum tipo/método inexistente encontrado. APIs usadas existem no Unity 6: `FindFirstObjectByType`, `Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf")`, uGUI `Text/Button/Image/CanvasScaler`, `JsonUtility`.
- **Nenhuma correção de código foi necessária** pela leitura estática (risco residual: só o compilador do Unity confirma).

## Sistemas implementados
| Sistema | Arquivo |
|---|---|
| Início de batalha / fluxo Menu→Combate→Resultados | Boot/GameBootstrap.cs |
| Máquina de estados + loop de turnos (Klara↔Espectro por velocidade) | Combat/BattleStateMachine.cs, Core/TurnOrder.cs |
| Vitória/derrota | BattleStateMachine.EndRoutine → OnBattleEnded |
| IA do inimigo | Core/EnemyAI.cs |
| Fórmulas, energia, recarga | Core/CombatFormulas.cs, Core/CombatUnit.cs |
| Recompensas (ouro/açaí/XP) e nível | Progression/RewardService.cs, LevelUpService.cs |
| Save (JSON em persistentDataPath, escrita atômica — não PlayerPrefs) | Save/SaveService.cs |
| UI procedural (HUD, menu, resultados) | UI/*.cs |

Faltando: testes automatizados (nenhum EditMode/PlayMode test), cena `DemoV010.unity`, modelos 3D (placeholders de primitivas), áudio.

## Blockers para rodar no Editor
1. Criar a cena `Assets/Scenes/DemoV010.unity` (vazia) — o auto-boot só dispara se a cena ativa se chamar exatamente `DemoV010`. Alternativa: GameObject vazio + componente `GameBootstrap` em qualquer cena.
2. Não usar `BattlePrototype.unity` para a v0.1.0 (ela roda o protótipo antigo `AmazoniaRPG.Battle`).

## Passo a passo no Unity
1. Abrir `AmazoniaRPGUnity/` no Unity 6000.3.30f1; aguardar compilação; verificar Console sem erros.
2. File > New Scene (Empty) > salvar como `Assets/Scenes/DemoV010.unity`.
3. (Opcional) File > Build Profiles > adicionar DemoV010 no topo.
4. Play → menu "Jogar" → usar Ataque/Defesa/Lâmina Solar/Suprema até vencer/perder → tela de resultados → "Menu principal" → "Continuar" deve estar habilitado (save em `Application.persistentDataPath/amazonia_v010_save.json`).
