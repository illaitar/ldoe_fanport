// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI.MercenariesMainUiTimerDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;

namespace Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI
{
    public class MercenariesMainUiTimerDescription : Description
    {
        // PORTED_RVA: 0x4cf934c
        public IRequirement CriticalAnimationRequirement { get; }

        // PORTED_RVA: 0x4cf9354
        public string ResourceId { get; }

        // PORTED_RVA: 0x4cf9254
        public MercenariesMainUiTimerDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            CriticalAnimationRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("critical_animation_requirement"));
            ResourceId = descrNode.GetString("resource", string.Empty);
        }
    }
}
