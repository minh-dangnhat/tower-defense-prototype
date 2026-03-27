using System;
using TowerDefensePrototype.Configs;
using TowerDefensePrototype.Core;
using UnityEngine;
using UnityEngine.Serialization;

namespace TowerDefensePrototype.Gameplay
{
    public sealed class Enemy : MonoBehaviour
    {
        [FormerlySerializedAs("config")]
        [SerializeField] private EnemyConfigSO _config;
        [FormerlySerializedAs("path")]
        [SerializeField] private WaypointPath _path;
        [FormerlySerializedAs("aimPointHeight")]
        [SerializeField] private float _aimPointHeight = 0.8f;
        [FormerlySerializedAs("deathDestroyDelay")]
        [SerializeField] private float _deathDestroyDelay = 0.75f;
        [FormerlySerializedAs("baseReachedDestroyDelay")]
        [SerializeField] private float _baseReachedDestroyDelay = 0.15f;

        private float _currentHealth;
        private int _nextWaypointIndex;
        private bool _isInitialized;
        private bool _isResolved;

        public event Action<Enemy> Damaged;
        public event Action<Enemy> Died;
        public event Action<Enemy, int> ReachedBase;

        public EnemyConfigSO Config => _config;
        public float CurrentHealth => _currentHealth;
        public float MaxHealth => _config == null ? 0f : _config.MaxHealth;
        public float HealthNormalized => MaxHealth <= Mathf.Epsilon ? 0f : _currentHealth / MaxHealth;
        public float Progress { get; private set; }
        public bool IsAlive => _isInitialized && !_isResolved && _currentHealth > 0f;
        public int ScoreValue => _config == null ? 0 : _config.ScoreValue;
        public Vector3 AimPoint => transform.position + (Vector3.up * _aimPointHeight);

        private void Start()
        {
            if (!_isInitialized && _config != null && _path != null)
            {
                Initialize(_path);
            }
        }

        private void Update()
        {
            if (!IsAlive)
            {
                return;
            }

            if (_path == null || _path.Count == 0)
            {
                return;
            }

            if (_nextWaypointIndex >= _path.Count)
            {
                ResolveReachedBase();
                return;
            }

            Vector3 previousPoint = _path.GetWaypointPosition(Mathf.Max(0, _nextWaypointIndex - 1));
            Vector3 targetPoint = _path.GetWaypointPosition(_nextWaypointIndex);
            float step = _config.MoveSpeed * Time.deltaTime;
            transform.position = Vector3.MoveTowards(transform.position, targetPoint, step);

            float segmentLength = Vector3.Distance(previousPoint, targetPoint);
            float segmentProgress = segmentLength <= Mathf.Epsilon
                ? 1f
                : 1f - (Vector3.Distance(transform.position, targetPoint) / segmentLength);
            Progress = Mathf.Max(0f, (_nextWaypointIndex - 1) + segmentProgress);

            if ((transform.position - targetPoint).sqrMagnitude > 0.0001f)
            {
                return;
            }

            _nextWaypointIndex++;

            if (_nextWaypointIndex >= _path.Count)
            {
                ResolveReachedBase();
            }
        }

        public void Initialize(WaypointPath waypointPath)
        {
            _path = waypointPath;

            if (_config == null || _path == null)
            {
                _isInitialized = false;
                return;
            }

            _currentHealth = _config.MaxHealth;
            _nextWaypointIndex = _path.Count > 1 ? 1 : 0;
            _isInitialized = true;
            _isResolved = false;
            Progress = 0f;
            transform.position = _path.GetSpawnPosition();

            EnemyRegistry.Register(this);
        }

        public void ApplyDamage(float damage)
        {
            if (!IsAlive || damage <= 0f)
            {
                return;
            }

            _currentHealth = Mathf.Max(0f, _currentHealth - damage);
            Damaged?.Invoke(this);

            if (_currentHealth > 0f)
            {
                return;
            }

            ResolveDeath();
        }

        private void ResolveDeath()
        {
            if (_isResolved)
            {
                return;
            }

            _isResolved = true;
            DisableColliders();
            EnemyRegistry.Unregister(this);
            Died?.Invoke(this);
            Destroy(gameObject, _deathDestroyDelay);
        }

        private void ResolveReachedBase()
        {
            if (_isResolved || _config == null)
            {
                return;
            }

            _isResolved = true;
            DisableColliders();
            EnemyRegistry.Unregister(this);
            ReachedBase?.Invoke(this, _config.BaseDamage);
            Destroy(gameObject, _baseReachedDestroyDelay);
        }

        private void DisableColliders()
        {
            Collider[] colliders = GetComponentsInChildren<Collider>();
            for (int i = 0; i < colliders.Length; i++)
            {
                colliders[i].enabled = false;
            }
        }

        private void OnDestroy()
        {
            EnemyRegistry.Unregister(this);
        }
    }
}
