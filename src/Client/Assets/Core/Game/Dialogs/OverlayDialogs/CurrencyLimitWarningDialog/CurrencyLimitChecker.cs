// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.CurrencyLimitWarningDialog.CurrencyLimitChecker
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Awaiter;
using UnityEngine.Pool;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.CurrencyLimitWarningDialog
{
    public static class CurrencyLimitChecker
    {
        private const string ObserverTimerId = "currency_limit_warning_observer_timer";

        // PORTED_RVA: 0x4f9fca4
        public static async IAwaiter<bool> CheckByRewardInfoAsync(Player player, IEnumerable<SingleRewardInfo> singleRewardInfos, int? maxProbablyCount = null, bool dontNotifyAvailable = true, int? customSortingOrder = null)
        {
            if (dontNotifyAvailable && HasDontNotifyCooldown(player))
            {
                return true;
            }

            Dictionary<IResource, List<double>> dict = CollectionPool<Dictionary<IResource, List<double>>, KeyValuePair<IResource, List<double>>>.Get();
            foreach (SingleRewardInfo singleRewardInfo in singleRewardInfos)
            {
                if (player.Resources.TryGetValue(singleRewardInfo.Id, out IResource resource))
                {
                    if (!dict.ContainsKey(resource))
                    {
                        dict[resource] = CollectionPool<List<double>, double>.Get();
                    }

                    dict[resource].Add(singleRewardInfo.Amount);
                }
            }

            bool result = true;
            foreach (KeyValuePair<IResource, List<double>> pair in dict)
            {
                IResource resource = pair.Key;
                List<double> amounts = pair.Value;
                double addedAmount = maxProbablyCount.HasValue
                    ? amounts.OrderByDescending(x => x).Take(maxProbablyCount.Value).Sum()
                    : amounts.Sum();
                CollectionPool<List<double>, double>.Release(amounts);
                if (!await CheckByResourceAsync(player, resource, resource.GetAmount() + addedAmount, maxProbablyCount.HasValue, dontNotifyAvailable, customSortingOrder))
                {
                    result = false;
                    break;
                }
            }

            CollectionPool<Dictionary<IResource, List<double>>, KeyValuePair<IResource, List<double>>>.Release(dict);
            return result;
        }

        // PORTED_RVA: 0x4f9fdb4
        public static async IAwaiter<bool> CheckByRewardInfoAsync(Player player, SingleRewardInfo singleRewardInfo, bool probably = false, bool dontNotifyAvailable = true, int? customSortingOrder = null)
        {
            if (player.Resources.TryGetValue(singleRewardInfo.Id, out IResource resource))
            {
                return await CheckByResourceAsync(player, resource, resource.GetAmount() + singleRewardInfo.Amount, probably, dontNotifyAvailable, customSortingOrder);
            }

            return true;
        }

        // PORTED_RVA: 0x4f9fec8
        public static async IAwaiter<bool> CheckByResourceAsync(Player player, IResource currency, double newAmount, bool probably = false, bool dontNotifyAvailable = true, int? customSortingOrder = null)
        {
            if ((!dontNotifyAvailable || !HasDontNotifyCooldown(player)) && currency is IMaximizedResource maximized)
            {
                double overflowAmount = newAmount - maximized.Maximum;
                if (overflowAmount > 0.0)
                {
                    CurrencyLimitWarningDialog dialog = player.Context.ModelView.DialogsModel.OverlayDialogs.Get<CurrencyLimitWarningDialog>("currency_limit_warning");
                    await AsyncExtensions.WaitForConditionAsync(() => !dialog.IsShow && !dialog.IsAnimate);
                    Dictionary<string, object> param = new Dictionary<string, object>();
                    param["resource_id"] = currency.Id;
                    param["amount"] = overflowAmount;
                    param["probably"] = probably;
                    param["dont_notify_available"] = dontNotifyAvailable;
                    param["custom_sorting_order"] = customSortingOrder;
                    dialog.SetupParams(param);
                    dialog.Show();
                    (bool confirm, bool dontNotify) = await dialog.WaitAnswerWithAdditionalResult();
                    if (confirm && dontNotify)
                    {
                        player.Context.LocalTimersStorage.RentObserverTimer(ObserverTimerId, dialog.Description.DontNotifyCooldownGlobalTimerId, true);
                    }

                    return confirm;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x4f9fff0
        public static double GetOverflowAmount(IResource currency, double newAmount)
        {
            if (currency is IMaximizedResource maximized)
            {
                return Math.Max(newAmount - maximized.Maximum, 0.0);
            }

            return 0.0;
        }

        // PORTED_RVA: 0x4fa00f4
        private static bool HasDontNotifyCooldown(Player player)
        {
            return player.Context.LocalTimersStorage.TryGetTimer(ObserverTimerId, out _);
        }
    }
}
