using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace AmazoniaRPG.V010
{
    /// <summary>
    /// Ponto de entrada da demo v0.1.0. Cria EventSystem, câmera, UI e sistemas,
    /// carrega o save e controla o fluxo Menu → Combate → Resultados → Menu.
    /// Uso: adicione a um GameObject vazio em qualquer cena OU salve uma cena vazia
    /// com o nome "DemoV010" (o bootstrap é criado automaticamente ao dar Play).
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        public const string AutoBootSceneName = "DemoV010";

        public static GameBootstrap Instance { get; private set; }

        public PlayerProgress Progress { get; private set; }
        public SaveService Saves { get; private set; }

        private MainMenuUI _menu;
        private BattleHUD _hud;
        private ResultsPanel _results;
        private BattleStateMachine _battle;
        private BattlePresenter _presenter;
        private CameraController _camera;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoBoot()
        {
            if (SceneManager.GetActiveScene().name != AutoBootSceneName) return;
            if (FindFirstObjectByType<GameBootstrap>() != null) return;
            new GameObject("GameBootstrap_V010").AddComponent<GameBootstrap>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;

            EnsureEventSystem();
            Saves = new SaveService();

            _camera = AddChild<CameraController>("Camera");
            _camera.Init();
            _presenter = AddChild<BattlePresenter>("Presenter");
            _battle = AddChild<BattleStateMachine>("BattleStateMachine");
            _hud = AddChild<BattleHUD>("BattleHUD");
            _results = AddChild<ResultsPanel>("ResultsPanel");
            _menu = AddChild<MainMenuUI>("MainMenu");

            _hud.Build();
            _hud.SetVisible(false);
            _results.Build();
            _menu.Build();

            _menu.OnPlay += StartNewGame;
            _menu.OnContinue += ContinueGame;
            _results.OnRetry += StartBattle;
            _results.OnBackToMenu += ShowMenu;
            _battle.OnBattleEnded += HandleBattleEnded;

            Debug.Log($"[GameBootstrap] Demo v0.1.0 iniciada. Save: {Saves.FilePath}");
        }

        private void Start() => ShowMenu();

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private T AddChild<T>(string name) where T : Component
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            return go.AddComponent<T>();
        }

        private static void EnsureEventSystem()
        {
            if (FindFirstObjectByType<EventSystem>() != null) return;
            // O projeto usa o Input Manager clássico (activeInputHandler = 0).
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }

        // ---------------- Fluxo ----------------

        public void ShowMenu()
        {
            _battle.Stop();
            _presenter.Clear();
            _hud.SetVisible(false);
            _results.Hide();
            var saved = Saves.Load();
            _menu.Show(saved != null, saved != null ? PlayerProgress.FromSaveData(saved) : null);
        }

        private void StartNewGame()
        {
            Progress = PlayerProgress.NewGame();
            StartBattle();
        }

        private void ContinueGame()
        {
            var saved = Saves.Load();
            if (saved == null) { Debug.LogWarning("[GameBootstrap] Nenhum save válido; iniciando novo jogo."); }
            Progress = PlayerProgress.FromSaveData(saved);
            StartBattle();
        }

        public void StartBattle()
        {
            if (Progress == null) Progress = PlayerProgress.NewGame();
            _menu.Hide();
            _results.Hide();
            _presenter.BuildArena();
            _camera.SetBattleView(true);
            _hud.SetVisible(true);
            var klara = CombatUnit.CreateKlara(Progress.Level);
            var enemy = CombatUnit.CreateEspectroDoIgapo();
            _battle.Begin(klara, enemy, _hud, _presenter, _camera);
        }

        private void HandleBattleEnded(bool victory, int rounds)
        {
            var reward = RewardService.Apply(Progress, RewardService.Calculate(victory, rounds));
            bool saved = Saves.Save(Progress.ToSaveData());
            _hud.SetActionsInteractable(false);
            _results.Show(reward, Progress, saved);
        }
    }
}
