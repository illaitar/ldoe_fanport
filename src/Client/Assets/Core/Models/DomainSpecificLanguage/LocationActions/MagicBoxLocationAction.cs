// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.MagicBoxLocationAction
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class MagicBoxLocationAction : DelayLocationAction<RewardActionDescription>
    {
        public bool PlaySfx
        {
            // PORTED_RVA: 0x4571768
            get;
            // PORTED_RVA: 0x4571770
            private set;
        }

        // PORTED_RVA: 0x4571778
        public MagicBoxLocationAction(RewardActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45717f0
        protected override void OnStart()
        {
            base.OnStart();
            Vector3 targetPosition = _target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 direction = (targetPosition - _character.Position).normalized;
            _character.SetRotation(direction.RotationVector());
        }

        // PORTED_RVA: 0x4571a78
        protected override void Completed()
        {
            base.Completed();
            LocationObjectModel locationObjectModel = (LocationObjectModel)_target;
            ITriggerComponentDescription trigger = locationObjectModel.Description.Components.Get<ITriggerComponentDescription>("location_trigger");
            trigger.SetTrigger(_context.LocationModel, locationObjectModel, true);

            global::Assets.Core.Models.Arguments.Arguments args = new global::Assets.Core.Models.Arguments.Arguments();
            args.AddObject("location_object", _target);
            args.AddEntity("character", _character);
            args.AddEntity("location", _context.LocationModel);
            args.AddEntity("player", _context.Player);

            if (Description.Reward.Award(_context.Player, args) is LocationObjectModelsRewardResult result)
            {
                Vector3 targetPosition = _target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
                foreach (LocationObjectModel model in result.Models)
                {
                    model.GetProperty<IPrimitiveProperty<Vector3>>("position").Value = targetPosition;
                }
            }
            else
            {
                PlaySfx = true;
            }
        }
    }
}
