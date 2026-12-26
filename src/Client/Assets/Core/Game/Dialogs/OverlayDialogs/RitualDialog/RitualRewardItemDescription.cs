// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog.RitualRewardItemDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog
{
    public sealed class RitualRewardItemDescription : Description
    {
        // PORTED_RVA: 0x4f40a30
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x4f40a38
        public IReward Reward { get; }

        // PORTED_RVA: 0x4f40a40
        public IReward GradeReward { get; }

        // PORTED_RVA: 0x4f40a48
        public string StackId { get; }

        // PORTED_RVA: 0x4f40a50
        public IAmount Amount { get; }

        // PORTED_RVA: 0x4f40a58
        public IAmount Weight { get; }

        // PORTED_RVA: 0x4f40a60
        public RitualRewardItemDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Requirement = Description.BuildTypedDescription<IRequirement>(descrNode.TryGetNode("requirement"));
            Reward = Description.BuildTypedDescription<IReward>(descrNode.TryGetNode("reward"));
            GradeReward = Description.BuildTypedDescription<IReward>(descrNode.TryGetNode("grade_reward"));
            Amount = Description.BuildTypedDescription<IAmount>(descrNode.GetValue("amount", 1));
            Weight = Description.BuildTypedDescription<IAmount>(descrNode.GetValue("weight", 1));
            StackId = descrNode.GetString("stack_id", "");
        }
    }
}
