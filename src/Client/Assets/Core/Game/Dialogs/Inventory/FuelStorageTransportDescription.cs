// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.FuelStorageTransportDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class FuelStorageTransportDescription : Description
    {
        // PORTED_RVA: 0x5044970
        public IRequirement UnlockRequirement { get; }

        // PORTED_RVA: 0x5044978
        public string Icon { get; }

        // PORTED_RVA: 0x5044980
        public FuelStorageTransportDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            UnlockRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("unlock_requirement"));
            Icon = descrNode.GetString("icon", string.Empty);
        }
    }
}
