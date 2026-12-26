// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.DragBoxToExplorationPalletReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public sealed class DragBoxToExplorationPalletReward : Reward
    {
        private readonly string _componentWithPlacesId;

        // PORTED_RVA: 0x46e67ec
        public DragBoxToExplorationPalletReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _componentWithPlacesId = descrNode.GetString("component_with_places_id", "places_ids");
        }

        // PORTED_RVA: 0x46e687c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            if (arguments != null)
            {
                (bool hasStackId, string stackId) = arguments.TryGet<string>("stack_id");
                (bool hasTarget, LocationObjectModel target) = arguments.TryGet<LocationObjectModel>("target");
                if (hasStackId && hasTarget)
                {
                    StringPropertiesComponentDescription component = target.Description.Components.Get<StringPropertiesComponentDescription>(_componentWithPlacesId);
                    foreach (string propertyId in component.PropertiesIds)
                    {
                        StringProperty prop = target.Get<StringProperty>(propertyId);
                        if (string.IsNullOrEmpty(prop.Value))
                        {
                            prop.Value = stackId;
                            break;
                        }
                    }
                }
            }
            return EmptyRewardResult.Instance;
        }
    }
}
