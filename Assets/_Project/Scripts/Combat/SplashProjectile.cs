using System.Collections.Generic;
using TowerDefensePrototype.Core;
using TowerDefensePrototype.Gameplay;
using UnityEngine;
using UnityEngine.Serialization;

namespace TowerDefensePrototype.Combat
{
    public sealed class SplashProjectile : ProjectileBase
    {
        [Min(0f)]
        [FormerlySerializedAs("splashRadius")]
        [SerializeField] private float _splashRadius = 1.5f;

        public void Launch(Enemy targetEnemy, float appliedDamage, float projectileSpeed, float appliedSplashRadius)
        {
            _splashRadius = Mathf.Max(0f, appliedSplashRadius);
            base.Launch(targetEnemy, appliedDamage, projectileSpeed);
        }

        protected override void OnHit(Enemy enemy, Vector3 hitPoint)
        {
            IReadOnlyList<Enemy> enemies = EnemyRegistry.Enemies;
            float splashSqr = _splashRadius * _splashRadius;

            for (int i = 0; i < enemies.Count; i++)
            {
                Enemy candidate = enemies[i];
                if (candidate == null || !candidate.IsAlive)
                {
                    continue;
                }

                if ((candidate.transform.position - hitPoint).sqrMagnitude > splashSqr)
                {
                    continue;
                }

                candidate.ApplyDamage(Damage);
            }
        }
    }
}
