// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapPoint.GlobalMapHordePointContainer
using Assets.Core.Models.TsNow;
using UnityEngine;

namespace Assets.Core.Game.GlobalMap.GlobalMapPoint
{
    public class GlobalMapHordePointContainer : GlobalMapEventPointContainer
    {
        [SerializeField]
        private LineRenderer _line;

        [SerializeField]
        protected Transform _point3d;

        private Vector3 _startPosition;

        private Vector3 _targetPosition;

        private Vector3 _currentPosition;

        private bool _moving;

        private float _distance;

        private float _speed;

        // PORTED_RVA: 0x4856f8c
        public Transform Point3d => _point3d;

        // PORTED_RVA: 0x4856f94
        public void StartMove(ITsNow tsNow, Vector3 startPosition, Vector3 targetPosition, float wayTime)
        {
            _startPosition = startPosition;
            _targetPosition = targetPosition;
            _distance = Vector3.Distance(_startPosition, _targetPosition);
            _speed = _distance / wayTime;
            _currentPosition = Vector3.Lerp(_targetPosition, _startPosition, (float)CalculateTime(tsNow) / wayTime);
            _point3d.position = _currentPosition;
            _moving = true;
            _line.enabled = true;
        }

        // PORTED_RVA: 0x48570d4
        protected override void OnUpdate()
        {
            if (!_moving)
            {
                return;
            }
            _currentPosition = Vector3.MoveTowards(_currentPosition, _targetPosition, _speed * Time.deltaTime);
            _point3d.position = _currentPosition;
            _followPoint.UpdatePoint(_currentPosition);
            if (!_timerRunning)
            {
                _moving = false;
                _line.enabled = false;
            }
            else
            {
                _line.SetPosition(0, _currentPosition + Vector3.up * 0.15f);
                _line.SetPosition(1, _targetPosition + Vector3.up * 0.15f);
            }
        }

        // PORTED_RVA: 0x48572c0
        public GlobalMapHordePointContainer()
        {
        }
    }
}
