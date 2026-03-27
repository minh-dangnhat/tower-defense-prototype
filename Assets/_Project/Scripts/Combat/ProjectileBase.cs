using TowerDefensePrototype.Gameplay;
using UnityEngine;
using UnityEngine.Serialization;

namespace TowerDefensePrototype.Combat
{
    public abstract class ProjectileBase : MonoBehaviour
    {
        [Min(0.5f)]
        [FormerlySerializedAs("maxLifetime")]
        [SerializeField] private float _maxLifetime = 4f;

        private float _damage;
        private float _speed;
        private float _lifeTimer;
        private Enemy _target;
        private bool _isLaunched;

        protected float Damage => _damage;
        protected Enemy Target => _target;

        protected virtual void Update()
        {
            if (!_isLaunched)
            {
                return;
            }

            _lifeTimer += Time.deltaTime;
            if (_lifeTimer >= _maxLifetime)
            {
                Destroy(gameObject);
                return;
            }

            if (_target == null || !_target.IsAlive)
            {
                Destroy(gameObject);
                return;
            }

            Vector3 targetPoint = _target.AimPoint;
            Vector3 toTarget = targetPoint - transform.position;
            float travelDistance = _speed * Time.deltaTime;

            if (toTarget.sqrMagnitude <= travelDistance * travelDistance)
            {
                transform.position = targetPoint;
                OnHit(_target, targetPoint);
                Destroy(gameObject);
                return;
            }

            transform.position += toTarget.normalized * travelDistance;
            transform.forward = toTarget.normalized;
        }

        public void Launch(Enemy targetEnemy, float appliedDamage, float projectileSpeed)
        {
            _target = targetEnemy;
            _damage = appliedDamage;
            _speed = Mathf.Max(1f, projectileSpeed);
            _lifeTimer = 0f;
            _isLaunched = _target != null;
        }

        protected abstract void OnHit(Enemy enemy, Vector3 hitPoint);
    }
}
