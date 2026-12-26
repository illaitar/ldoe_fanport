// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RewardExecutor.RewardInfoExecutorController
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Game.Shop.RewardInfo;
using Common.ReactCore;
using Framework.Legacy.Core.AsyncBuilder;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.RewardExecutor
{
    public sealed class RewardInfoExecutorController : BaseCoreController, IGetRewardExecutor, IController
    {
        private readonly List<SingleRewardInfo> _infoList;

        // PORTED_RVA: 0x4f4b20c
        public bool HasUnclaimedRewards => false;

        // PORTED_RVA: 0x4f4b214
        public RewardInfoExecutorController(List<SingleRewardInfo> infoList)
        {
            _infoList = infoList;
        }

        // PORTED_RVA: 0x4f4b244
        protected override void OnActivate()
        {
        }

        // PORTED_RVA: 0x4f4b248
        public async IAwaiter<(IEither<IValue, IValue>, IEnumerable<SingleRewardInfo>)> Award()
        {
            if (!_inited)
            {
                return (ValueExtensions.Consts.EmptyLeft, CollectionExtension.EmptyList<SingleRewardInfo>.Instance);
            }

            return (ValueExtensions.Consts.EmptyRight, _infoList);
        }

        // PORTED_RVA: 0x4f4b310
        protected override void OnDeactivate()
        {
        }
    }
}
