// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.GlobalMapLocationEffectDescription
using Extensions;

namespace Assets.Core.Game.GlobalMap.Models
{
    public class GlobalMapLocationEffectDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x4842634
        public global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement Requirement { get; }

        // PORTED_RVA: 0x484263c
        public string EffectIcon { get; }

        // PORTED_RVA: 0x4842644
        public global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount EffectProtectionValue { get; }

        // PORTED_RVA: 0x484264c
        public GlobalMapLocationEffectDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Requirement = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement>(descrNode.TryGetNode("requirement"));
            EffectIcon = descrNode.GetString("effect_icon", "");
            EffectProtectionValue = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount>(descrNode.GetValue("effect_protection_value", (object)0));
        }
    }
}
