// PORTED_CLASS: Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryTokenDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.Mercenaries.Descriptions
{
    public class NewMercenaryTokenDescription : Description
    {
        public string Name { get; }
        public string Description { get; }
        public string Icon { get; }
        public string IconGacha { get; }

        // PORTED_RVA: 0x4fca20c
        public NewMercenaryTokenDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Name = descrNode.GetString("name", "");
            Description = descrNode.GetString("description", "");
            Icon = descrNode.GetString("icon", "");
            IconGacha = descrNode.GetString("icon_gacha", Icon);
        }
    }
}
