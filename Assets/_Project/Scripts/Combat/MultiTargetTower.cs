using System.Collections.Generic;
using TowerDefensePrototype.Gameplay;
using UnityEngine;
using UnityEngine.Serialization;

namespace TowerDefensePrototype.Combat
{
    public sealed class MultiTargetTower : TowerBase
    {
        [FormerlySerializedAs("projectilePrefab")]
        [SerializeField] private DirectProjectile _projectilePrefab;

        protected override bool TryAttack(IReadOnlyList<Enemy> enemiesInRange)
        {
            if (Config == null || enemiesInRange.Count == 0)
            {
                return false;
            }

            int shotCount = Mathf.Min(Mathf.Max(1, Config.TargetCount), enemiesInRange.Count);
            AimAt(enemiesInRange[0].transform.position);

            if (_projectilePrefab == null)
            {
                return false;
            }

            for (int i = 0; i < shotCount; i++)
            {
                DirectProjectile projectile = Instantiate(_projectilePrefab, FirePosition, Quaternion.identity);
                projectile.Launch(enemiesInRange[i], Config.Damage, Config.ProjectileSpeed);
            }

            return true;
        }
    }
}
