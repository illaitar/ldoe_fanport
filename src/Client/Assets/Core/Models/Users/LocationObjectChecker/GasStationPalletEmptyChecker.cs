// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.GasStationPalletEmptyChecker
using System.Collections.Generic;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class GasStationPalletEmptyChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x605a724
        public GasStationPalletEmptyChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x605a728
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            LocationObjectModel locationObject = (LocationObjectModel)target;
            ResourceComponentDescription component = locationObject.Description.Components.Get<ResourceComponentDescription>("location_resource");
            return (int)context.LocationModel.Resources.Get<IResource>(component.GetResourceId()).GetAmount() == 0;
        }
    }
}
