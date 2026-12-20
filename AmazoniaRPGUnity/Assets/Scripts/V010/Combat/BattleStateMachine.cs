using System;
using System.Collections;
using UnityEngine;

namespace AmazoniaRPG.V010
{
    /// <summary>Estados do combate da demo v0.1.0.</summary>
    public enum BattleState { Inicio, TurnoJogador, ExecutandoAcao, TurnoInimigo, Vitoria, Derrota }

    /// <summary>
    /// Máquina de estados do combate 1v1. Orquestra TurnOrder, CombatFormulas, EnemyAI,
    /// BattleHUD, BattlePresenter e CameraController. A lógica de regras fica nas classes puras.
    /// </summary>
    public class BattleStateMachine : MonoBehaviour
    {
        public event Action<BattleState> OnStateChanged;
        public event Action<ActionResult> OnActionResolved;
        /// <summary>(vitória, rodadas jogadas)</summary>
        public event Action<bool, int> OnBattleEnded;

        public BattleState State { get; private set; } = BattleState.Inicio;
        public CombatUnit Player { get; private set; }
        public CombatUnit Enemy { get; private set; }
        public int Round => _turnOrder != null ? _turnOrder.Round : 0;

        [SerializeField] private float introDelay = 1.2f;
        [SerializeField] private float enemyThinkDelay = 0.8f;
        [SerializeField] private float postActionDelay = 0.6f;

        private BattleHUD _hud;
        private BattlePresenter _presenter;
        private CameraController _camera;
        private TurnOrder _turnOrder;
        private EnemyAI _ai;
        private System.Random _rng;
        private bool _running;

        public void Begin(CombatUnit player, CombatUnit enemy, BattleHUD hud, BattlePresenter presenter,
                          CameraController cam, int? seed = null)
        {
            StopAllCoroutines();
            if (_hud != null) _hud.OnActionSelected -= HandlePlayerAction;

            Player = player ?? throw new ArgumentNullException(nameof(player));
            Enemy = enemy ?? throw new ArgumentNullException(nameof(enemy));
            _hud = hud;
            _presenter = presenter;
            _camera = cam;
            _turnOrder = new TurnOrder(new[] { player, enemy });
            _ai = new EnemyAI();
            _rng = seed.HasValue ? new System.Random(seed.Value) : new System.Random();
            _running = true;

            if (_hud != null)
            {
                _hud.Bind(player, enemy);
                _hud.OnActionSelected += HandlePlayerAction;
            }
            StartCoroutine(IntroRoutine());
        }

        public void Stop()
        {
            _running = false;
            StopAllCoroutines();
            if (_hud != null)
            {
                _hud.OnActionSelected -= HandlePlayerAction;
                _hud.SetActionsInteractable(false);
            }
        }

        private void OnDestroy() => Stop();

        private void SetState(BattleState s)
        {
            State = s;
            OnStateChanged?.Invoke(s);
        }

        private IEnumerator IntroRoutine()
        {
            SetState(BattleState.Inicio);
            _hud?.SetActionsInteractable(false);
            _hud?.SetTurnLabel("Início");
            _hud?.ShowMessage($"{Enemy.Name} emerge das águas escuras!");
            _camera?.SetBattleView();
            yield return new WaitForSeconds(introDelay);
            NextTurn();
        }

        private void NextTurn()
        {
            if (!_running) return;
            if (!Enemy.IsAlive) { StartCoroutine(EndRoutine(true)); return; }
            if (!Player.IsAlive) { StartCoroutine(EndRoutine(false)); return; }

            var unit = _turnOrder.Next();
            if (unit == null) { StartCoroutine(EndRoutine(Player.IsAlive)); return; }
            unit.BeginTurn();
            _hud?.Refresh();
            _camera?.FocusOn(unit.Side);

            if (unit.Side == CombatSide.Player)
            {
                SetState(BattleState.TurnoJogador);
                _hud?.SetTurnLabel($"Rodada {_turnOrder.Round} — Sua vez");
                _hud?.ShowMessage("Escolha uma ação.");
                _hud?.SetActionsInteractable(true);
            }
            else
            {
                StartCoroutine(EnemyTurnRoutine());
            }
        }

        /// <summary>Chamado pelo HUD (ou por testes) quando o jogador escolhe uma ação.</summary>
        public void HandlePlayerAction(ActionType action)
        {
            if (!_running || State != BattleState.TurnoJogador) return;
            if (!CombatFormulas.CanPerform(Player, action))
            {
                _hud?.ShowMessage($"{CombatFormulas.DisplayName(action)} indisponível.");
                return;
            }
            _hud?.SetActionsInteractable(false);
            StartCoroutine(ExecuteRoutine(Player, Enemy, action));
        }

        private IEnumerator EnemyTurnRoutine()
        {
            SetState(BattleState.TurnoInimigo);
            _hud?.SetActionsInteractable(false);
            _hud?.SetTurnLabel($"Rodada {_turnOrder.Round} — Inimigo");
            _hud?.ShowMessage($"{Enemy.Name} se prepara...");
            yield return new WaitForSeconds(enemyThinkDelay);
            var action = _ai.Decide(Enemy, Player);
            yield return ExecuteRoutine(Enemy, Player, action);
        }

        private IEnumerator ExecuteRoutine(CombatUnit actor, CombatUnit target, ActionType action)
        {
            SetState(BattleState.ExecutandoAcao);
            var result = CombatFormulas.Resolve(actor, target, action, _rng);
            if (!result.Valid)
            {
                // Fallback de segurança: ação inválida vira Ataque básico.
                result = CombatFormulas.Resolve(actor, target, ActionType.Attack, _rng);
            }
            actor.EndTurn();
            _hud?.ShowMessage(result.Message);
            OnActionResolved?.Invoke(result);

            if (_presenter != null) yield return _presenter.PlayAction(result, _camera);
            _hud?.Refresh();

            if (!target.IsAlive && _presenter != null) yield return _presenter.PlayDefeat(target.Side);
            yield return new WaitForSeconds(postActionDelay);
            NextTurn();
        }

        private IEnumerator EndRoutine(bool victory)
        {
            _running = false;
            SetState(victory ? BattleState.Vitoria : BattleState.Derrota);
            _hud?.SetActionsInteractable(false);
            _hud?.SetTurnLabel(victory ? "Vitória!" : "Derrota...");
            _hud?.ShowMessage(victory ? "A Guardiã protegeu o igapó!" : "Klara caiu... mas a floresta ainda espera.");
            _camera?.SetBattleView();
            if (_hud != null) _hud.OnActionSelected -= HandlePlayerAction;
            yield return new WaitForSeconds(1.2f);
            OnBattleEnded?.Invoke(victory, Mathf.Max(1, _turnOrder.Round));
        }
    }
}
