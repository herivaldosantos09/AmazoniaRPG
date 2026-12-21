using System;
using UnityEngine;
using UnityEngine.UI;

namespace AmazoniaRPG.V010
{
    /// <summary>
    /// HUD de combate: barras de PV, medidor de Energia, indicador de turno,
    /// registro de mensagens e os 4 botões de ação. Construído por código em Build().
    /// </summary>
    public class BattleHUD : MonoBehaviour
    {
        public event Action<ActionType> OnActionSelected;

        private Canvas _canvas;
        private CombatUnit _player, _enemy;
        private RectTransform _playerHpFill, _enemyHpFill, _energyFill;
        private Text _playerHpText, _enemyHpText, _energyText, _turnText, _messageText, _playerName, _enemyName;
        private Button _attackBtn, _defendBtn, _specialBtn, _ultimateBtn;
        private bool _actionsEnabled;

        public void Build()
        {
            if (_canvas != null) return;
            _canvas = UIFactory.CreateCanvas("BattleHUD_Canvas", 10);
            _canvas.transform.SetParent(transform, false);
            var root = _canvas.transform;

            // Painel do jogador (canto superior esquerdo)
            var pp = UIFactory.CreatePanel("PlayerPanel", root, new Color(0.05f, 0.15f, 0.08f, 0.75f), new Vector2(0.02f, 0.82f), new Vector2(0.36f, 0.97f));
            _playerName = UIFactory.CreateText("Name", pp.transform, "Klara", 34, new Vector2(0.04f, 0.6f), new Vector2(0.96f, 0.98f), TextAnchor.MiddleLeft);
            _playerHpFill = UIFactory.CreateBar("HP", pp.transform, new Color(0.3f, 0.85f, 0.35f), new Vector2(0.04f, 0.32f), new Vector2(0.96f, 0.58f));
            _playerHpText = UIFactory.CreateText("HPText", _playerHpFill.parent, "", 24, Vector2.zero, Vector2.one);
            _energyFill = UIFactory.CreateBar("Energy", pp.transform, new Color(1f, 0.82f, 0.2f), new Vector2(0.04f, 0.06f), new Vector2(0.7f, 0.26f));
            _energyText = UIFactory.CreateText("EnergyText", pp.transform, "", 22, new Vector2(0.72f, 0.02f), new Vector2(0.98f, 0.3f), TextAnchor.MiddleLeft);

            // Painel do inimigo (canto superior direito)
            var ep = UIFactory.CreatePanel("EnemyPanel", root, new Color(0.12f, 0.05f, 0.15f, 0.75f), new Vector2(0.64f, 0.85f), new Vector2(0.98f, 0.97f));
            _enemyName = UIFactory.CreateText("Name", ep.transform, "Espectro do Igapó", 34, new Vector2(0.04f, 0.52f), new Vector2(0.96f, 0.98f), TextAnchor.MiddleRight);
            _enemyHpFill = UIFactory.CreateBar("HP", ep.transform, new Color(0.85f, 0.25f, 0.3f), new Vector2(0.04f, 0.1f), new Vector2(0.96f, 0.46f));
            _enemyHpText = UIFactory.CreateText("HPText", _enemyHpFill.parent, "", 24, Vector2.zero, Vector2.one);

            _turnText = UIFactory.CreateText("Turn", root, "", 36, new Vector2(0.38f, 0.9f), new Vector2(0.62f, 0.97f));
            _messageText = UIFactory.CreateText("Message", root, "", 30, new Vector2(0.15f, 0.2f), new Vector2(0.85f, 0.28f));

            // Botões de ação (parte inferior)
            var bar = UIFactory.CreatePanel("ActionBar", root, new Color(0f, 0f, 0f, 0.45f), new Vector2(0.1f, 0.03f), new Vector2(0.9f, 0.17f));
            _attackBtn = MakeActionButton(bar.transform, ActionType.Attack, 0);
            _defendBtn = MakeActionButton(bar.transform, ActionType.Defend, 1);
            _specialBtn = MakeActionButton(bar.transform, ActionType.Special, 2);
            _ultimateBtn = MakeActionButton(bar.transform, ActionType.Ultimate, 3);
            SetActionsInteractable(false);
        }

        private Button MakeActionButton(Transform parent, ActionType type, int index)
        {
            float w = 0.25f;
            var color = AbilityData.CreateDefault(type).uiColor;
            return UIFactory.CreateButton(type + "Button", parent, CombatFormulas.DisplayName(type), color,
                new Vector2(index * w + 0.01f, 0.1f), new Vector2((index + 1) * w - 0.01f, 0.9f),
                () => { if (_actionsEnabled) OnActionSelected?.Invoke(type); }, 28);
        }

        public void Bind(CombatUnit player, CombatUnit enemy)
        {
            Build();
            _player = player;
            _enemy = enemy;
            _playerName.text = player.Name;
            _enemyName.text = enemy.Name;
            ShowMessage("");
            Refresh();
        }

        public void Refresh()
        {
            if (_player == null || _enemy == null) return;
            UIFactory.SetBarFill(_playerHpFill, _player.HPPercent);
            UIFactory.SetBarFill(_enemyHpFill, _enemy.HPPercent);
            UIFactory.SetBarFill(_energyFill, (float)_player.Energy / CombatUnit.MaxEnergy);
            _playerHpText.text = $"PV {_player.HP}/{_player.MaxHP}" + (_player.IsDefending ? "  [DEF]" : "");
            _enemyHpText.text = $"PV {_enemy.HP}/{_enemy.MaxHP}" + (_enemy.IsDefending ? "  [DEF]" : "");
            _energyText.text = $"Energia {_player.Energy}/{CombatUnit.MaxEnergy}";
            UIFactory.SetButtonLabel(_specialBtn, _player.CanUseSpecial
                ? "Lâmina Solar" : $"Lâmina Solar ({_player.SpecialCooldown})");
            UIFactory.SetButtonLabel(_ultimateBtn, _player.CanUseUltimate
                ? "Julgamento da Guardiã" : $"Suprema ({_player.Energy}/{CombatUnit.MaxEnergy})");
            ApplyInteractable();
        }

        public void SetTurnLabel(string label) { if (_turnText != null) _turnText.text = label; }
        public void ShowMessage(string msg) { if (_messageText != null) _messageText.text = msg; }

        public void SetActionsInteractable(bool enabled)
        {
            _actionsEnabled = enabled;
            ApplyInteractable();
        }

        private void ApplyInteractable()
        {
            if (_attackBtn == null) return;
            _attackBtn.interactable = _actionsEnabled;
            _defendBtn.interactable = _actionsEnabled;
            _specialBtn.interactable = _actionsEnabled && _player != null && _player.CanUseSpecial;
            _ultimateBtn.interactable = _actionsEnabled && _player != null && _player.CanUseUltimate;
        }

        public void SetVisible(bool visible) { if (_canvas != null) _canvas.gameObject.SetActive(visible); }
    }
}
