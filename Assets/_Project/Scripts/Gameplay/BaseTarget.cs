using TowerDefensePrototype.Core;
using UnityEngine;
using UnityEngine.Serialization;

namespace TowerDefensePrototype.Gameplay
{
    public sealed class BaseTarget : MonoBehaviour
    {
        [FormerlySerializedAs("gameStateController")]
        [SerializeField] private GameStateController _gameStateController;

        private void Awake()
        {
            if (_gameStateController == null)
            {
                _gameStateController = FindAnyObjectByType<GameStateController>();
            }
        }

        public void Initialize(GameStateController controller)
        {
            _gameStateController = controller;
        }

        public void HandleEnemyReachedBase(Enemy enemy, int damage)
        {
            ReceiveDamage(damage);
        }

        public void ReceiveDamage(int damage)
        {
            if (_gameStateController == null)
            {
                return;
            }

            _gameStateController.ApplyBaseDamage(damage);
        }
    }
}
