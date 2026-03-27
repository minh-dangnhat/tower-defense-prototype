using System.Collections.Generic;
using TowerDefensePrototype.Gameplay;

namespace TowerDefensePrototype.Core
{
    public static class EnemyRegistry
    {
        private static readonly List<Enemy> _activeEnemies = new();

        public static IReadOnlyList<Enemy> Enemies => _activeEnemies;

        public static void Register(Enemy enemy)
        {
            if (enemy == null || _activeEnemies.Contains(enemy))
            {
                return;
            }

            _activeEnemies.Add(enemy);
        }

        public static void Unregister(Enemy enemy)
        {
            if (enemy == null)
            {
                return;
            }

            _activeEnemies.Remove(enemy);
        }

        public static void Clear()
        {
            _activeEnemies.Clear();
        }
    }
}
