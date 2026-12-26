// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Dpad.SyncDpadProducer
using Models.Maths;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.Dpad
{
    public class SyncDpadProducer : AbstractDpadProducer
    {
        private readonly float _minDpadOffset;
        private bool _changed;
        private Vector2D _dir;
        private bool _isStopped;
        private readonly SyncFollowController _followController;

        // PORTED_RVA: 0x4cea07c
        // PORTED_RVA: 0x4cea118
        public event DpadProducerHandler Changed;

        // PORTED_RVA: 0x4cea7b4
        public bool IsStopped => _isStopped;

        // PORTED_RVA: 0x4cea1b4
        public SyncDpadProducer(SyncFollowController followController)
        {
            _minDpadOffset = 0.01f;
            _isStopped = true;
            _followController = followController;
        }

        // PORTED_RVA: 0x4cea1fc
        public override void Add(Vector2 dpadDir, float speed)
        {
            if (!IsEnable)
            {
                return;
            }

            _isStopped = false;
            Vector3 direction = Quaternion.Euler(0f, 45f, 0f) * new Vector3(dpadDir.x, 0f, dpadDir.y);
            SetDirection(new Vector2D(direction.x, direction.z) * Mathf.Clamp01(speed));
        }

        // PORTED_RVA: 0x4cea308
        public override void Disable()
        {
            _followController.State = FollowState.Stopped;
            Stop();
            base.Disable();
        }

        // PORTED_RVA: 0x4cea33c
        public override void Reset()
        {
        }

        // PORTED_RVA: 0x4cea340
        public override void Stop()
        {
            if (IsEnable && !_isStopped)
            {
                SetDirection(Vector2D.Zero);
            }
        }

        // PORTED_RVA: 0x4cea2f8
        private void SetDirection(Vector2D direction)
        {
            _dir = direction;
            _changed = true;
        }

        // PORTED_RVA: 0x4cea3b8
        public void Update()
        {
            if (_changed)
            {
                _changed = false;
                _followController.State = FollowState.Stopped;
                CallChanged(_dir, true);
                return;
            }

            if (IsEnable && _followController.GetPosition(out Vector2D dir))
            {
                CallChanged(dir, false);
            }
        }

        // PORTED_RVA: 0x4cea450
        private void CallChanged(Vector2D dpadDir, bool manual)
        {
            _isStopped = Mathf.Abs(dpadDir.x) < _minDpadOffset && Mathf.Abs(dpadDir.y) < _minDpadOffset;
            Changed?.Invoke(dpadDir, manual);
        }
    }
}
