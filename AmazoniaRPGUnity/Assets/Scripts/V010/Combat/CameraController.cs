using UnityEngine;

namespace AmazoniaRPG.V010
{
    /// <summary>
    /// Câmera básica de combate (placeholder até a integração com Cinemachine):
    /// enquadramento lateral elevado, foco suave no lado ativo e tremor de impacto.
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        [SerializeField] private Vector3 battleOffset = new Vector3(0f, 3.2f, -8.5f);
        [SerializeField] private Vector3 lookTarget = new Vector3(0f, 1.2f, 0f);
        [SerializeField] private float followSharpness = 4f;

        private Camera _cam;
        private Vector3 _focus;
        private float _shakeTime, _shakeDuration, _shakeStrength;

        public Camera Camera => _cam;

        public void Init()
        {
            _cam = Camera.main;
            if (_cam == null)
            {
                var go = new GameObject("Main Camera");
                go.tag = "MainCamera";
                _cam = go.AddComponent<Camera>();
                go.AddComponent<AudioListener>();
            }
            _cam.fieldOfView = 50f;
            _cam.clearFlags = CameraClearFlags.SolidColor;
            _cam.backgroundColor = new Color(0.08f, 0.14f, 0.12f);
            SetBattleView(true);
        }

        /// <summary>Enquadra a arena inteira. snap = posiciona instantaneamente.</summary>
        public void SetBattleView(bool snap = false)
        {
            _focus = lookTarget;
            if (snap && _cam != null)
            {
                _cam.transform.position = _focus + battleOffset;
                _cam.transform.LookAt(_focus);
            }
        }

        /// <summary>Desloca levemente o foco em direção ao lado que está agindo.</summary>
        public void FocusOn(CombatSide side)
        {
            float x = side == CombatSide.Player ? BattlePresenter.PlayerSpot.x : BattlePresenter.EnemySpot.x;
            _focus = new Vector3(x * 0.3f, lookTarget.y, lookTarget.z);
        }

        public void Shake(float duration, float strength)
        {
            _shakeDuration = Mathf.Max(0.01f, duration);
            _shakeTime = _shakeDuration;
            _shakeStrength = strength;
        }

        private void LateUpdate()
        {
            if (_cam == null) return;
            float k = 1f - Mathf.Exp(-followSharpness * Time.deltaTime);
            Vector3 desired = _focus + battleOffset;
            Vector3 pos = Vector3.Lerp(_cam.transform.position, desired, k);
            _cam.transform.position = pos;
            _cam.transform.LookAt(_focus);

            if (_shakeTime > 0f)
            {
                _shakeTime -= Time.deltaTime;
                float s = _shakeStrength * (_shakeTime / _shakeDuration);
                _cam.transform.position = pos + (Vector3)(Random.insideUnitCircle * s);
            }
        }
    }
}
