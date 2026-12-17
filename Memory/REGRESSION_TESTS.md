# Testes de regressao

Regra: nenhum teste e marcado como aprovado sem execucao real.
Regra permanente: preservar o que funciona, corrigir o que quebra, documentar o que foi aprendido, testar cada alteracao, evoluir a cada versao.

## Checklist Bloco 1 (batalha 3D jogavel)
- [ ] Projeto Unity abre sem erro de compilacao.
- [ ] Cena BattlePrototype carrega.
- [ ] 4 herois e 4 inimigos aparecem na tela.
- [ ] Botao/acao de ataque causa dano.
- [ ] Vida/HP atualiza na interface.
- [ ] Turno passa corretamente (herois -> inimigos).
- [ ] Vitoria aparece quando inimigos chegam a 0.
- [ ] Derrota aparece quando herois chegam a 0.
- [ ] Botao Reiniciar/Trocar Cenario funciona.
- [ ] Console sem erro critico novo.

## Evidencias
- 2026-12-17: prototipo criado (scripts + cena). Nao executado. Pendente.
- 2026-12-18: codigo atualizado para usar prefabs importados (RPG Tiny Hero Duo + SimpleNaturePack) com fallback + ajuste de altura dos roots (y=0) + asmdef/UGUI para compilacao.
- 2026-12-18 (A2-Gameplay): normalizacao de prefabs (altura ~1.8m, pe no chao, facing), UI com CanvasScaler/paineis, robustez (listeners idempotentes, restart por nome). Checagem batch Unity 6000.3.30f1: sem erros CS no log. **Nao executado Play no Editor.** Pendente.
- Resultado: PENDENTE
- Falhas conhecidas: nenhuma confirmada (sem teste real).

## Evidencia pendente (Play Unity)
- Passo 1: Abrir cena Assets/Scenes/BattlePrototype.unity no Unity Editor
- Passo 2: Pressionar Play no Unity Editor
- Passo 3: Atacar 3x (botao Atacar) e confirmar dano/HP/turno alternando
- Passo 4: Confirmar vitoria quando inimigos chegam a 0 PV
- Passo 5: Clicar Reiniciar e confirmar reset
- Passo 6: Clicar Trocar Cenario e confirmar novo cenario carrega
- Passo 7: Perder a batalha (herois em 0) e confirmar tela de derrota
- Passo 8: Verificar console: sem erros criticos novos / sem NullReference
