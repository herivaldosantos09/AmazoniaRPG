using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace AmazoniaRPG.Battle
{
    public class BattleManager : MonoBehaviour
    {
        [Header("Prefabs / Layout")]
        public GameObject heroPrefab;
        public GameObject enemyPrefab;
        public Transform heroesRoot;
        public Transform enemiesRoot;
        public Text statusText;
        public Text hpText;
        public Button attackButton;
        public Button restartButton;

        private readonly List<BattleUnit> heroes = new List<BattleUnit>();
        private readonly List<BattleUnit> enemies = new List<BattleUnit>();
        private bool battleOver = false;
        private bool busy = false;

        private void Start()
        {
            if (attackButton != null)
            {
                attackButton.onClick.RemoveListener(OnAttackClicked);
                attackButton.onClick.AddListener(OnAttackClicked);
            }
            if (restartButton != null)
            {
                restartButton.onClick.RemoveListener(RestartBattle);
                restartButton.onClick.AddListener(RestartBattle);
            }
            SetupBattle();
        }

        public void SetupBattle()
        {
            StopAllCoroutines();
            ClearUnits(heroes, heroesRoot);
            ClearUnits(enemies, enemiesRoot);
            heroes.Clear();
            enemies.Clear();
            battleOver = false;
            busy = false;

            SpawnSide(heroes, heroesRoot, heroPrefab, true, new[] { "Guardiao", "Arqueira", "Lutador", "Curandeira" });
            SpawnSide(enemies, enemiesRoot, enemyPrefab, false, new[] { "Cacador 1", "Cacador 2", "Sentinela", "Capataz" });

            SetStatus("Sua vez: clique em Atacar. (Protótipo Bloco 1 - teste de regressão obrigatório antes de marcar pronto)");
            SetButtons(true);
            RefreshHp();
        }

        private void SpawnSide(List<BattleUnit> list, Transform root, GameObject prefab, bool isHero, string[] names)
        {
            if (names == null) return;
            for (int i = 0; i < names.Length; i++)
            {
                Vector3 slotPos = (root != null ? root.position : Vector3.zero) + new Vector3((i - 1.5f) * 1.8f, 0f, 0f);
                GameObject go;
                if (prefab != null)
                {
                    go = Instantiate(prefab, slotPos, Quaternion.identity, root);
                    go.name = (isHero ? "H_" : "E_") + names[i];
                    NormalizeSpawnedUnit(go, slotPos, isHero);
                }
                else
                {
                    go = GameObject.CreatePrimitive(isHero ? PrimitiveType.Capsule : PrimitiveType.Cube);
                    go.name = (isHero ? "H_" : "E_") + names[i];
                    go.transform.SetParent(root, true);
                    go.transform.position = slotPos;
                    go.transform.rotation = Quaternion.Euler(0f, isHero ? 0f : 180f, 0f);
                    go.transform.localScale = isHero ? new Vector3(0.8f, 1f, 0.8f) : new Vector3(0.9f, 0.9f, 0.9f);
                    var r = go.GetComponent<Renderer>();
                    if (r != null) r.material.color = isHero ? new Color(0.2f, 0.6f, 1f) : new Color(0.9f, 0.3f, 0.2f);
                }

                var unit = go.GetComponent<BattleUnit>();
                if (unit == null) unit = go.AddComponent<BattleUnit>();
                unit.DisplayName = names[i];
                unit.IsHero = isHero;
                unit.MaxHp = isHero ? 24 : 18;
                unit.Hp = unit.MaxHp;
                unit.AttackPower = isHero ? 6 : 5;
                list.Add(unit);
            }
        }

        private static void NormalizeSpawnedUnit(GameObject go, Vector3 slotPos, bool isHero)
        {
            if (go == null) return;
            // Encara o lado oposto: heróis olham para +Z (inimigos), inimigos para -Z (heróis).
            go.transform.rotation = Quaternion.Euler(0f, isHero ? 0f : 180f, 0f);

            // Ajusta escala e altura com base no tamanho real do prefab importado.
            var bounds = GetWorldBounds(go);
            float height = bounds.size.y;
            if (height > 0.01f)
            {
                float targetHeight = 1.8f;
                float scale = targetHeight / height;
                // Evita explosões/miniaturas absurdas caso o asset venha fora do padrão.
                scale = Mathf.Clamp(scale, 0.2f, 3.0f);
                go.transform.localScale = go.transform.localScale * scale;
                bounds = GetWorldBounds(go);
            }
            else
            {
                // Fallback seguro quando não há renderer (asset vazio/inesperado).
                if (go.transform.localScale == Vector3.zero) go.transform.localScale = Vector3.one;
                bounds = GetWorldBounds(go);
            }

            // Coloca o "pé" do modelo no chão (y=0 do slot) e centraliza em X/Z no slot.
            Vector3 pos = go.transform.position;
            if (bounds.size.sqrMagnitude > 0.0001f)
            {
                float lift = slotPos.y - bounds.min.y;
                pos += new Vector3(slotPos.x - bounds.center.x, lift, slotPos.z - bounds.center.z);
            }
            else
            {
                pos = slotPos;
            }
            go.transform.position = pos;
        }

        private static Bounds GetWorldBounds(GameObject go)
        {
            var renderers = go.GetComponentsInChildren<Renderer>();
            bool has = false;
            Bounds b = new Bounds(go.transform.position, Vector3.zero);
            for (int i = 0; i < renderers.Length; i++)
            {
                var r = renderers[i];
                if (r == null) continue;
                if (!has) { b = r.bounds; has = true; }
                else b.Encapsulate(r.bounds);
            }
            return b;
        }

        private void ClearUnits(List<BattleUnit> list, Transform root)
        {
            if (root != null)
            {
                for (int i = root.childCount - 1; i >= 0; i--) Destroy(root.GetChild(i).gameObject);
            }
            foreach (var u in list) { if (u != null) Destroy(u.gameObject); }
        }

        public void OnAttackClicked()
        {
            if (battleOver || busy) return;
            StartCoroutine(PlayerTurn());
        }

        private IEnumerator PlayerTurn()
        {
            busy = true;
            SetButtons(false);

            var livingHeroes = heroes.Where(h => h != null && h.IsAlive).ToList();
            var livingEnemies = enemies.Where(e => e != null && e.IsAlive).ToList();
            if (livingHeroes.Count == 0 || livingEnemies.Count == 0) { EndBattle(); yield break; }

            var attacker = livingHeroes[Random.Range(0, livingHeroes.Count)];
            var target = livingEnemies[Random.Range(0, livingEnemies.Count)];
            int dmg = attacker.RollAttack();
            target.TakeDamage(dmg);
            SetStatus($"{attacker.DisplayName} atacou {target.DisplayName} e causou {dmg} de dano.");
            RefreshHp();

            yield return new WaitForSeconds(0.5f);

            if (enemies.All(e => e == null || !e.IsAlive))
            {
                Victory();
                yield break;
            }

            SetStatus("Turno dos inimigos...");
            yield return new WaitForSeconds(0.6f);
            yield return StartCoroutine(EnemyTurn());
        }

        private IEnumerator EnemyTurn()
        {
            var livingEnemies = enemies.Where(e => e != null && e.IsAlive).ToList();
            foreach (var enemy in livingEnemies)
            {
                var livingHeroes = heroes.Where(h => h != null && h.IsAlive).ToList();
                if (livingHeroes.Count == 0) break;
                var target = livingHeroes[Random.Range(0, livingHeroes.Count)];
                int dmg = enemy.RollAttack();
                target.TakeDamage(dmg);
                SetStatus($"{enemy.DisplayName} atacou {target.DisplayName} e causou {dmg} de dano.");
                RefreshHp();
                yield return new WaitForSeconds(0.45f);
                if (heroes.All(h => h == null || !h.IsAlive)) { Defeat(); yield break; }
            }

            if (!battleOver)
            {
                SetStatus("Sua vez: clique em Atacar.");
                SetButtons(true);
                busy = false;
            }
        }

        private void Victory()
        {
            battleOver = true;
            busy = false;
            SetStatus("Vitoria! Todos os inimigos foram derrotados.");
            SetButtons(false, true);
        }

        private void Defeat()
        {
            battleOver = true;
            busy = false;
            SetStatus("Derrota... seus herois cairam.");
            SetButtons(false, true);
        }

        private void EndBattle()
        {
            if (heroes.All(h => h == null || !h.IsAlive)) Defeat();
            else if (enemies.All(e => e == null || !e.IsAlive)) Victory();
        }

        public void RestartBattle()
        {
            var scene = SceneManager.GetActiveScene();
            if (scene.IsValid() && !string.IsNullOrEmpty(scene.name))
                SceneManager.LoadScene(scene.name);
            else
                SceneManager.LoadScene(scene.buildIndex);
        }

        private void RefreshHp()
        {
            if (hpText == null) return;
            string h = string.Join("\n", heroes.Where(x => x != null).Select(x => $"{x.DisplayName}: {Mathf.Max(0, x.Hp)}/{x.MaxHp}{(x.IsAlive ? "" : " (caido)")}"));
            string e = string.Join("\n", enemies.Where(x => x != null).Select(x => $"{x.DisplayName}: {Mathf.Max(0, x.Hp)}/{x.MaxHp}{(x.IsAlive ? "" : " (caido)")}"));
            hpText.text = "HEROIS\n" + h + "\n\nINIMIGOS\n" + e;
        }

        private void SetStatus(string msg) { if (statusText != null) statusText.text = msg; Debug.Log("[Battle] " + msg); }

        private void SetButtons(bool attackEnabled, bool restartEnabled = true)
        {
            if (attackButton != null) attackButton.interactable = attackEnabled;
            if (restartButton != null) restartButton.interactable = restartEnabled;
        }
    }
}
