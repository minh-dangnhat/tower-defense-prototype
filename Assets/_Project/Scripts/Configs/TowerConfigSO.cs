using UnityEngine;
using UnityEngine.Serialization;

namespace TowerDefensePrototype.Configs
{
    [CreateAssetMenu(fileName = "TowerConfig", menuName = "Tower Defense/Tower Config")]
    public sealed class TowerConfigSO : ScriptableObject
    {
        [FormerlySerializedAs("damage")]
        [Min(1f)]
        [SerializeField] private float _damage = 2f;
        [FormerlySerializedAs("range")]
        [Min(0.5f)]
        [SerializeField] private float _range = 6f;
        [FormerlySerializedAs("fireRate")]
        [Min(0.2f)]
        [SerializeField] private float _fireRate = 1f;
        [FormerlySerializedAs("splashRadius")]
        [Min(0f)]
        [SerializeField] private float _splashRadius = 0f;
        [FormerlySerializedAs("targetCount")]
        [Min(1)]
        [SerializeField] private int _targetCount = 1;
        [FormerlySerializedAs("projectileSpeed")]
        [Min(1f)]
        [SerializeField] private float _projectileSpeed = 14f;

        public float Damage => _damage;
        public float Range => _range;
        public float FireRate => _fireRate;
        public float SplashRadius => _splashRadius;
        public int TargetCount => _targetCount;
        public float ProjectileSpeed => _projectileSpeed;
    }
}
