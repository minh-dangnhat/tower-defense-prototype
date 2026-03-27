using TowerDefensePrototype.Gameplay;
using UnityEngine;

namespace TowerDefensePrototype.Combat
{
    public sealed class DirectProjectile : ProjectileBase
    {
        protected override void OnHit(Enemy enemy, Vector3 hitPoint)
        {
            if (enemy == null)
            {
                return;
            }

            enemy.ApplyDamage(Damage);
        }
    }
}
