using System.Collections.Generic;
using UnityEngine;

namespace ZooWorld.Game
{
    public class SnakeTrailFollower : MonoBehaviour
    {
        [SerializeField] private Transform _head;
        [SerializeField] private Transform[] _segments;
        [SerializeField] private float _segmentSpacing = 0.65f;
        [SerializeField] private float _minRecordDistance = 0.02f;

        private readonly List<Vector3> _path = new();
        private Rigidbody[] _segmentBodies;
        private Vector3 _initialHeadLocalPosition;
        private Quaternion _initialHeadLocalRotation;
        private int _maxPathPoints;

        private void Awake()
        {
            _head.GetLocalPositionAndRotation(out _initialHeadLocalPosition, out _initialHeadLocalRotation);
            _segmentBodies = new Rigidbody[_segments.Length];
            for (int i = 0; i < _segments.Length; i++)
            {
                _segmentBodies[i] = _segments[i].GetComponent<Rigidbody>();
            }
            _maxPathPoints = Mathf.CeilToInt(_segments.Length * _segmentSpacing / _minRecordDistance) + 2;
        }

        private void OnEnable()
        {
            _head.SetLocalPositionAndRotation(_initialHeadLocalPosition, _initialHeadLocalRotation);

            _path.Clear();
            _path.Add(_head.position);
            _path.Add(_head.position - _head.forward * ((_segments.Length + 1) * _segmentSpacing));

            for (int i = 0; i < _segments.Length; i++)
            {
                _segmentBodies[i].position = SamplePath((i + 1) * _segmentSpacing);
                _segmentBodies[i].rotation = _head.rotation;
            }
        }

        private void FixedUpdate()
        {
            Vector3 headPosition = _head.position;
            if ((headPosition - _path[0]).sqrMagnitude >= _minRecordDistance * _minRecordDistance)
            {
                _path.Insert(0, headPosition);
                if (_path.Count > _maxPathPoints)
                {
                    _path.RemoveAt(_path.Count - 1);
                }
            }

            Vector3 ahead = headPosition;
            for (int i = 0; i < _segments.Length; i++)
            {
                Vector3 position = SamplePath((i + 1) * _segmentSpacing);
                Vector3 direction = ahead - position;
                direction.y = 0f;
                if (direction.sqrMagnitude > 0.0001f)
                {
                    _segmentBodies[i].MoveRotation(Quaternion.LookRotation(direction));
                }
                _segmentBodies[i].MovePosition(position);
                ahead = position;
            }
        }

        private Vector3 SamplePath(float distance)
        {
            float accumulated = 0f;
            for (int i = 1; i < _path.Count; i++)
            {
                float length = Vector3.Distance(_path[i - 1], _path[i]);
                if (accumulated + length >= distance)
                {
                    return Vector3.Lerp(_path[i - 1], _path[i], (distance - accumulated) / length);
                }
                accumulated += length;
            }
            return _path[_path.Count - 1];
        }
    }
}
