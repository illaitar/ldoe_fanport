// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ActionStacksPayLocationActionAnalyticsHelper
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.Extensions;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users.LocationObject;
using Client.Models.DomainSpecificLanguage.LocationActions;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public static class ActionStacksPayLocationActionAnalyticsHelper
    {
        private static readonly Dictionary<string, IActionStacksPayAnalyticsBinding> Bindings =
            new Dictionary<string, IActionStacksPayAnalyticsBinding>
            {
                {
                    "extractor_complete_analytics",
                    new ActionStacksPayAnalyticsBinding<ActionStacksPayExtractorCompleteAnalyticsDescription>(
                        rawNode => new ActionStacksPayExtractorCompleteAnalyticsDescription(rawNode),
                        SendExtractorCompleteAnalytics)
                },
                {
                    "home_extension_first_window",
                    new ActionStacksPayAnalyticsBinding<HomeExtensionFirstWindowAnalyticsDescription>(
                        rawNode => new HomeExtensionFirstWindowAnalyticsDescription(rawNode),
                        SendHomeExtensionFirstWindow)
                }
            };

        // PORTED_RVA: 0x451979c
        private static bool SendExtractorCompleteAnalytics(
            BattleContext context,
            ILocationObject locationObject,
            IPrice price,
            ActionStacksPayExtractorCompleteAnalyticsDescription analyticsDescription)
        {
            if (locationObject is LocationObjectModel model)
            {
                string label = analyticsDescription.Label;
                string interestPointId = context.AnalyticsManager.GetPointOfInterestId(model);
                int priceAmount = GetPriceAmount(price);
                int extractorLevel = GetExtractorLevel(context, model.Id, analyticsDescription);
                string locationId = context.LocationsManager.GetCurrentLocationId();
                ExtractorLocationObjectDescription extractorDesc = (ExtractorLocationObjectDescription)model.Description;
                context.AnalyticsManager.SendExtractorsTrack(label, string.Empty, interestPointId, priceAmount, extractorLevel, locationId, extractorDesc.AnalyticsCategory);
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x4519958
        private static int GetPriceAmount(IPrice price)
        {
            if (price == null)
            {
                return 0;
            }

            return price.ExtractPrice<InventoryStacksPrice>().Sum(stacksPrice => stacksPrice.Stacks.Sum(stack => stack.Value.GetValue()));
        }

        // PORTED_RVA: 0x4519a94
        private static int GetExtractorLevel(
            BattleContext context,
            string extractorId,
            ActionStacksPayExtractorCompleteAnalyticsDescription analyticsDescription)
        {
            if (!analyticsDescription.ExtractorLevelResources.TryGetValue(extractorId, out string resourceId) || string.IsNullOrEmpty(resourceId))
            {
                return analyticsDescription.DefaultExtractorLevel;
            }

            if (!context.Player.Resources.ContainsKey(resourceId))
            {
                return analyticsDescription.DefaultExtractorLevel;
            }

            return (int)context.Player.Resources.Get<IResource>(resourceId).GetAmount() + 1;
        }

        // PORTED_RVA: 0x4519ce0
        private static bool SendHomeExtensionFirstWindow(
            BattleContext context,
            ILocationObject locationObject,
            IPrice price,
            HomeExtensionFirstWindowAnalyticsDescription analyticsDescription)
        {
            if (context.References.SellableBuilderPlots.TryGetValue(locationObject.LocationObjectId, out var plotDescription))
            {
                int tier = plotDescription.Tier;
                if (tier > 0 && context.LocationModel.BuilderModel.MarkFirstWindowOpened(tier))
                {
                    string region = ExtractRegion(locationObject.LocationObjectId);
                    context.AnalyticsManager.CustomTrack(true, true, "home_extension", "first_window_open", region, tier, string.Empty);
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x4519f7c
        private static string ExtractRegion(string locationObjectId)
        {
            if (string.IsNullOrEmpty(locationObjectId))
            {
                return locationObjectId;
            }

            int index = locationObjectId.IndexOf("__", StringComparison.Ordinal);
            if (index >= 0)
            {
                return locationObjectId.Substring(index + 2);
            }

            return locationObjectId;
        }

        // PORTED_RVA: 0x4518b18
        public static bool TrySendConfiguredAnalytics(
            ActionStacksPayLocationActionDescription description,
            BattleContext context,
            ILocationObject target,
            IPrice price)
        {
            if (description?.DescriptionNode != null && description.DescriptionNode.ContainsKey("analytics"))
            {
                string key = description.DescriptionNode.GetNode("analytics").GetString("key", string.Empty);
                if (Bindings.TryGetValue(key, out IActionStacksPayAnalyticsBinding binding))
                {
                    return binding.TrySend(context, target, price, description.DescriptionNode);
                }
            }

            return false;
        }

        // PORTED_RVA: 0x45183d8
        public static bool TrySendConfiguredAnalyticsOnOpen(
            ActionStacksPayLocationActionDescription description,
            BattleContext context,
            ILocationObject target,
            IPrice price)
        {
            if (description?.DescriptionNode != null && description.DescriptionNode.ContainsKey("analytics_on_open"))
            {
                string key = description.DescriptionNode.GetNode("analytics_on_open").GetString("key", string.Empty);
                if (Bindings.TryGetValue(key, out IActionStacksPayAnalyticsBinding binding))
                {
                    return binding.TrySend(context, target, price, description.DescriptionNode);
                }
            }

            return false;
        }
    }
}
