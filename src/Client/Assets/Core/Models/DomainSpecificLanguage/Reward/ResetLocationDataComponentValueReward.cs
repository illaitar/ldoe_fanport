// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ResetLocationDataComponentValueReward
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
    public class ResetLocationDataComponentValueReward : Reward
    {
        private readonly string ComponentId;

        // PORTED_RVA: 0x471819c
        public ResetLocationDataComponentValueReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            ComponentId = descrNode.GetString("component_id", "");
        }

        // PORTED_RVA: 0x4718228
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            LocationObjectModel locationObject = (LocationObjectModel)entity;
            if (locationObject.Description.Components.TryGetValue(ComponentId, out IObjectComponentDescription component)
                && arguments != null
                && arguments.GetEntity("location") is LocationModel location)
            {
                if (component is LocationSbyteObjectComponentDescription sbyteComponent)
                {
                    sbyteComponent.SetAmount(location, locationObject, sbyteComponent.Amount);
                }
                else if (component is LocationIntObjectComponentDescription intComponent)
                {
                    intComponent.SetAmount(location, locationObject, intComponent.Amount);
                }
                else if (component is LocationFloatObjectComponentDescription floatComponent)
                {
                    floatComponent.SetAmount(location, locationObject, floatComponent.Amount);
                }
            }

            return new EmptyRewardResult(Type);
        }
    }
}
