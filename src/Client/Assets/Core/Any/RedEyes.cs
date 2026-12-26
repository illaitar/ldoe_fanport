// PORTED_CLASS: Assets.Core.Any.RedEyes
using Assets.Core.Game;
using Extensions;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Any
{
    public class RedEyes : ControllerBase
    {
        [Space]
        public string FollowTransformName = "M_head_1_jnt";
        [Space]
        public TrailRenderer LeftTrails;
        public TrailRenderer RightTrails;
        private float _trailTime;
        private Transform _followTransform;
        private CharacterController _controller;
        private int _framesToInit;

        // PORTED_RVA: 0x532411c
        public void Init(CharacterController controller)
        {
            _controller = controller;
            _trailTime = LeftTrails.time;
            LeftTrails.enabled = false;
            RightTrails.enabled = false;
            _framesToInit = 0;
            _followTransform = _controller.CharacterContainer.Transfrom.FindObject(FollowTransformName);
            Follow();
        }

        // PORTED_RVA: 0x5324238
        private void LateUpdate()
        {
            if (!LeftTrails.enabled && _framesToInit++ > 1)
            {
                LeftTrails.enabled = true;
                RightTrails.enabled = true;
            }

            Follow();
            if (_controller.CurrentSpeed > 0.1f)
            {
                TrailReduce(0f, 0.03f);
            }
            else
            {
                TrailAdd(_trailTime, 0.01f);
            }
        }

        // PORTED_RVA: 0x53241bc
        private void Follow()
        {
            CachedTransform.position = _followTransform.position;
            CachedTransform.rotation = _followTransform.rotation;
        }

        // PORTED_RVA: 0x532439c
        private void TrailAdd(float timeMax, float delta)
        {
            if (LeftTrails.time < timeMax && RightTrails.time < timeMax)
            {
                LeftTrails.time += delta;
                RightTrails.time += delta;
            }
        }

        // PORTED_RVA: 0x53242ec
        private void TrailReduce(float timeMin, float delta)
        {
            if (LeftTrails.time > timeMin && RightTrails.time > timeMin)
            {
                LeftTrails.time -= delta;
                RightTrails.time -= delta;
            }
        }

        // PORTED_RVA: 0x532444c
        public override void Dispose()
        {
            CachedGo.SetSafeActive(false);
        }

        // PORTED_RVA: 0x5324468
        public RedEyes()
        {
        }
    }
}
