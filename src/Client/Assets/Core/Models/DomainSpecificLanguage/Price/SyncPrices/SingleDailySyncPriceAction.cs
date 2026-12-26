// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices.SingleDailySyncPriceAction
using System;
using System.Collections.Generic;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices
{
    public sealed class SingleDailySyncPriceAction : SyncPriceAction
    {
        // PORTED_RVA: 0x4511b50
        public SingleDailySyncPriceAction(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x4511b54
        public override bool Make(string placeAnalytics, Player player, Action executeCallback = default, Action failExecuteCallback = default, IArguments arguments = default)
        {
            bool isEmpty = player.ServerCommandModel.IsEmpty;
            if (isEmpty)
            {
                if (SyncPrice.IsFree(player))
                {
                    Execute(player);
                    executeCallback?.Invoke();
                }
                else
                {
                    string slotId = arguments?.GetString("slot_id") ?? string.Empty;
                    long timerPeriod = arguments?.GetLong("timer_period") ?? 0L;
                    string itemAmountAnalytics = arguments != null ? arguments.GetString("reward_count") : string.Empty;
                    SingleDailySyncClientCommand action = new SingleDailySyncClientCommand(slotId, timerPeriod, placeAnalytics, player, this, executeCallback, failExecuteCallback, ItemAnalytics, itemAmountAnalytics);
                    player.ServerCommandModel.AddAction(action);
                }
            }

            return isEmpty;
        }

        // PORTED_RVA: 0x451218c
        public override async IAwaiter<bool> MakeAsync(string placeAnalytics, Player player, Action executeCallback = default, Action failExecuteCallback = default, IArguments arguments = default)
        {
            if (!player.ServerCommandModel.IsEmpty)
            {
                return false;
            }

            if (SyncPrice.IsFree(player))
            {
                Execute(player);
                executeCallback?.Invoke();
                return true;
            }

            string slotId = arguments?.GetString("slot_id") ?? string.Empty;
            long timerPeriod = arguments?.GetLong("timer_period") ?? 0L;
            string itemAmountAnalytics = arguments != null ? arguments.GetString("reward_count") : string.Empty;
            SingleDailySyncClientCommand action = new SingleDailySyncClientCommand(slotId, timerPeriod, placeAnalytics, player, this, executeCallback, failExecuteCallback, ItemAnalytics, itemAmountAnalytics);
            return (await player.ServerCommandModel.AddAction(action)).Item1.IsRight;
        }
    }
}
