using UnityEngine;
using UnityEngine.Serialization;

namespace TowerDefensePrototype.Configs
{
    [CreateAssetMenu(fileName = "EnemyConfig", menuName = "Tower Defense/Enemy Config")]
    public sealed class EnemyConfigSO : ScriptableObject
    {
        [FormerlySerializedAs("maxHealth")]
        [Min(1f)]
        [SerializeField] private float _maxHealth = 10f;
        [FormerlySerializedAs("moveSpeed")]
        [Min(0.1f)]
        [SerializeField] private float _moveSpeed = 2.5f;
        [FormerlySerializedAs("baseDamage")]
        [Min(1)]
        [SerializeField] private int _baseDamage = 1;
        [FormerlySerializedAs("scoreValue")]
        [Min(0)]
        [SerializeField] private int _scoreValue = 10;

        public float MaxHealth => _maxHealth;
        public float MoveSpeed => _moveSpeed;
        public int BaseDamage => _baseDamage;
        public int ScoreValue => _scoreValue;
    }
}
