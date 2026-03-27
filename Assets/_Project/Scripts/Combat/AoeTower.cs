using System.Collections.Generic;
using TowerDefensePrototype.Gameplay;
using UnityEngine;
using UnityEngine.Serialization;

namespace TowerDefensePrototype.Combat
{
    public sealed class AoeTower : TowerBase
    {
        [FormerlySerializedAs("projectilePrefab")]
        [SerializeField] private SplashProjectile _projectilePrefab;

        protected override bool TryAttack(IReadOnlyList<Enemy> enemiesInRange)
        {
            if (Config == null || enemiesInRange.Count == 0)
            {
                return false;
            }

            Enemy primaryTarget = enemiesInRange[0];
            AimAt(primaryTarget.transform.position);

            if (_projectilePrefab == null)
            {
                return false;
            }

            SplashProjectile projectile = Instantiate(_projectilePrefab, FirePosition, Quaternion.identity);

            projectile.Launch(primaryTarget, Config.Damage, Config.ProjectileSpeed, Config.SplashRadius);
            return true;
        }
    }
}
