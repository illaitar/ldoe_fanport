// PORTED_CLASS: Assets.Core.Game.Battle.Character.WitchCharacterController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Character
{
    public class WitchCharacterController : CharacterController
    {
        private const float StopAnimationSpeed = 0.1f;
        private const float PlayerDistance = 320f;
        private WitchCharacterContainer _container;
        private string _leftHandTrigger;
        private string _rightHandTrigger;
        private List<Vector3> _cutLeftHandForce;
        private List<Vector3> _cutRightHandForce;
        private bool _animate;
        private float _lightValue;

        // PORTED_RVA: 0x4bcb0fc
        protected override void OnInit()
        {
            _container = (WitchCharacterContainer)CharacterContainer;
            base.OnInit();
            _leftHandTrigger = _avatarViewDescription.ParamNode.GetString("left_hand_trigger", string.Empty);
            _rightHandTrigger = _avatarViewDescription.ParamNode.GetString("right_hand_trigger", string.Empty);
            _cutLeftHandForce = _avatarViewDescription.ParamNode.GetVector3List("cut_left_hand_force");
            _cutRightHandForce = _avatarViewDescription.ParamNode.GetVector3List("cut_right_hand_force");
            _battleController.Location.TriggerChanged += LocationOnTriggerChanged;
            LocationOnTriggerChanged(_leftHandTrigger, _battleController.Location.CheckTrigger(_leftHandTrigger));
            LocationOnTriggerChanged(_rightHandTrigger, _battleController.Location.CheckTrigger(_rightHandTrigger));
            _battleController.SunLightController.SunLightSystemDataToLerp = _container.SunLightSystemDataToLerp;
            _animate = true;
            _battleController.SunLightController.NeedLightLerp = true;
        }

        // PORTED_RVA: 0x4bcb4a8
        protected override void OnUpdate()
        {
            base.OnUpdate();
            if (!_animate)
            {
                return;
            }
            if (!IsDead)
            {
                float sqrDistance = (Model.Position - _manager.Player.Character.Position).sqrMagnitude;
                float t = Mathf.Clamp01(1f - sqrDistance / PlayerDistance);
                _battleController.SunLightController.LightLerpValue = _container.Curve.Evaluate(t);
            }
            else if (_battleController.SunLightController.LightLerpValue > 0f)
            {
                _battleController.SunLightController.LightLerpValue = Mathf.MoveTowards(
                    _battleController.SunLightController.LightLerpValue,
                    0f,
                    Time.deltaTime * StopAnimationSpeed);
            }
            else
            {
                StopAnimation();
            }
        }

        // PORTED_RVA: 0x4bcb3e4
        private void LocationOnTriggerChanged(string triggerid, bool value)
        {
            if (!value)
            {
                return;
            }
            if (triggerid == _leftHandTrigger)
            {
                _container.WitchAnimatorController.CutLeftHand(_cutLeftHandForce, Model.Rotation);
            }
            else if (triggerid == _rightHandTrigger)
            {
                _container.WitchAnimatorController.CutRightHand(_cutRightHandForce, Model.Rotation);
            }
        }

        // PORTED_RVA: 0x4bcb624
        private void StopAnimation()
        {
            _animate = false;
            if (_battleController != null)
            {
                _battleController.SunLightController.SunLightSystemDataToLerp = null;
                _battleController.SunLightController.LightLerpValue = 0f;
                _battleController.SunLightController.NeedLightLerp = false;
            }
        }

        // PORTED_RVA: 0x4bcb6c0
        public override void Dispose()
        {
            StopAnimation();
            if (_battleController != null)
            {
                _battleController.Location.TriggerChanged -= LocationOnTriggerChanged;
            }
            if (_container != null)
            {
                _container.WitchAnimatorController.DestroyHands();
            }
            base.Dispose();
        }

        // PORTED_RVA: 0x4bcb7e8
        public WitchCharacterController()
        {
        }
    }
}
