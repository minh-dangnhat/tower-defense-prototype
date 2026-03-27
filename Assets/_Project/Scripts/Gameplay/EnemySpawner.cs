using TowerDefensePrototype.Core;
using UnityEngine;
using UnityEngine.Serialization;

namespace TowerDefensePrototype.Gameplay
{
    public sealed class EnemySpawner : MonoBehaviour
    {
        [FormerlySerializedAs("enemyPrefab")]
        [SerializeField] private Enemy _enemyPrefab;
        [FormerlySerializedAs("path")]
        [SerializeField] private WaypointPath _path;
        [FormerlySerializedAs("baseTarget")]
        [SerializeField] private BaseTarget _baseTarget;
        [FormerlySerializedAs("gameStateController")]
        [SerializeField] private GameStateController _gameStateController;
        [FormerlySerializedAs("spawnInterval")]
        [Min(0.1f)]
        [SerializeField] private float _spawnInterval = 1.5f;
        [FormerlySerializedAs("spawnCount")]
        [Min(-1)]
        [SerializeField] private int _spawnCount = -1;
        [FormerlySerializedAs("initialDelay")]
        [Min(0f)]
        [SerializeField] private float _initialDelay = 0.5f;

        private float _timer;
        private int _spawnedEnemies;

        private void Awake()
        {
            if (_baseTarget == null)
            {
                _baseTarget = FindAnyObjectByType<BaseTarget>();
            }

            if (_gameStateController == null)
            {
                _gameStateController = FindAnyObjectByType<GameStateController>();
            }
        }

        private void OnEnable()
        {
            _timer = _spawnInterval - _initialDelay;
        }

        private void Update()
        {
            if (_enemyPrefab == null || _enemyPrefab.Config == null || _path == null)
            {
                return;
            }

            if (_gameStateController != null && _gameStateController.IsGameOver)
            {
                return;
            }

            if (_spawnCount >= 0 && _spawnedEnemies >= _spawnCount)
            {
                return;
            }

            _timer += Time.deltaTime;
            if (_timer < _spawnInterval)
            {
                return;
            }

            _timer = 0f;
            SpawnEnemy();
        }

        public void Configure(
            WaypointPath configuredPath,
            BaseTarget configuredBaseTarget,
            GameStateController configuredGameState,
            float configuredSpawnInterval,
            int configuredSpawnCount = -1,
            float configuredInitialDelay = 0.5f)
        {
            _path = configuredPath;
            _baseTarget = configuredBaseTarget;
            _gameStateController = configuredGameState;
            _spawnInterval = Mathf.Max(0.1f, configuredSpawnInterval);
            _spawnCount = configuredSpawnCount;
            _initialDelay = Mathf.Max(0f, configuredInitialDelay);
            _timer = _spawnInterval - _initialDelay;
        }

        public Enemy SpawnEnemy()
        {
            if (_enemyPrefab == null)
            {
                return null;
            }

            Enemy enemy = Instantiate(_enemyPrefab, transform.position, Quaternion.identity);

            enemy.Initialize(_path);
            enemy.Died += HandleEnemyDied;
            enemy.ReachedBase += HandleEnemyReachedBase;
            _spawnedEnemies++;
            return enemy;
        }

        private void HandleEnemyDied(Enemy enemy)
        {
            enemy.Died -= HandleEnemyDied;
            enemy.ReachedBase -= HandleEnemyReachedBase;

            if (_gameStateController == null)
            {
                return;
            }

            _gameStateController.AddScore(enemy.ScoreValue);
        }

        private void HandleEnemyReachedBase(Enemy enemy, int damage)
        {
            enemy.Died -= HandleEnemyDied;
            enemy.ReachedBase -= HandleEnemyReachedBase;

            if (_baseTarget == null)
            {
                return;
            }

            _baseTarget.HandleEnemyReachedBase(enemy, damage);
        }
    }
}
