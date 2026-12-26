// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RewardExecutor.GetSimpleRewardExecutorDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.RewardExecutor
{
    public class GetSimpleRewardExecutorDescription : TypedDescription, IGetRewardExecutorDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly IReward _reward;

        // PORTED_RVA: 0x4f49af0
        public GetSimpleRewardExecutorDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _reward = BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
        }

        // PORTED_RVA: 0x4f49b98
        public IGetRewardExecutor GetRewardExecutor(GameManager manager)
        {
            return new SimpleRewardExecutorController(manager, _reward);
        }
    }
}
