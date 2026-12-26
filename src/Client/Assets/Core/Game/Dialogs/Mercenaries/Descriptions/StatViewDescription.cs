// PORTED_CLASS: Assets.Core.Game.Dialogs.Mercenaries.Descriptions.StatViewDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.Mercenaries.Descriptions
{
    public class StatViewDescription : Description
    {
        public string Icon { get; }
        public string Caption { get; }
        public string AmountAdditionalString { get; }
        public float AmountAdditionalMultiplier { get; }

        // PORTED_RVA: 0x4fcae3c
        public StatViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Icon = descrNode.GetString("icon", "");
            Caption = descrNode.GetString("caption", "");
            AmountAdditionalString = descrNode.GetString("amount_additional_string", "");
            AmountAdditionalMultiplier = descrNode.GetFloat("amount_additional_multiplier", 1f);
        }
    }
}
