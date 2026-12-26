// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.RotateThenApplyEffectLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Effects;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class RotateThenApplyEffectLocationAction : DelayLocationAction<RotateThenApplyEffectLocationActionDescription>
    {
        private float _startYaw;
        private float _targetYaw;

        // PORTED_RVA: 0x4598330
        public RotateThenApplyEffectLocationAction(
            RotateThenApplyEffectLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45983a8
        protected override void OnInit()
        {
            base.OnInit();
            _startYaw = _character.Rotation.y;
            _targetYaw = GetTargetRotation(_target).y + Description.RotationOffset.y;
        }

        // PORTED_RVA: 0x45985dc
        public override void Update(double deltaTime)
        {
            base.Update(deltaTime);
            if (CurrentStatus == LocationActionStatus.Complete || Description.Duration <= 0f)
            {
                return;
            }

            float yaw = Mathf.LerpAngle(_startYaw, _targetYaw, (float)Progress);
            _character.SetRotation(new Vector3(0f, yaw, 0f), true);
        }

        // PORTED_RVA: 0x459871c
        protected override void Completed()
        {
            base.Completed();
            if (Progress < 1d && Description.Duration > 0f)
            {
                return;
            }

            _character.SetRotation(new Vector3(0f, _targetYaw, 0f), true);
            if (!string.IsNullOrEmpty(Description.EffectId))
            {
                _character.Get<IEffects>("effects").Add(Description.EffectId);
            }
        }

        // PORTED_RVA: 0x4598434
        private static Vector3 GetTargetRotation(ILocationObject currentTarget)
        {
            if (currentTarget is IBuilding building)
            {
                return building.Get<ActualProperty<Vector3>>("rotation_on_scene").Value;
            }

            return currentTarget.GetProperty<Vector3Property>("rotation").Value;
        }
    }
}
