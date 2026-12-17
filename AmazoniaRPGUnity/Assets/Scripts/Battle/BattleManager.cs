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
            if (attackButton != null) attackButton.onClick.AddListener(OnAttackClicked);
            if (restartButton != null) restartButton.onClick.AddListener(RestartBattle);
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
            for (int i = 0; i < names.Length; i++)
            {
                Vector3 pos = root != null ? root.position : Vector3.zero;
                pos += new Vector3((i - 1.5f) * 1.8f, 0f, 0f);
                GameObject go;
                if (prefab != null)
                {
                    go = Instantiate(prefab, pos, Quaternion.identity, root);
                    // Face the opposing side for readability.
                    go.transform.rotation = Quaternion.Euler(0, isHero ? 0f : 180f, 0);
                    // Ensure consistent scale (some imported prefabs may vary).
                    if (go.transform.localScale == Vector3.zero) go.transform.localScale = Vector3.one;
                }
                else
                {
                    go = GameObject.CreatePrimitive(isHero ? PrimitiveType.Capsule : PrimitiveType.Cube);
                    go.transform.SetParent(root, true);
                    go.transform.position = pos;
                    go.transform.localScale = isHero ? new Vector3(0.8f, 1f, 0.8f) : new Vector3(0.9f, 0.9f, 0.9f);
                    var r = go.GetComponent<Renderer>();
                    if (r != null) r.material.color = isHero ? new Color(0.2f, 0.6f, 1f) : new Color(0.9f, 0.3f, 0.2f);
                }
                go.name = (isHero ? "H_" : "E_") + names[i];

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
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void RefreshHp()
        {
            if (hpText == null) return;
            string h = string.Join("  ", heroes.Where(x => x != null).Select(x => $"{x.DisplayName}:{Mathf.Max(0, x.Hp)}/{x.MaxHp}"));
            string e = string.Join("  ", enemies.Where(x => x != null).Select(x => $"{x.DisplayName}:{Mathf.Max(0, x.Hp)}/{x.MaxHp}"));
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
