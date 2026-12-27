// PORTED_CLASS: Assets.Core.Game.Dialogs.Companions.CompanionPriceItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Resources;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Companions
{
    internal readonly struct CompanionPriceItem
    {
        private const int MaxDisplayedAmount = 9999;
        private const string MaxDisplayedAmountLabel = "9999+";

        // PORTED_RVA: 0x530da24
        public string Name { get; }
        // PORTED_RVA: 0x530da2c
        public string Description { get; }
        // PORTED_RVA: 0x530da34
        public string Icon { get; }
        // PORTED_RVA: 0x530da3c
        public double Amount { get; }
        // PORTED_RVA: 0x530da44
        public int Required { get; }

        // PORTED_RVA: 0x530da4c
        private CompanionPriceItem(string name, string description, string icon, double amount, int required)
        {
            Name = name;
            Description = description;
            Icon = icon;
            Amount = amount;
            Required = required;
        }

        // PORTED_RVA: 0x530dab4
        public string FormatAmount()
        {
            string formatted = Amount > MaxDisplayedAmount
                ? MaxDisplayedAmountLabel
                : Mathf.FloorToInt((float)Amount).ToString(CultureInfo.InvariantCulture);

            if (Amount < Required)
            {
                formatted = "<color=#FF6666>" + formatted + "</color>";
            }

            return string.Format("{0}/{1}", formatted, Required);
        }

        // PORTED_RVA: 0x53076d0
        // PORTED_RVA: 0x530dc5c
        public static void Collect(GameManager manager, IPrice price, List<CompanionPriceItem> items)
        {
            if (price is IResourcePrice resourcePrice)
            {
                ResourceViewDescription view = manager.References.ResourceViewDescriptions[resourcePrice.ResourceId];
                IResource resource = manager.Player.Resources.Get<IResource>(resourcePrice.ResourceId);
                items.Add(new CompanionPriceItem(
                    view.Name,
                    view.Description,
                    view.Icon,
                    resource.GetAmount(),
                    resourcePrice.GetAmountValue(manager.Player)));
                return;
            }

            if (price is IInventoryStacksPrice stacksPrice)
            {
                List<CommonInventoriesContext> inventories = stacksPrice.GetInventories(manager.Player).ToList();
                foreach (KeyValuePair<string, IntPrivate> pair in stacksPrice.Stacks)
                {
                    var (stackId, required) = pair;
                    InventoryStackView view = manager.References.InventoryStackViews[stackId];
                    int amount = inventories.Sum(inventory => inventory.Inventories.GetStackAmount(stackId));
                    items.Add(new CompanionPriceItem(
                        view.Name,
                        view.Description,
                        view.Sprite,
                        amount,
                        required.GetValue()));
                }

                return;
            }

            if (price is CompositePrice compositePrice)
            {
                foreach (IPrice nestedPrice in compositePrice.Prices)
                {
                    Collect(manager, nestedPrice, items);
                }
            }
        }
    }
}
