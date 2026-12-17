using UnityEngine;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace AmazoniaRPG.Battle
{
    // Minimal bootstrap so the prototype can run even before manual scene wiring.
    // Creates camera, light, arena, units and UI at runtime if no BattleManager exists.
    public class BattleBootstrap : MonoBehaviour
    {
        private static int scenarioIndex = 0;
        private static readonly string[] ScenarioNames = { "Clareira da Feira das Aguas", "Trapiche do Rio", "Tenda de Mercado" };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureBattle()
        {
            if (FindObjectOfType<BattleManager>() != null) return;
            var sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            // Só auto-cria na cena de batalha/protótipo para não poluir outras cenas.
            if (!string.IsNullOrEmpty(sceneName) && sceneName.IndexOf("Battle", System.StringComparison.OrdinalIgnoreCase) < 0) return;

            var root = new GameObject("BattleBootstrapRuntime");
            var bootstrap = root.AddComponent<BattleBootstrap>();
            bootstrap.Build();
        }

        private void Build()
        {
            string scenario = ScenarioNames[Mathf.Clamp(scenarioIndex % ScenarioNames.Length, 0, ScenarioNames.Length - 1)];

            // Camera
            if (Camera.main == null)
            {
                var camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                var cam = camGo.AddComponent<Camera>();
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = scenario.Contains("Trapiche") ? new Color(0.45f, 0.7f, 0.85f) : new Color(0.55f, 0.75f, 0.55f);
                camGo.transform.position = new Vector3(0, 5.8f, -9.5f);
                camGo.transform.rotation = Quaternion.Euler(24f, 0f, 0f);
                camGo.AddComponent<AudioListener>();
            }

            // Light
            if (FindObjectOfType<Light>() == null)
            {
                var lightGo = new GameObject("Directional Light");
                var light = lightGo.AddComponent<Light>();
                light.type = LightType.Directional;
                light.intensity = scenario.Contains("Tenda") ? 0.95f : 1.15f;
                light.color = scenario.Contains("Feira") ? new Color(1f, 0.95f, 0.85f) : Color.white;
                lightGo.transform.rotation = Quaternion.Euler(50, -30, 0);
            }

            // Arena
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "ArenaGround";
            ground.transform.position = Vector3.zero;
            ground.transform.localScale = new Vector3(2.2f, 1f, 1.2f);
            var gr = ground.GetComponent<Renderer>();
            if (gr != null)
            {
                gr.material.color = scenario.Contains("Trapiche") ? new Color(0.45f, 0.35f, 0.22f)
                    : scenario.Contains("Tenda") ? new Color(0.5f, 0.38f, 0.25f)
                    : new Color(0.35f, 0.55f, 0.25f);
            }

            BuildScenarioProps(scenario);

            var heroesRoot = new GameObject("HeroesRoot").transform;
            heroesRoot.position = new Vector3(0f, 0f, -2.5f);
            var enemiesRoot = new GameObject("EnemiesRoot").transform;
            enemiesRoot.position = new Vector3(0f, 0f, 2.5f);

            // UI
            var canvasGo = new GameObject("BattleCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<UnityEngine.EventSystems.EventSystem>();
                es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }

            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");

            Text MakeText(string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax, int size, TextAnchor align, Color? color = null)
            {
                var go = new GameObject(name);
                go.transform.SetParent(canvasGo.transform, false);
                var t = go.AddComponent<Text>();
                t.font = font;
                t.fontSize = size;
                t.alignment = align;
                t.color = color ?? Color.white;
                t.horizontalOverflow = HorizontalWrapMode.Wrap;
                t.verticalOverflow = VerticalWrapMode.Overflow;
                t.supportRichText = false;
                var rt = t.rectTransform;
                rt.anchorMin = anchorMin; rt.anchorMax = anchorMax; rt.offsetMin = offsetMin; rt.offsetMax = offsetMax;
                return t;
            }

            Image MakePanel(string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax, Color color)
            {
                var go = new GameObject(name);
                go.transform.SetParent(canvasGo.transform, false);
                var img = go.AddComponent<Image>();
                img.color = color;
                var rt = go.GetComponent<RectTransform>();
                rt.anchorMin = anchorMin; rt.anchorMax = anchorMax; rt.offsetMin = offsetMin; rt.offsetMax = offsetMax;
                return img;
            }

            Button MakeButton(string name, string label, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
            {
                var go = new GameObject(name);
                go.transform.SetParent(canvasGo.transform, false);
                var img = go.AddComponent<Image>();
                img.color = new Color(0.15f, 0.15f, 0.15f, 0.90f);
                var btn = go.AddComponent<Button>();
                var colors = btn.colors;
                colors.highlightedColor = new Color(0.28f, 0.45f, 0.25f, 1f);
                colors.pressedColor = new Color(0.18f, 0.35f, 0.18f, 1f);
                colors.disabledColor = new Color(0.25f, 0.25f, 0.25f, 0.6f);
                btn.colors = colors;
                var txt = MakeText(name + "_Label", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, 20, TextAnchor.MiddleCenter);
                txt.transform.SetParent(go.transform, false);
                txt.text = label;
                var rt = go.GetComponent<RectTransform>();
                rt.anchorMin = anchorMin; rt.anchorMax = anchorMax; rt.offsetMin = offsetMin; rt.offsetMax = offsetMax;
                return btn;
            }

            MakePanel("TopBar", new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -95), new Vector2(0, 0), new Color(0f, 0f, 0f, 0.45f));
            var title = MakeText("Title", new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -48), new Vector2(0, -6), 30, TextAnchor.MiddleCenter);
            title.text = "Amazonia RPG - Primeira Batalha (4v4)";

            var subtitle = MakeText("Scenario", new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -86), new Vector2(0, -48), 18, TextAnchor.MiddleCenter);
            subtitle.text = "Cenario: " + scenario + "  |  clique em Trocar Cenario";

            MakePanel("HPPanel", new Vector2(0, 1), new Vector2(0, 1), new Vector2(10, -330), new Vector2(520, -100), new Color(0f, 0f, 0f, 0.35f));
            var hp = MakeText("HP", new Vector2(0, 1), new Vector2(0, 1), new Vector2(20, -322), new Vector2(510, -108), 17, TextAnchor.UpperLeft);
            hp.text = "HP";

            MakePanel("StatusPanel", new Vector2(0, 0), new Vector2(1, 0), new Vector2(120, 78), new Vector2(-120, 128), new Color(0f, 0f, 0f, 0.45f));
            var status = MakeText("Status", new Vector2(0, 0), new Vector2(1, 0), new Vector2(130, 82), new Vector2(-130, 124), 22, TextAnchor.MiddleCenter);
            status.text = "Preparando batalha...";

            var attackBtn = MakeButton("AttackButton", "Atacar", new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(-330, 18), new Vector2(-130, 68));
            var restartBtn = MakeButton("RestartButton", "Reiniciar", new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(-110, 18), new Vector2(110, 68));
            var scenarioBtn = MakeButton("ScenarioButton", "Trocar Cenario", new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(130, 18), new Vector2(360, 68));
            scenarioBtn.onClick.AddListener(() =>
            {
                scenarioIndex = (scenarioIndex + 1) % ScenarioNames.Length;
                var active = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
                UnityEngine.SceneManagement.SceneManager.LoadScene(active.name);
            });

            var managerGo = new GameObject("BattleManager");
            var manager = managerGo.AddComponent<BattleManager>();
            manager.heroesRoot = heroesRoot;
            manager.enemiesRoot = enemiesRoot;
            manager.statusText = status;
            manager.hpText = hp;
            manager.attackButton = attackBtn;
            manager.restartButton = restartBtn;

            // Use imported free assets when available (editor Play mode). Fallback: primitives.
            manager.heroPrefab = LoadAssetPrefab(
                "Assets/RPG Tiny Hero Duo/Prefab/MaleCharacterPBR.prefab",
                "Assets/RPG Tiny Hero Duo/Prefab/MaleCharacterPolyart.prefab");
            manager.enemyPrefab = LoadAssetPrefab(
                "Assets/RPG Tiny Hero Duo/Prefab/FemaleCharacterPBR.prefab",
                "Assets/RPG Tiny Hero Duo/Prefab/FemaleCharacterPolyart.prefab");

            // BattleManager.Start() will wire buttons and call SetupBattle().
        }

        private void BuildScenarioProps(string scenario)
        {
            // Try imported SimpleNaturePack prefabs first (editor). Fallback to primitives.
            GameObject tree = LoadAssetPrefab("Assets/SimpleNaturePack/Prefabs/Tree_01.prefab");
            GameObject tree2 = LoadAssetPrefab("Assets/SimpleNaturePack/Prefabs/Tree_04.prefab", "Assets/SimpleNaturePack/Prefabs/Tree_02.prefab");
            GameObject rock = LoadAssetPrefab("Assets/SimpleNaturePack/Prefabs/Rock_01.prefab");
            GameObject bush = LoadAssetPrefab("Assets/SimpleNaturePack/Prefabs/Bush_01.prefab");
            GameObject grass = LoadAssetPrefab("Assets/SimpleNaturePack/Prefabs/Grass_01.prefab");
            GameObject ground = LoadAssetPrefab("Assets/SimpleNaturePack/Prefabs/Ground_01.prefab");

            if (scenario.Contains("Trapiche"))
            {
                MakeProp(PrimitiveType.Cube, new Vector3(-4.5f, 0.25f, 0), new Vector3(1, 0.5f, 6), new Color(0.35f, 0.25f, 0.15f));
                MakeProp(PrimitiveType.Cube, new Vector3(4.5f, 0.25f, 0), new Vector3(1, 0.5f, 6), new Color(0.35f, 0.25f, 0.15f));
                MakeProp(PrimitiveType.Cube, new Vector3(0, -0.2f, 4.2f), new Vector3(8, 0.2f, 2.2f), new Color(0.2f, 0.45f, 0.75f));
                MakeProp(PrimitiveType.Cube, new Vector3(-3, 0.4f, 3.5f), new Vector3(0.8f, 0.8f, 0.8f), new Color(0.5f, 0.35f, 0.2f));
                PlaceNature(ground, new Vector3(0, -0.05f, 3.8f), new Vector3(1.2f, 0.5f, 0.8f));
                PlaceNature(rock, new Vector3(3.5f, 0, 3.2f), Vector3.one);
                PlaceNature(bush, new Vector3(-3.8f, 0, -3.5f), Vector3.one);
            }
            else if (scenario.Contains("Tenda"))
            {
                MakeProp(PrimitiveType.Cube, new Vector3(-4.8f, 1.2f, 0), new Vector3(0.2f, 2.4f, 6), new Color(0.6f, 0.2f, 0.2f));
                MakeProp(PrimitiveType.Cube, new Vector3(4.8f, 1.2f, 0), new Vector3(0.2f, 2.4f, 6), new Color(0.6f, 0.2f, 0.2f));
                MakeProp(PrimitiveType.Cube, new Vector3(0, 2.4f, 0), new Vector3(10, 0.2f, 6.2f), new Color(0.75f, 0.6f, 0.35f));
                MakeProp(PrimitiveType.Cube, new Vector3(3.2f, 0.4f, 3.2f), new Vector3(1.2f, 0.8f, 1.2f), new Color(0.55f, 0.4f, 0.2f));
                PlaceNature(rock, new Vector3(-3.5f, 0, 3.3f), Vector3.one * 0.8f);
                PlaceNature(bush, new Vector3(3.8f, 0, -3.2f), Vector3.one);
            }
            else // Clareira
            {
                // Keep simple primitive landmarks as fallback/readability, plus nature prefabs when available.
                MakeProp(PrimitiveType.Cylinder, new Vector3(-4.2f, 0.6f, 2.8f), new Vector3(0.6f, 0.6f, 0.6f), new Color(0.35f, 0.22f, 0.12f));
                MakeProp(PrimitiveType.Sphere, new Vector3(-4.2f, 1.6f, 2.8f), new Vector3(1.6f, 1.2f, 1.6f), new Color(0.2f, 0.5f, 0.2f));
                MakeProp(PrimitiveType.Cylinder, new Vector3(4.2f, 0.6f, -2.8f), new Vector3(0.6f, 0.6f, 0.6f), new Color(0.35f, 0.22f, 0.12f));
                MakeProp(PrimitiveType.Sphere, new Vector3(4.2f, 1.6f, -2.8f), new Vector3(1.6f, 1.2f, 1.6f), new Color(0.2f, 0.5f, 0.2f));
                PlaceNature(tree, new Vector3(-5.2f, 0, 1.5f), Vector3.one);
                PlaceNature(tree2, new Vector3(5.2f, 0, -1.5f), Vector3.one);
                PlaceNature(rock, new Vector3(3.6f, 0, 3.2f), Vector3.one);
                PlaceNature(bush, new Vector3(-3.2f, 0, -3.4f), Vector3.one);
                PlaceNature(grass, new Vector3(1.5f, 0, 3.8f), Vector3.one);
                PlaceNature(grass, new Vector3(-1.8f, 0, -3.6f), Vector3.one);
            }
        }

        private static void PlaceNature(GameObject prefab, Vector3 pos, Vector3 scale)
        {
            if (prefab == null) return;
            var go = Instantiate(prefab, pos, Quaternion.identity);
            go.name = "Nature_" + prefab.name;
            go.transform.localScale = scale;
        }

        private static GameObject LoadAssetPrefab(params string[] paths)
        {
#if UNITY_EDITOR
            foreach (var p in paths)
            {
                if (string.IsNullOrEmpty(p)) continue;
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(p);
                if (prefab != null) return prefab;
            }
#endif
            return null;
        }

        private static void MakeProp(PrimitiveType type, Vector3 pos, Vector3 scale, Color color)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = "Prop_" + type;
            go.transform.position = pos;
            go.transform.localScale = scale;
            var r = go.GetComponent<Renderer>();
            if (r != null) r.material.color = color;
        }
    }
}
