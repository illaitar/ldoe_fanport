// PORTED_CLASS: Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryFractionDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.Mercenaries.Descriptions
{
    public class NewMercenaryFractionDescription : Description
    {
        public string Name { get; }
        public string Description { get; }
        public string Icon { get; }
        public string Color { get; }
        public int State { get; }

        // PORTED_RVA: 0x4fc9ee4
        public NewMercenaryFractionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Name = descrNode.GetString("name", "");
            Description = descrNode.GetString("description", "");
            Icon = descrNode.GetString("icon", "");
            Color = descrNode.GetString("color", "");
            State = descrNode.GetInt("state", 0);
        }
    }
}
