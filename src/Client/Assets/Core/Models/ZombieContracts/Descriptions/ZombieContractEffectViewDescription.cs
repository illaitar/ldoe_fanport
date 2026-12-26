// PORTED_CLASS: Assets.Core.Models.ZombieContracts.Descriptions.ZombieContractEffectViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.ZombieContracts.Descriptions
{
    public class ZombieContractEffectViewDescription
    {
        public string Icon { get; }
        public string Caption { get; }
        public string Description { get; }

        // PORTED_RVA: 0x5b74044
        public ZombieContractEffectViewDescription(IDictionary<string, object> descrNode)
        {
            Icon = descrNode.GetString("icon", "");
            Caption = descrNode.GetString("caption", "");
            Description = descrNode.GetString("description", "");
        }
    }
}
