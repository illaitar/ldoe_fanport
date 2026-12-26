// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RotationPoolRewards
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class RotationPoolRewards : Reward
    {
        private const int InvalidIndexValue = -1;

        // PORTED_RVA: 0x471c418
        // PORTED_RVA: 0x471c420
        private IReward[] RewardsPool { get; set; }

        // PORTED_RVA: 0x471c428
        public int RewardsCount => RewardsPool?.Length ?? 0;

        // PORTED_RVA: 0x471c440
        public RotationPoolRewards(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            List<IReward> list = new List<IReward>();
            foreach (IDictionary<string, object> rewardNode in descrNode.GetNodeList("rewards"))
            {
                list.Add(FactoryManager.Factory.Build<IReward>(rewardNode.GetString("type", ""), rewardNode));
            }

            RewardsPool = list.ToArray();
        }

        // PORTED_RVA: 0x471c940
        public IReward GetReward(int index)
        {
            if (index > InvalidIndexValue && index < RewardsPool.Length)
            {
                return RewardsPool[index];
            }

            return null;
        }

        // PORTED_RVA: 0x471c974
        private string GetPackId(IArguments arguments)
        {
            if (arguments != null && arguments.ContainsKey("pack_id"))
            {
                return arguments.GetString("pack_id", "");
            }

            return string.Empty;
        }

        // PORTED_RVA: 0x471cad8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            string packId = GetPackId(arguments);
            IRewardResult result = null;
            if (arguments != null)
            {
                long index = arguments.GetLong("pool_iteration", 0L);
                if (index >= 0 && !string.IsNullOrEmpty(packId) && index < RewardsPool.Length)
                {
                    result = RewardsPool[index].Award(entity, arguments);
                }
            }

            RotationPoolRewardResult poolResult = new RotationPoolRewardResult(Type, result);
            poolResult.SetViewId(ViewId);
            return poolResult;
        }

        // PORTED_RVA: 0x471cd54
        // PORTED_RVA: 0x471ce50
        // PORTED_RVA: 0x471d3d8
        protected override async IAwaiter<IRewardResult> OnAwardAsync(IEntity entity, IArguments arguments = null)
        {
            string packId = GetPackId(arguments);
            IRewardResult result = null;
            if (arguments != null)
            {
                long index = arguments.GetLong("pool_iteration", 0L);
                if (index >= 0 && !string.IsNullOrEmpty(packId) && index < RewardsPool.Length)
                {
                    result = await RewardsPool[index].AwardAsync(entity, arguments);
                }
            }

            RotationPoolRewardResult poolResult = new RotationPoolRewardResult(Type, result);
            poolResult.SetViewId(ViewId);
            return poolResult;
        }
    }
}
