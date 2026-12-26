// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SetEntityLocationDataComponentValueReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class SetEntityLocationDataComponentValueReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        private readonly string ComponentId;
        private readonly float ComponentValue;

        // PORTED_RVA: 0x4723d20
        public SetEntityLocationDataComponentValueReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            ComponentId = descrNode.GetString("component_id", string.Empty);
            ComponentValue = descrNode.GetFloat("component_value", 0f);
        }

        // PORTED_RVA: 0x4723de8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            LocationObjectModel locationObject = (LocationObjectModel)entity;
            if (locationObject.Description.Components.TryGetValue(ComponentId, out IObjectComponentDescription component) &&
                arguments != null &&
                arguments.GetEntity("location") is LocationModel location)
            {
                if (component is LocationSbyteObjectComponentDescription sbyteComponent)
                {
                    sbyteComponent.SetAmount(location, locationObject, (sbyte)ComponentValue);
                }
                else if (component is LocationIntObjectComponentDescription intComponent)
                {
                    intComponent.SetAmount(location, locationObject, (int)ComponentValue);
                }
                else if (component is LocationFloatObjectComponentDescription floatComponent)
                {
                    floatComponent.SetAmount(location, locationObject, ComponentValue);
                }
            }

            return new EmptyRewardResult(Type);
        }
    }
}
