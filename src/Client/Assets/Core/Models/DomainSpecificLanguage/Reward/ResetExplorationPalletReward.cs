// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ResetExplorationPalletReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ResetExplorationPalletReward : Reward
    {
        private readonly string _explorationPalletLocationObjectId;
        private readonly string _componentWithPlacesId;

        // PORTED_RVA: 0x4717e20
        public ResetExplorationPalletReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _explorationPalletLocationObjectId = descrNode.GetString("exploration_pallet_location_object_id", "");
            _componentWithPlacesId = descrNode.GetString("component_with_places_id", "places_ids");
        }

        // PORTED_RVA: 0x4717f00
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            LocationModel location = (LocationModel)entity;
            LocationObjectModel locationObject = location.LocationObjects.GetItem(_explorationPalletLocationObjectId);
            if (locationObject != null
                && locationObject.Description.Components.TryGetValue(_componentWithPlacesId, out IObjectComponentDescription component)
                && component is StringPropertiesComponentDescription stringProperties)
            {
                foreach (string propertyId in stringProperties.PropertiesIds)
                {
                    if (locationObject.Has(propertyId))
                    {
                        locationObject.Get<StringProperty>(propertyId).Value = string.Empty;
                    }
                }
            }

            return EmptyRewardResult.Instance;
        }
    }
}
