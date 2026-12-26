// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SetLocationDataComponentValueReward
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
    public class SetLocationDataComponentValueReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        private readonly string LocationObjectId;
        private readonly string ComponentId;
        private readonly float ComponentValue;

        // PORTED_RVA: 0x4725930
        public SetLocationDataComponentValueReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            LocationObjectId = descrNode.GetString("location_object_id", string.Empty);
            ComponentId = descrNode.GetString("component_id", string.Empty);
            ComponentValue = descrNode.GetFloat("component_value", 0f);
        }

        // PORTED_RVA: 0x4725a30
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            LocationModel location = entity as LocationModel ?? entity.Context.Location;
            if (location != null)
            {
                foreach (LocationObjectModel locationObject in location.LocationObjects.ForEach(LocationObjectId))
                {
                    if (locationObject.Description.Components.TryGetValue(ComponentId, out IObjectComponentDescription component))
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
                }
            }

            return new EmptyRewardResult(Type);
        }
    }
}
