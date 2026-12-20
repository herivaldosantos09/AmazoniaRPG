# Demo v0.1.0 — "Klara, a Guardiã da Amazônia" — Especificação implementada

> Status: **código escrito, NÃO compilado e NÃO testado no Unity** (ambiente de desenvolvimento sem Unity).

## Escopo
Combate 1v1 por turnos: **Klara** vs **Espectro do Igapó**, com menu principal, tela de resultados, recompensas (ouro + açaí), XP/nível e save local em JSON.

## Atributos
| Unidade | PV | ATQ | DEF | VEL |
|---|---|---|---|---|
| Klara (nível 1) | 120 | 18 | 10 | 12 |
| Espectro do Igapó | 160 | 14 | 8 | 10 |

Bônus de Klara por nível acima do 1: +8 PV, +2 ATQ, +1 DEF, +1 VEL a cada 3 níveis (`LevelUpService`).

## Ações
| Ação | Efeito | Energia | Recarga |
|---|---|---|---|
| Ataque | Dano = ATQ × (1 ± 10%) − DEF_alvo × 0,5 (mín. 1) | +1 | — |
| Defesa | Próximo dano recebido −50% (expira no início do próximo turno próprio) | +1 | — |
| Lâmina Solar (Especial) | 180% do ATQ na fórmula | 0 | bloqueada nos 3 turnos próprios seguintes |
| Julgamento da Guardiã (Suprema) | 350% do ATQ na fórmula | consome 4 (máx. 4) | — |

Interpretação: o multiplicador incide sobre o ATQ antes de subtrair a defesa: `max(1, round(ATQ × mult × var − DEF × 0,5))`.

## Turnos
Ordem por VEL (maior primeiro); empate → jogador primeiro. Klara (12) age antes do Espectro (10). Rodada conta a cada volta completa.

## IA do inimigo (`EnemyAI`)
1. PV ≤ 30% e não defendeu no turno anterior → Defesa
2. Energia 4 → Suprema
3. Especial disponível → Especial
4. Senão → Ataque

## Estados (`BattleStateMachine`)
`Inicio → TurnoJogador | TurnoInimigo → ExecutandoAcao → … → Vitoria | Derrota`

## Recompensas (`RewardService`)
- Vitória: 50 ouro + 5 por rodada abaixo de 10, 3 açaí, 40 XP
- Derrota: 10 ouro, 0 açaí, 10 XP
- XP para subir: 100 × nível atual; nível máximo 10.

## Save (`SaveService`)
`Application.persistentDataPath/amazonia_v010_save.json` (JsonUtility, escrita atômica via `.tmp`). Salvo ao fim de cada batalha. "Jogar" inicia progresso novo (sobrescreve o save ao final da primeira batalha); "Continuar" carrega o save.

## Visual
Placeholders procedurais (cápsulas/cubos/cilindros, shader Standard do Built-in RP). Sem URP, sem Cinemachine. UI uGUI construída por código.
