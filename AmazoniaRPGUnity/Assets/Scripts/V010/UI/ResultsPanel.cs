using System;
using UnityEngine;
using UnityEngine.UI;

namespace AmazoniaRPG.V010
{
    /// <summary>Tela de resultado (vitória/derrota) com recompensas e progresso.</summary>
    public class ResultsPanel : MonoBehaviour
    {
        public event Action OnRetry;
        public event Action OnBackToMenu;

        private Canvas _canvas;
        private Text _title, _body;

        public void Build()
        {
            if (_canvas != null) return;
            _canvas = UIFactory.CreateCanvas("Results_Canvas", 20);
            _canvas.transform.SetParent(transform, false);
            var dim = UIFactory.CreatePanel("Dim", _canvas.transform, new Color(0f, 0f, 0f, 0.6f), Vector2.zero, Vector2.one);
            var box = UIFactory.CreatePanel("Box", dim.transform, new Color(0.06f, 0.12f, 0.08f, 0.95f), new Vector2(0.3f, 0.2f), new Vector2(0.7f, 0.8f));
            _title = UIFactory.CreateText("Title", box.transform, "", 64, new Vector2(0.05f, 0.75f), new Vector2(0.95f, 0.95f));
            _body = UIFactory.CreateText("Body", box.transform, "", 32, new Vector2(0.08f, 0.28f), new Vector2(0.92f, 0.74f), TextAnchor.UpperCenter);
            UIFactory.CreateButton("Retry", box.transform, "Lutar de novo", new Color(1f, 0.82f, 0.3f),
                new Vector2(0.08f, 0.06f), new Vector2(0.48f, 0.2f), () => OnRetry?.Invoke());
            UIFactory.CreateButton("Menu", box.transform, "Menu principal", new Color(0.8f, 0.8f, 0.8f),
                new Vector2(0.52f, 0.06f), new Vector2(0.92f, 0.2f), () => OnBackToMenu?.Invoke());
            Hide();
        }

        public void Show(BattleReward reward, PlayerProgress progress, bool saved)
        {
            Build();
            _title.text = reward.Victory ? "VITÓRIA!" : "DERROTA";
            _title.color = reward.Victory ? new Color(1f, 0.85f, 0.3f) : new Color(0.9f, 0.35f, 0.35f);
            string lvl = reward.LevelsGained > 0 ? $"\n<b>Subiu para o nível {reward.NewLevel}!</b>" : "";
            _body.supportRichText = true;
            _body.text =
                $"+{reward.Gold} ouro   +{reward.Acai} açaí   +{reward.Xp} XP{lvl}\n\n" +
                $"Nível {progress.Level}  —  XP {progress.Xp}/{progress.XpToNextLevel}\n" +
                $"Ouro: {progress.Gold}   Açaí: {progress.Acai}\n" +
                $"Vitórias: {progress.BattlesWon}   Derrotas: {progress.BattlesLost}\n\n" +
                (saved ? "Progresso salvo." : "<color=#ff8080>Falha ao salvar o progresso.</color>");
            _canvas.gameObject.SetActive(true);
        }

        public void Hide() { if (_canvas != null) _canvas.gameObject.SetActive(false); }
    }
}
