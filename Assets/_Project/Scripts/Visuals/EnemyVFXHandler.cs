using System.Collections;
using TowerDefensePrototype.Gameplay;
using UnityEngine;
using UnityEngine.Serialization;

namespace TowerDefensePrototype.Visuals
{
    public sealed class EnemyVFXHandler : MonoBehaviour
    {
        [FormerlySerializedAs("targetRenderers")]
        [SerializeField] private Renderer[] _targetRenderers;
        [FormerlySerializedAs("hitFlashDuration")]
        [SerializeField] private float _hitFlashDuration = 0.08f;
        [FormerlySerializedAs("hitFlashColor")]
        [SerializeField] private Color _hitFlashColor = Color.white;
        [FormerlySerializedAs("deathEffectDuration")]
        [SerializeField] private float _deathEffectDuration = 0.55f;
        [FormerlySerializedAs("deathLiftDistance")]
        [SerializeField] private float _deathLiftDistance = 0.45f;
        [FormerlySerializedAs("deathSpinAngle")]
        [SerializeField] private float _deathSpinAngle = 180f;
        [FormerlySerializedAs("deathTintColor")]
        [SerializeField] private Color _deathTintColor = new(1f, 0.35f, 0.2f);

        private Color[] _baseColors;
        private Coroutine _flashRoutine;
        private Coroutine _deathRoutine;
        private Enemy _enemy;

        private void Awake()
        {
            if (_enemy == null)
            {
                _enemy = GetComponent<Enemy>();
            }

            if (_targetRenderers == null || _targetRenderers.Length == 0)
            {
                _targetRenderers = GetComponentsInChildren<Renderer>();
            }

            _baseColors = new Color[_targetRenderers.Length];
            for (int i = 0; i < _targetRenderers.Length; i++)
            {
                _baseColors[i] = _targetRenderers[i].material.color;
            }
        }

        private void OnEnable()
        {
            if (_enemy == null)
            {
                return;
            }

            _enemy.Damaged += HandleDamaged;
            _enemy.Died += HandleDied;
        }

        private void OnDisable()
        {
            if (_enemy == null)
            {
                return;
            }

            _enemy.Damaged -= HandleDamaged;
            _enemy.Died -= HandleDied;
        }

        private void HandleDamaged(Enemy damagedEnemy)
        {
            if (_flashRoutine != null)
            {
                StopCoroutine(_flashRoutine);
            }

            _flashRoutine = StartCoroutine(HitFlashRoutine());
        }

        private void HandleDied(Enemy deadEnemy)
        {
            if (_flashRoutine != null)
            {
                StopCoroutine(_flashRoutine);
                _flashRoutine = null;
            }

            if (_deathRoutine != null)
            {
                StopCoroutine(_deathRoutine);
            }

            _deathRoutine = StartCoroutine(DeathEffectRoutine());
        }

        private IEnumerator HitFlashRoutine()
        {
            SetColor(_hitFlashColor);
            yield return new WaitForSeconds(_hitFlashDuration);
            RestoreBaseColors();
            _flashRoutine = null;
        }

        private IEnumerator DeathEffectRoutine()
        {
            Vector3 startScale = transform.localScale;
            Vector3 startPosition = transform.position;
            Quaternion startRotation = transform.rotation;
            float elapsed = 0f;
            float duration = Mathf.Max(0.05f, _deathEffectDuration);

            SetColor(_deathTintColor);
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float normalizedTime = Mathf.Clamp01(elapsed / duration);
                float scaleT = normalizedTime * normalizedTime;
                float liftT = Mathf.Sin(normalizedTime * Mathf.PI * 0.5f);

                transform.position = startPosition + (Vector3.up * _deathLiftDistance * liftT);
                transform.rotation = startRotation * Quaternion.Euler(0f, _deathSpinAngle * normalizedTime, 0f);
                transform.localScale = Vector3.Lerp(startScale, Vector3.zero, scaleT);
                yield return null;
            }

            transform.localScale = Vector3.zero;
            _deathRoutine = null;
        }

        private void SetColor(Color color)
        {
            for (int i = 0; i < _targetRenderers.Length; i++)
            {
                _targetRenderers[i].material.color = color;
            }
        }

        private void RestoreBaseColors()
        {
            for (int i = 0; i < _targetRenderers.Length; i++)
            {
                _targetRenderers[i].material.color = _baseColors[i];
            }
        }
    }
}
