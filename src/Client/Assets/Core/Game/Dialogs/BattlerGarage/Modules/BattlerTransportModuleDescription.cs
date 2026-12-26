// PORTED_CLASS: Assets.Core.Game.Dialogs.BattlerGarage.Modules.BattlerTransportModuleDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Game.Dialogs.BattlerGarage.Modules
{
    public class BattlerTransportModuleDescription : Description
    {
        public string Icon { get; }
        public string Name { get; }
        public string Description { get; }
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x52b07b0
        public BattlerTransportModuleDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Icon = descrNode.GetString("icon", "");
            Name = descrNode.GetString("name", "");
            Description = descrNode.GetString("description", "");
            Requirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("requirement"));
        }
    }
}
