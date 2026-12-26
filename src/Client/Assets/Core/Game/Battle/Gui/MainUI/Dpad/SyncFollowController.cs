// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Dpad.SyncFollowController
using Extensions;
using LdoeClient.Models.Battle;
using LdoeClient.Models.Battle.Entities;
using Models.Maths;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.Dpad
{
    public class SyncFollowController
    {
        private readonly ISpeedModel _speedModel;
        private readonly IMoveModel _moveModel;
        private Transform _target;
        private float _maxRange;
        private float _minRange;
        private FollowState _state;

        public FollowState State
        {
            // PORTED_RVA: 0x4cea900
            get => _state;
            // PORTED_RVA: 0x4cea908
            set => _state = value;
        }

        // PORTED_RVA: 0x4cea7bc
        public SyncFollowController(IPlayerEntityModel player)
        {
            _state = FollowState.Stopped;
            _speedModel = player.SpeedModel;
            _moveModel = player.MoveModel;
        }

        // PORTED_RVA: 0x4cea910
        public void SetTarget(Transform target, float maxRange, float minRange = 0f)
        {
            _target = target;
            _maxRange = maxRange;
            _minRange = minRange;
        }

        // PORTED_RVA: 0x4cea52c
        public bool GetPosition(out Vector2D vector)
        {
            if (_state == FollowState.IsStopProgress)
            {
                vector = Vector2D.Zero;
                _target = null;
                _state = FollowState.Stopped;
                return true;
            }

            if (_state != FollowState.Move)
            {
                vector = default;
                return false;
            }

            Vector2D diff = _target.position.ToVector2D() - _moveModel.Position;
            float distance = diff.Magnitude;
            Vector2D dir = diff.Normalized;
            if (distance < _minRange + 1f)
            {
                dir *= (distance - _minRange - 0.01f) / _speedModel.CurrentSpeed;
            }

            vector = dir;
            return true;
        }
    }
}
