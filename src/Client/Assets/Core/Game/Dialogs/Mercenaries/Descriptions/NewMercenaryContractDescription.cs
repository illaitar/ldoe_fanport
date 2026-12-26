// PORTED_CLASS: Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryContractDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.Mercenaries.Descriptions
{
    public class NewMercenaryContractDescription : Description
    {
        public string Name { get; }
        public string Description { get; }
        public string Icon { get; }

        // PORTED_RVA: 0x4fc8b50
        public NewMercenaryContractDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Name = descrNode.GetString("name", "");
            Description = descrNode.GetString("description", "");
            Icon = descrNode.GetString("icon", "");
        }
    }
}
