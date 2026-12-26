// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RewardExecutor.SimpleRewardExecutorController
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Common.ReactCore;
using Framework.Legacy.Core.AsyncBuilder;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.RewardExecutor
{
    public sealed class SimpleRewardExecutorController : BaseCoreController, IGetRewardExecutor, IController
    {
        private readonly GameManager _manager;
        private readonly IReward _reward;

        // PORTED_RVA: 0x4f4b6f8
        public bool HasUnclaimedRewards => false;

        // PORTED_RVA: 0x4f49c04
        public SimpleRewardExecutorController(GameManager manager, IReward reward)
        {
            _manager = manager;
            _reward = reward;
        }

        // PORTED_RVA: 0x4f4b700
        protected override void OnActivate()
        {
        }

        // PORTED_RVA: 0x4f4b704
        public async IAwaiter<(IEither<IValue, IValue>, IEnumerable<SingleRewardInfo>)> Award()
        {
            if (!_inited)
            {
                return (ValueExtensions.Consts.EmptyLeft, CollectionExtension.EmptyList<SingleRewardInfo>.Instance);
            }

            IEnumerable<SingleRewardInfo> rewardInfos = FactoryManager.Factory.Build<IRewardInfo>(_reward.Type, _manager, _reward).GetInfo();
            _reward.Award(_manager.Player, _manager.EntityContext.Arguments);
            return (ValueExtensions.Consts.EmptyRight, rewardInfos);
        }

        // PORTED_RVA: 0x4f4b7cc
        protected override void OnDeactivate()
        {
        }
    }
}
