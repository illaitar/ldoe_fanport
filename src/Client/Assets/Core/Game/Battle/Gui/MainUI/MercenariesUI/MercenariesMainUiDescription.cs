// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI.MercenariesMainUiDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward;

namespace Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI
{
    public class MercenariesMainUiDescription : Description
    {
        // PORTED_RVA: 0x4cf8ec4
        public string YesNoContentId { get; }

        // PORTED_RVA: 0x4cf8ecc
        public IReward ConfirmBackToHomeReward { get; }

        // PORTED_RVA: 0x4cf8ed4
        public IReward SkipReward { get; }

        // PORTED_RVA: 0x4cf8edc
        public MercenariesProgressPanelDescription MercenariesProgressPanelDescription { get; }

        // PORTED_RVA: 0x4cf8ee4
        public MercenariesMainUiTimerDescription TimerDescription { get; }

        // PORTED_RVA: 0x4cf85c0
        public MercenariesMainUiDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            YesNoContentId = descrNode.GetString("yes_no_content_id", string.Empty);
            ConfirmBackToHomeReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("confirm_back_to_home_reward"));
            SkipReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("skip_reward"));
            MercenariesProgressPanelDescription = new MercenariesProgressPanelDescription(id, descrNode.TryGetNode("progress_description"));
            TimerDescription = new MercenariesMainUiTimerDescription("timer_description", descrNode.TryGetNode("timer_description"));
        }
    }
}
