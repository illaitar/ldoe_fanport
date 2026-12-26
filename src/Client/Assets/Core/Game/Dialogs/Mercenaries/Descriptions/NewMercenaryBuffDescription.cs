// PORTED_CLASS: Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryBuffDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.Mercenaries.Descriptions
{
    public class NewMercenaryBuffDescription : Description
    {
        public string Name { get; }
        public string Description { get; }
        public string Icon { get; }
        public int Count { get; }

        // PORTED_RVA: 0x4fc89f0
        public NewMercenaryBuffDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Name = descrNode.GetString("name", "");
            Description = descrNode.GetString("description", "");
            Icon = descrNode.GetString("icon", "");
            Count = descrNode.GetInt("count", 0);
        }
    }
}
