using System;
using UnityEngine;
using UnityEngine.UI;

namespace AmazoniaRPG.V010
{
    /// <summary>Menu principal: Jogar (novo jogo), Continuar (carrega save) e Sair.</summary>
    public class MainMenuUI : MonoBehaviour
    {
        public event Action OnPlay;
        public event Action OnContinue;

        private Canvas _canvas;
        private Button _continueBtn;
        private Text _info;

        public void Build()
        {
            if (_canvas != null) return;
            _canvas = UIFactory.CreateCanvas("MainMenu_Canvas", 30);
            _canvas.transform.SetParent(transform, false);
            var bg = UIFactory.CreatePanel("Background", _canvas.transform, new Color(0.03f, 0.1f, 0.06f, 0.92f), Vector2.zero, Vector2.one);
            var title = UIFactory.CreateText("Title", bg.transform, "Klara, a Guardiã da Amazônia", 72, new Vector2(0.1f, 0.68f), new Vector2(0.9f, 0.85f));
            title.color = new Color(1f, 0.85f, 0.35f);
            UIFactory.CreateText("Subtitle", bg.transform, "Demo v0.1.0 — Combate por turnos", 32, new Vector2(0.1f, 0.6f), new Vector2(0.9f, 0.68f));

            UIFactory.CreateButton("Play", bg.transform, "Jogar", new Color(0.45f, 0.9f, 0.5f),
                new Vector2(0.4f, 0.45f), new Vector2(0.6f, 0.53f), () => OnPlay?.Invoke(), 34);
            _continueBtn = UIFactory.CreateButton("Continue", bg.transform, "Continuar", new Color(1f, 0.82f, 0.3f),
                new Vector2(0.4f, 0.35f), new Vector2(0.6f, 0.43f), () => OnContinue?.Invoke(), 34);
            UIFactory.CreateButton("Quit", bg.transform, "Sair", new Color(0.8f, 0.8f, 0.8f),
                new Vector2(0.4f, 0.25f), new Vector2(0.6f, 0.33f), Quit, 34);
            _info = UIFactory.CreateText("Info", bg.transform, "", 26, new Vector2(0.1f, 0.12f), new Vector2(0.9f, 0.2f));
        }

        /// <summary>Habilita "Continuar" se houver save e mostra um resumo dele.</summary>
        public void Show(bool hasSave, PlayerProgress savedProgress)
        {
            Build();
            _continueBtn.interactable = hasSave;
            _info.text = hasSave && savedProgress != null
                ? $"Save: nível {savedProgress.Level} · {savedProgress.Gold} ouro · {savedProgress.Acai} açaí"
                : "Nenhum save encontrado. \"Jogar\" inicia um novo jogo.";
            _canvas.gameObject.SetActive(true);
        }

        public void Hide() { if (_canvas != null) _canvas.gameObject.SetActive(false); }

        private static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
