// PORTED_CLASS: Assets.Core.Any.BattlerHud.MainUiHudBattlerDescription
using System.Collections.Generic;
using Extensions;
using Assets.Core.Models.Description;

namespace Assets.Core.Any.BattlerHud
{
    public class MainUiHudBattlerDescription : Description
    {
        // PORTED_RVA: 0x53492e8
        public UIHudItemDescription HpHudDescription { get; }

        // PORTED_RVA: 0x53492f0
        public UIHudItemDescription EffectsHudDescription { get; }

        // PORTED_RVA: 0x5348f04
        public MainUiHudBattlerDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            HpHudDescription = new UIHudItemDescription("", descrNode.TryGetNode("hp_hud"));
            EffectsHudDescription = new UIHudItemDescription("", descrNode.TryGetNode("effects_hud"));
        }
    }
}
