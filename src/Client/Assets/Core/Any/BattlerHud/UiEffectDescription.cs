// PORTED_CLASS: Assets.Core.Any.BattlerHud.UiEffectDescription
using System.Collections.Generic;
using Extensions;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;

namespace Assets.Core.Any.BattlerHud
{
    public class UiEffectDescription : Description
    {
        // PORTED_RVA: 0x53494f0
        public IRequirement ShowRequirement { get; }

        // PORTED_RVA: 0x53494f8
        public IAmount BackgroundColorNumber { get; }

        // PORTED_RVA: 0x5349500
        public IAmount ImageColorNumber { get; }

        // PORTED_RVA: 0x5349508
        public string IconId { get; }

        // PORTED_RVA: 0x5349510
        public UiEffectDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ShowRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("show_requirement", Consts.FalseRequirementNode));
            BackgroundColorNumber = BuildTypedDescription<IAmount>(descrNode.GetValue("background_color_number", 0));
            ImageColorNumber = BuildTypedDescription<IAmount>(descrNode.GetValue("image_color_number", 0));
            IconId = descrNode.GetString("icon_id", "");
        }
    }
}
