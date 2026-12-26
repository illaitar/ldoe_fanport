// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.GasStationServiceBoxChecker
using System.Collections.Generic;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Assets.Core.Models.Users.Reasoner;
using I2.Loc;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class GasStationServiceBoxChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x605a920
        public GasStationServiceBoxChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x605a924
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            LocationObjectModel locationObject = (LocationObjectModel)target;
            ResourceComponentDescription component = locationObject.Description.Components.Get<ResourceComponentDescription>("location_resource");
            LimitedResource resource = context.LocationModel.Resources.Get<LimitedResource>(component.GetResourceId());
            double amount = resource.GetAmount();
            float maximum = resource.Maximum;
            if (amount >= (double)maximum)
            {
                AddSimpleNotificationToReasoner(reasoner, LocalizationManager.GetTermTranslation("ui_notify_full_box", true, 0, true, false, null, null, true), 100, "bad");
            }
            return amount < (double)maximum;
        }
    }
}
