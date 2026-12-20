using System.Collections;
using UnityEngine;

namespace AmazoniaRPG.V010
{
    /// <summary>
    /// Apresentação visual do combate com placeholders procedurais (primitivas Unity):
    /// Klara = cápsula verde/dourada; Espectro do Igapó = cápsula + cubo arroxeados semitransparentes.
    /// Fornece corrotinas de animação simples (avanço, impacto, defesa, derrota).
    /// Será substituído pelos modelos 3D originais em etapa futura.
    /// </summary>
    public class BattlePresenter : MonoBehaviour
    {
        public static readonly Vector3 PlayerSpot = new Vector3(-2.5f, 0f, 0f);
        public static readonly Vector3 EnemySpot = new Vector3(2.5f, 0f, 0f);

        private GameObject _arenaRoot;
        private Transform _klara, _enemy;
        private Renderer[] _klaraRenderers, _enemyRenderers;
        private bool _enemyFloat;
        private Color _klaraColor = new Color(0.25f, 0.65f, 0.3f);
        private Color _enemyColor = new Color(0.45f, 0.3f, 0.6f);

        public Transform KlaraTransform => _klara;
        public Transform EnemyTransform => _enemy;

        public void BuildArena()
        {
            Clear();
            _arenaRoot = new GameObject("V010_Arena");

            var ground = CreatePrimitive(PrimitiveType.Cylinder, "Ground", _arenaRoot.transform, new Color(0.22f, 0.3f, 0.16f));
            ground.transform.localScale = new Vector3(12f, 0.05f, 8f);
            ground.transform.position = new Vector3(0f, -0.05f, 0f);

            var water = CreatePrimitive(PrimitiveType.Cube, "Igapo_Water", _arenaRoot.transform, new Color(0.1f, 0.2f, 0.25f));
            water.transform.localScale = new Vector3(30f, 0.02f, 30f);
            water.transform.position = new Vector3(0f, -0.12f, 0f);

            // Troncos placeholder ao fundo para dar profundidade
            for (int i = 0; i < 7; i++)
            {
                var trunk = CreatePrimitive(PrimitiveType.Cylinder, "Tree_" + i, _arenaRoot.transform, new Color(0.3f, 0.22f, 0.15f));
                float x = -9f + i * 3f;
                trunk.transform.position = new Vector3(x, 2.5f, 6f + (i % 2) * 1.5f);
                trunk.transform.localScale = new Vector3(0.6f, 2.5f + (i % 3) * 0.5f, 0.6f);
                var crown = CreatePrimitive(PrimitiveType.Sphere, "Crown_" + i, trunk.transform, new Color(0.12f, 0.35f, 0.15f));
                crown.transform.position = trunk.transform.position + Vector3.up * (trunk.transform.localScale.y + 0.6f);
                crown.transform.localScale = new Vector3(5f, 1.2f, 5f);
            }

            // Klara
            var klara = new GameObject("Klara_Placeholder");
            klara.transform.SetParent(_arenaRoot.transform, false);
            klara.transform.position = PlayerSpot;
            var kBody = CreatePrimitive(PrimitiveType.Capsule, "Body", klara.transform, _klaraColor);
            kBody.transform.localPosition = new Vector3(0f, 1f, 0f);
            var kBlade = CreatePrimitive(PrimitiveType.Cube, "SolarBlade", klara.transform, new Color(1f, 0.8f, 0.25f));
            kBlade.transform.localPosition = new Vector3(0.6f, 1.1f, 0f);
            kBlade.transform.localScale = new Vector3(0.12f, 1.1f, 0.12f);
            kBlade.transform.localRotation = Quaternion.Euler(0f, 0f, -25f);
            _klara = klara.transform;
            _klaraRenderers = klara.GetComponentsInChildren<Renderer>();

            // Espectro do Igapó
            var enemy = new GameObject("EspectroDoIgapo_Placeholder");
            enemy.transform.SetParent(_arenaRoot.transform, false);
            enemy.transform.position = EnemySpot;
            var eBody = CreatePrimitive(PrimitiveType.Capsule, "Body", enemy.transform, _enemyColor);
            eBody.transform.localPosition = new Vector3(0f, 1.3f, 0f);
            eBody.transform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
            var eHead = CreatePrimitive(PrimitiveType.Cube, "Mask", enemy.transform, new Color(0.75f, 0.85f, 0.9f));
            eHead.transform.localPosition = new Vector3(-0.35f, 2.3f, 0f);
            eHead.transform.localScale = new Vector3(0.5f, 0.5f, 0.6f);
            eHead.transform.localRotation = Quaternion.Euler(0f, 45f, 0f);
            _enemy = enemy.transform;
            _enemyRenderers = enemy.GetComponentsInChildren<Renderer>();

            _enemyFloat = true;
            EnsureLight();
        }

        public void Clear()
        {
            StopAllCoroutines();
            if (_arenaRoot != null) Destroy(_arenaRoot);
            _arenaRoot = null;
            _klara = _enemy = null;
        }

        private void Update()
        {
            // Flutuação leve do espectro (idle)
            if (_enemy != null && _enemyFloat)
            {
                var p = _enemy.position;
                p.y = EnemySpot.y + Mathf.Sin(Time.time * 2f) * 0.12f;
                _enemy.position = p;
            }
        }

        public Transform GetTransform(CombatSide side) => side == CombatSide.Player ? _klara : _enemy;

        /// <summary>Anima a ação de uma unidade e o impacto no alvo.</summary>
        public IEnumerator PlayAction(ActionResult result, CameraController cam)
        {
            if (!result.Valid || result.Actor == null) yield break;
            var actor = GetTransform(result.Actor.Side);
            var target = result.Target != null ? GetTransform(result.Target.Side) : null;
            if (actor == null) yield break;

            if (result.Action == ActionType.Defend)
            {
                yield return Flash(result.Actor.Side, new Color(0.4f, 0.7f, 1f), 0.4f);
                yield break;
            }

            Color glow = result.Action == ActionType.Ultimate ? new Color(0.5f, 1f, 0.55f)
                       : result.Action == ActionType.Special ? new Color(1f, 0.8f, 0.2f) : Color.white;
            if (result.Action != ActionType.Attack) yield return Flash(result.Actor.Side, glow, 0.35f);

            Vector3 start = actor.position;
            Vector3 dir = target != null ? (target.position - start).normalized : Vector3.right;
            Vector3 lunge = start + new Vector3(dir.x, 0f, dir.z) * 1.6f;
            yield return Move(actor, start, lunge, 0.15f);

            if (cam != null)
            {
                float strength = result.Action == ActionType.Ultimate ? 0.35f : result.Action == ActionType.Special ? 0.2f : 0.1f;
                cam.Shake(0.25f, strength);
            }
            if (result.Target != null)
            {
                StartCoroutine(Flash(result.Target.Side, new Color(1f, 0.2f, 0.2f), 0.25f));
            }
            yield return new WaitForSeconds(0.1f);
            yield return Move(actor, lunge, start, 0.2f);
        }

        /// <summary>Animação de derrota: a unidade afunda e encolhe.</summary>
        public IEnumerator PlayDefeat(CombatSide side)
        {
            var t = GetTransform(side);
            if (t == null) yield break;
            if (side == CombatSide.Enemy) _enemyFloat = false;
            Vector3 s0 = t.localScale, p0 = t.position;
            for (float e = 0f; e < 1f; e += Time.deltaTime)
            {
                if (t == null) yield break;
                t.localScale = Vector3.Lerp(s0, s0 * 0.2f, e);
                t.position = p0 + Vector3.down * e;
                yield return null;
            }
            if (t != null) t.gameObject.SetActive(false);
        }

        private IEnumerator Move(Transform t, Vector3 from, Vector3 to, float duration)
        {
            for (float e = 0f; e < duration; e += Time.deltaTime)
            {
                if (t == null) yield break;
                var p = Vector3.Lerp(from, to, Mathf.SmoothStep(0f, 1f, e / duration));
                p.y = t.position.y; // preserva a flutuação vertical
                t.position = p;
                yield return null;
            }
            if (t != null) { var p = to; p.y = t.position.y; t.position = p; }
        }

        private IEnumerator Flash(CombatSide side, Color color, float duration)
        {
            var renderers = side == CombatSide.Player ? _klaraRenderers : _enemyRenderers;
            if (renderers == null) yield break;
            var originals = new Color[renderers.Length];
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] == null) continue;
                originals[i] = renderers[i].material.color;
                renderers[i].material.color = color;
            }
            yield return new WaitForSeconds(duration);
            for (int i = 0; i < renderers.Length; i++)
                if (renderers[i] != null) renderers[i].material.color = originals[i];
        }

        private static GameObject CreatePrimitive(PrimitiveType type, string name, Transform parent, Color color)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            var col = go.GetComponent<Collider>();
            if (col != null) Destroy(col); // colisores não são usados no combate por turnos
            var r = go.GetComponent<Renderer>();
            if (r != null) r.material.color = color; // instancia o material padrão (Built-in: Standard)
            return go;
        }

        private void EnsureLight()
        {
            if (FindFirstObjectByType<Light>() != null) return;
            var lightGo = new GameObject("V010_KeyLight");
            lightGo.transform.SetParent(_arenaRoot.transform, false);
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
            light.shadows = LightShadows.Soft;
            lightGo.transform.rotation = Quaternion.Euler(45f, -30f, 0f);
        }
    }
}
