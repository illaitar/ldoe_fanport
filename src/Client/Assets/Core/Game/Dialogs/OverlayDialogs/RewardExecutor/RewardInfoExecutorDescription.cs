// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RewardExecutor.RewardInfoExecutorDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.RewardExecutor
{
    public class RewardInfoExecutorDescription : TypedDescription, IGetRewardExecutorDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly IReward _reward;

        // PORTED_RVA: 0x4f4b5a0
        public RewardInfoExecutorDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _reward = BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
        }

        // PORTED_RVA: 0x4f4b648
        public IGetRewardExecutor GetRewardExecutor(GameManager manager)
        {
            return new RewardInfoExecutorController(_reward.GetInfo(manager).ToList());
        }
    }
}
