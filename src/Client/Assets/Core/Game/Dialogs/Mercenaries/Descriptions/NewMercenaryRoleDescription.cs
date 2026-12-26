// PORTED_CLASS: Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryRoleDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.Mercenaries.Descriptions
{
    public class NewMercenaryRoleDescription : Description
    {
        public string Name { get; }
        public string Description { get; }
        public string Icon { get; }

        // PORTED_RVA: 0x4fca0cc
        public NewMercenaryRoleDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Name = descrNode.GetString("name", "");
            Description = descrNode.GetString("description", "");
            Icon = descrNode.GetString("icon", "");
        }
    }
}
