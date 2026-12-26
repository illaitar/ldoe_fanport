// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.ExplorationPalletHasFreeSpaceChecker
using System.Collections.Generic;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class ExplorationPalletHasFreeSpaceChecker : LocationObjectCheckerBase
    {
        private readonly string _componentWithPlacesId;

        // PORTED_RVA: 0x60591c0
        public ExplorationPalletHasFreeSpaceChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _componentWithPlacesId = descrNode.GetString("component_with_places_id", "places_ids");
        }

        // PORTED_RVA: 0x605925c
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            LocationObjectModel locationObject = (LocationObjectModel)target;
            StringPropertiesComponentDescription component = locationObject.Description.Components.Get<StringPropertiesComponentDescription>(_componentWithPlacesId);
            foreach (string propertyId in component.PropertiesIds)
            {
                if (!locationObject.Has(propertyId) || string.IsNullOrEmpty(locationObject.Get<StringProperty>(propertyId).Value))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
