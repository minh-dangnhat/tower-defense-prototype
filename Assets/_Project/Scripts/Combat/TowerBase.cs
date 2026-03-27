using System.Collections.Generic;
using TowerDefensePrototype.Configs;
using TowerDefensePrototype.Core;
using TowerDefensePrototype.Gameplay;
using UnityEngine;
using UnityEngine.Serialization;

namespace TowerDefensePrototype.Combat
{
    public abstract class TowerBase : MonoBehaviour
    {
        [FormerlySerializedAs("config")]
        [SerializeField] private TowerConfigSO _config;
        [FormerlySerializedAs("firePoint")]
        [SerializeField] private Transform _firePoint;

        private readonly List<Enemy> _scanResults = new();
        private GameStateController _gameStateController;
        private float _cooldownTimer;

        protected TowerConfigSO Config => _config;
        protected Vector3 FirePosition => _firePoint == null ? transform.position + (Vector3.up * 1.1f) : _firePoint.position;

        protected virtual void Awake()
        {
            _gameStateController = FindAnyObjectByType<GameStateController>();
        }

        protected virtual void Update()
        {
            if (_config == null)
            {
                return;
            }

            if (_gameStateController != null && _gameStateController.IsGameOver)
            {
                return;
            }

            _cooldownTimer -= Time.deltaTime;
            if (_cooldownTimer > 0f)
            {
                return;
            }

            ScanEnemies(_scanResults);
            if (_scanResults.Count == 0)
            {
                return;
            }

            if (!TryAttack(_scanResults))
            {
                return;
            }

            _cooldownTimer = 1f / Mathf.Max(0.1f, _config.FireRate);
        }

        public void Configure(TowerConfigSO towerConfig, Transform optionalFirePoint = null)
        {
            _config = towerConfig;
            _firePoint = optionalFirePoint;
        }

        protected void AimAt(Vector3 targetPoint)
        {
            Vector3 flatDirection = targetPoint - transform.position;
            flatDirection.y = 0f;
            if (flatDirection.sqrMagnitude <= 0.001f)
            {
                return;
            }

            transform.rotation = Quaternion.LookRotation(flatDirection.normalized, Vector3.up);
        }

        protected abstract bool TryAttack(IReadOnlyList<Enemy> enemiesInRange);

        private void ScanEnemies(List<Enemy> results)
        {
            results.Clear();
            IReadOnlyList<Enemy> enemies = EnemyRegistry.Enemies;
            float rangeSqr = _config.Range * _config.Range;

            for (int i = 0; i < enemies.Count; i++)
            {
                Enemy enemy = enemies[i];
                if (enemy == null || !enemy.IsAlive)
                {
                    continue;
                }

                if ((enemy.transform.position - transform.position).sqrMagnitude > rangeSqr)
                {
                    continue;
                }

                results.Add(enemy);
            }

            results.Sort(static (left, right) => right.Progress.CompareTo(left.Progress));
        }

        private void OnDrawGizmosSelected()
        {
            if (_config == null)
            {
                return;
            }

            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, _config.Range);
        }
    }
}
