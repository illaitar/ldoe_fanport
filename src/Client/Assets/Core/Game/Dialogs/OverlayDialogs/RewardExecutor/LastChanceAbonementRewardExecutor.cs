// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RewardExecutor.LastChanceAbonementRewardExecutor
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Shop.ShopAbonement;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.RewardExecutor
{
    public class LastChanceAbonementRewardExecutor : AbonementRewardExecutor
    {
        // PORTED_RVA: 0x4f49c48
        public LastChanceAbonementRewardExecutor(
            GameManager manager,
            IShopAbonementDescription abonementDescription,
            Queue<AbonementLevelReward> levelRewards,
            int maxRewardIndex,
            Circuit circuit)
            : base(manager, abonementDescription, levelRewards, maxRewardIndex, true, circuit)
        {
        }

        // PORTED_RVA: 0x4f49c58
        protected override async IAwaiter<IEither<IValue, IValue>> SendServerCommand(IClientCommand command, IServerCommandModel commandModel)
        {
            await commandModel.AddAction(command);
            return ValueExtensions.Consts.EmptyRight;
        }
    }
}
