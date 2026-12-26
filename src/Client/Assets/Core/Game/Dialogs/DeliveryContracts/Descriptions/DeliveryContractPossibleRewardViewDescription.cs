// PORTED_CLASS: Assets.Core.Game.Dialogs.DeliveryContracts.Descriptions.DeliveryContractPossibleRewardViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.DeliveryContracts.Descriptions
{
    public class DeliveryContractPossibleRewardViewDescription
    {
        public int State { get; }
        public string Icon { get; }
        public string Caption { get; }
        public string Description { get; }

        // PORTED_RVA: 0x5208df4
        public DeliveryContractPossibleRewardViewDescription(IDictionary<string, object> node)
        {
            State = node.GetInt("state", 0);
            Icon = node.GetString("icon", "");
            Caption = node.GetString("caption", "");
            Description = node.GetString("description", "");
        }
    }
}
