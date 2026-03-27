using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace TowerDefensePrototype.Gameplay
{
    public sealed class WaypointPath : MonoBehaviour
    {
        [FormerlySerializedAs("waypoints")]
        [SerializeField] private List<Transform> _waypoints = new();
        [FormerlySerializedAs("gizmoColor")]
        [SerializeField] private Color _gizmoColor = new(0.1f, 0.9f, 0.9f);

        public int Count => _waypoints.Count;

        public Vector3 GetWaypointPosition(int index)
        {
            if (_waypoints.Count == 0)
            {
                return transform.position;
            }

            index = Mathf.Clamp(index, 0, _waypoints.Count - 1);
            return _waypoints[index].position;
        }

        public Vector3 GetSpawnPosition()
        {
            return GetWaypointPosition(0);
        }

        public Vector3 GetGoalPosition()
        {
            return GetWaypointPosition(Mathf.Max(0, _waypoints.Count - 1));
        }

        private void Reset()
        {
            RefreshFromChildren();
        }

        public void RefreshFromChildren()
        {
            _waypoints.Clear();

            for (int i = 0; i < transform.childCount; i++)
            {
                _waypoints.Add(transform.GetChild(i));
            }
        }

        private void OnDrawGizmos()
        {
            if (_waypoints.Count == 0)
            {
                return;
            }

            Gizmos.color = _gizmoColor;

            for (int i = 0; i < _waypoints.Count; i++)
            {
                Transform point = _waypoints[i];
                if (point == null)
                {
                    continue;
                }

                Gizmos.DrawSphere(point.position, 0.25f);

                if (i == _waypoints.Count - 1 || _waypoints[i + 1] == null)
                {
                    continue;
                }

                Gizmos.DrawLine(point.position, _waypoints[i + 1].position);
            }
        }
    }
}
