using TowerDefensePrototype.Core;
using TowerDefensePrototype.Gameplay;
using UnityEngine;
using UnityEngine.Serialization;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace TowerDefensePrototype.Combat
{
    public sealed class EnemyClickDamageController : MonoBehaviour
    {
        [Min(1f)]
        [FormerlySerializedAs("clickDamage")]
        [SerializeField] private float _clickDamage = 3f;
        [FormerlySerializedAs("raycastLayers")]
        [SerializeField] private LayerMask _raycastLayers = ~0;
        [FormerlySerializedAs("targetCamera")]
        [SerializeField] private Camera _targetCamera;

        private GameStateController _gameStateController;

        private void Awake()
        {
            _gameStateController = FindAnyObjectByType<GameStateController>();
        }

        private void Update()
        {
            if (_gameStateController != null && _gameStateController.IsGameOver)
            {
                return;
            }

            if (!WasPrimaryClickPressedThisFrame())
            {
                return;
            }

            Camera cameraToUse = _targetCamera != null ? _targetCamera : Camera.main;
            if (cameraToUse == null)
            {
                return;
            }

            Ray ray = cameraToUse.ScreenPointToRay(GetPointerScreenPosition());
            if (!Physics.Raycast(ray, out RaycastHit hitInfo, 500f, _raycastLayers))
            {
                return;
            }

            Enemy enemy = hitInfo.collider.GetComponentInParent<Enemy>();
            if (enemy == null)
            {
                return;
            }

            enemy.ApplyDamage(_clickDamage);
        }

        private static bool WasPrimaryClickPressedThisFrame()
        {
#if ENABLE_INPUT_SYSTEM
            if (Mouse.current != null)
            {
                return Mouse.current.leftButton.wasPressedThisFrame;
            }
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetMouseButtonDown(0);
#else
            return false;
#endif
        }

        private static Vector3 GetPointerScreenPosition()
        {
#if ENABLE_INPUT_SYSTEM
            if (Mouse.current != null)
            {
                return Mouse.current.position.ReadValue();
            }
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
            return Input.mousePosition;
#else
            return Vector3.zero;
#endif
        }
    }
}
