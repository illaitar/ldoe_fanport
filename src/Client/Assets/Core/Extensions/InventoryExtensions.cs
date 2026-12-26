// PORTED_CLASS: Assets.Core.Extensions.InventoryExtensions
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Items;
using Assets.Core.Models.Weapon;
using Assets.Core.Game.Start.SingleSyncSwitchScreen;
using Client.Models.References;

namespace Assets.Core.Extensions
{
    public static class InventoryExtensions
    {
        // PORTED_RVA: 0x5b5d228
        public static void CopyStacks(this IInventories destination, IInventories source)
        {
            destination.Cells.ForEach(cell => cell.Clear());
            foreach (IInventoryCell cell in source.Cells.Where(cell => !cell.IsEmpty()))
            {
                destination.Add(cell.Stack);
            }
        }

        // PORTED_RVA: 0x5b5d828
        public static int GetMaxAmount(this IInventoryStack stack)
        {
            return stack.GetDescription().GetMaxAmount();
        }

        // PORTED_RVA: 0x5b5d8cc
        public static int GetMaxAmount(this InventoryStackDescription stackDescription)
        {
            return stackDescription is LimitedInventoryStackDescription limited ? limited.MaxAmount.GetValue() : 1;
        }

        // PORTED_RVA: 0x5b5d95c
        public static SingleRewardInfo BuildRewardInfo(this IInventoryStack stack, GameManager manager)
        {
            InventoryStackView view = manager.References.InventoryStackViews[stack.Id];
            int amount = stack.GetAmount();
            if (stack is WeaponInventoryStack weaponStack)
            {
                SingleRewardInfo info = new SingleRewardInfo(view.Id, view.Sprite, amount, view.Name, view.Description, null, true, null, null, null);
                info.SetInventoryStack(weaponStack);
                info.SetWeaponDots(false, WeaponStackSlotsHelper.GetSlotsInfo(manager.References, weaponStack));
                info.SetHasPerk(!string.IsNullOrEmpty(weaponStack.GetPerkId(manager.Player, manager.EntityContext.Arguments)));
                info.SetPerk(WeaponStackSlotsHelper.GetPerk(manager, weaponStack));
                info.SetStats(WeaponStackSlotsHelper.GetWeaponStats(manager.References, manager.Player, weaponStack));
                info.SetRank(SingleRewardBuilderHelper.CalculateRank(manager, weaponStack.Id));
                info.SetPreview3D(PreviewHelper.GetWeapon3dPreviewDescription(weaponStack.Id));
                return info;
            }
            else
            {
                SingleRewardInfo info = new SingleRewardInfo(view.Id, view.Sprite, amount, view.Name, view.Description, null, true, null, null, null);
                info.SetInventoryStack(stack);
                info.SetRank(SingleRewardBuilderHelper.CalculateRank(manager, stack.Id));
                info.SetPreview3D(PreviewHelper.Get3dPreviewDescription(manager.References, stack.Id));
                return info;
            }
        }

        // PORTED_RVA: 0x5b5deb4
        public static bool TryGetWeapon(string stackId, References references, out WeaponDescription weaponDescription)
        {
            weaponDescription = null;
            if (references.Items.TryGetValue(stackId, out ItemDescription item) && item is WeaponItemDescription weaponItem)
            {
                weaponDescription = references.Weapons[weaponItem.WeaponId];
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x5b5dfc8
        public static bool TryGetEquip(string stackId, References references, out EquipItemDescription equipItemDescription)
        {
            equipItemDescription = null;
            if (references.Items.TryGetValue(stackId, out ItemDescription item) && item is EquipItemDescription equipItem)
            {
                equipItemDescription = equipItem;
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x5b5e0b0
        public static IEnumerable<IInventoryStack> BuildStacks(string stackId, IDictionary<string, object> initNode, int stackAmount)
        {
            return References.Instance.InventoryStacks[stackId].BuildStacks(initNode, stackAmount);
        }

        // PORTED_RVA: 0x5b5e158
        public static IEnumerable<IInventoryStack> BuildStacks(this InventoryStackDescription stackDescription, IDictionary<string, object> initNode, int stackAmount)
        {
            if (stackAmount == 0)
            {
                yield break;
            }

            int maxAmount = stackDescription is LimitedInventoryStackDescription limited ? limited.MaxAmount.GetValue() : 1;
            int chunk = Math.Max(Math.Min(maxAmount, stackAmount), 1);
            for (int i = chunk; i <= stackAmount; i += chunk)
            {
                IInventoryStack stack = FactoryManager.Factory.Build<IInventoryStack>(stackDescription.Type, stackDescription.Id, stackDescription, initNode);
                stack.SetAmount(chunk);
                yield return stack;
            }

            int remainder = stackAmount % chunk;
            if (remainder > 0)
            {
                IInventoryStack stack = FactoryManager.Factory.Build<IInventoryStack>(stackDescription.Type, stackDescription.Id, stackDescription, initNode);
                stack.SetAmount(remainder);
                yield return stack;
            }
        }

        // PORTED_RVA: 0x5b5e230
        public static bool TryToSwitchWeapon(this CharacterModel characterModel)
        {
            TagInventoryCell weaponCell = characterModel.TaggedEquip["weapon"];
            if (!weaponCell.CheckPlaceStack(null))
            {
                return false;
            }

            IEnumerable<(IInventoryCell cell, IInventories inventories)> GetWeaponSlots()
            {
                if (characterModel.TaggedEquip.TryGetValue("quick", out TagInventoryCell quick))
                {
                    yield return (quick, characterModel.Equip);
                }

                if (characterModel.TaggedEquip.TryGetValue("second_quick", out TagInventoryCell secondQuick))
                {
                    yield return (secondQuick, characterModel.Equip);
                }

                foreach (IInventoryCell cell in characterModel.Inventories.Cells)
                {
                    yield return (cell, characterModel.Inventories);
                }
            }

            bool CheckInventoryCell(IInventoryCell cell)
            {
                return !cell.IsEmpty()
                    && cell.Stack is WeaponInventoryStack
                    && cell.Stack.GetDescription().Tags.Contains(weaponCell.Tag)
                    && characterModel.Equip.CheckAddStack(cell.Stack, false);
            }

            var (slotCell, slotInventories) = GetWeaponSlots().FirstOrDefault(weaponSlot => CheckInventoryCell(weaponSlot.cell));
            if (slotCell == null)
            {
                return false;
            }

            slotInventories.DragItemTo(slotCell.InventoryIndex, slotCell.CellIndex, characterModel.Equip, weaponCell.InventoryIndex, weaponCell.CellIndex);
            return true;
        }
    }
}
