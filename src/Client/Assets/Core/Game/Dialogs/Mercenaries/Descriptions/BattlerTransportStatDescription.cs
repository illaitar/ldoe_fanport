// PORTED_CLASS: Assets.Core.Game.Dialogs.Mercenaries.Descriptions.BattlerTransportStatDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Game.Dialogs.Mercenaries.Descriptions
{
    public class BattlerTransportStatDescription : Description
    {
        public string Icon { get; }
        public string Caption { get; }
        public string AmountAdditionalString { get; }
        public IAmount Amount { get; }
        public float AmountAdditionalMultiplier { get; }

        // PORTED_RVA: 0x4fc78c4
        public BattlerTransportStatDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Icon = descrNode.GetString("icon", "");
            Caption = descrNode.GetString("caption", "");
            AmountAdditionalString = descrNode.GetString("amount_additional_string", "");
            Amount = BuildTypedDescription<IAmount>(descrNode.GetValue("amount", (object)0));
            AmountAdditionalMultiplier = descrNode.GetFloat("amount_additional_multiplier", 1f);
        }
    }
}
