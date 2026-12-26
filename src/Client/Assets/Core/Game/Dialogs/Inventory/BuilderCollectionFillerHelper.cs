// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.BuilderCollectionFillerHelper
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;
using Utils;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public static class BuilderCollectionFillerHelper
    {
        private const string AutofillingCollectionNotifyKey = "autofilling_collection_notify";

        // PORTED_RVA: 0x5023f00
        private static void FillCollection(IEntity entity, IBuildingCollection buildingCollection)
        {
            foreach (CommonInventoriesContext context in buildingCollection.Description.InventoriesGetter.GetInventories(entity))
            {
                IInventories inventories = context.Inventories;
                foreach (KeyValuePair<string, IntPrivate> pair in buildingCollection.Description.Collections)
                {
                    IInventoryStack[] stacks = inventories.GetStacksById(pair.Key).ToArray();
                    if (stacks.Length != 0 && buildingCollection.CheckCollect(inventories, stacks[0]))
                    {
                        buildingCollection.Collect(inventories, stacks, pair.Value.GetValue());
                    }
                }
            }
        }

        // PORTED_RVA: 0x502242c
        public static void AutoFillCollection(IEntity entity, IBuildingCollection buildingCollection, OverlayDialogsController dialogsModelOverlayDialogs)
        {
            if (LdoePlayerPrefs.HasKey(AutofillingCollectionNotifyKey))
            {
                FillCollection(entity, buildingCollection);
                return;
            }

            LdoePlayerPrefs.SetInt(AutofillingCollectionNotifyKey, 1);
            ShowMessageNotifyDialog notifyDialog = dialogsModelOverlayDialogs.Get<ShowMessageNotifyDialog>("show_message_notify");
            notifyDialog.Setup(AutofillingCollectionNotifyKey);
            notifyDialog.AddOnConfirm(result =>
            {
                if (result)
                {
                    FillCollection(entity, buildingCollection);
                }
            });
            notifyDialog.Show();
        }

        // PORTED_RVA: 0x5024834
        public static void FillCollectionItem(IEntity entity, IBuildingCollection buildingCollection, string itemId)
        {
            int itemAmount = buildingCollection.Description.Collections[itemId].GetValue();
            FillCollectionItemOnAmount(entity, buildingCollection, itemId, itemAmount);
        }

        // PORTED_RVA: 0x50249f4
        public static void FillCollectionItemOnAmount(IEntity entity, IBuildingCollection buildingCollection, string itemId, int itemAmount)
        {
            if (!buildingCollection.Description.Collections.ContainsKey(itemId))
            {
                return;
            }

            foreach (CommonInventoriesContext context in buildingCollection.Description.InventoriesGetter.GetInventories(entity))
            {
                if (buildingCollection.CheckItemIsBuilt(itemId) || itemAmount == 0)
                {
                    break;
                }

                IInventories inventories = context.Inventories;
                IInventoryStack[] stacks = inventories.GetStacksById(itemId).ToArray();
                if (stacks.Length != 0)
                {
                    int before = buildingCollection.Amounts[itemId].GetValue();
                    buildingCollection.Collect(inventories, stacks, itemAmount);
                    int after = buildingCollection.Amounts[itemId].GetValue();
                    itemAmount = before + itemAmount - after;
                }
            }
        }

        // PORTED_RVA: 0x5021970
        public static bool HasNeededStacks(IEntity entity, IBuildingCollection buildingCollection)
        {
            foreach (CommonInventoriesContext context in buildingCollection.Description.InventoriesGetter.GetInventories(entity))
            {
                IInventories inventories = context.Inventories;
                foreach (string itemId in buildingCollection.Description.Collections.Keys)
                {
                    if (!buildingCollection.CheckItemIsBuilt(itemId) && inventories.Contains(itemId))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // PORTED_RVA: 0x50252dc
        public static bool HasNeededStack(IEntity entity, IBuildingCollection buildingCollection, string stackId)
        {
            if (!buildingCollection.Description.Collections.ContainsKey(stackId) || buildingCollection.CheckItemIsBuilt(stackId))
            {
                return false;
            }

            return buildingCollection.Description.InventoriesGetter
                .GetInventories(entity)
                .Any(inventoriesContext => inventoriesContext.Inventories.Contains(stackId));
        }
    }
}
