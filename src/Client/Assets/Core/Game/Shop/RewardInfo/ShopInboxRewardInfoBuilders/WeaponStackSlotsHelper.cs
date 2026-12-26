// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders.WeaponStackSlotsHelper
using System;
using System.Collections.Generic;
using System.Text;
using Assets.Core.Game.Battle.Gui.Tooltip;
using Assets.Core.Manager;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Items;
using Assets.Core.Models.PlayerPerks.Views;
using Assets.Core.Models.Users;
using Assets.Core.Models.Weapon;
using Assets.Core.Models.WeaponModules.View;
using Assets.Core.Models.WeaponSlots;
using Assets.Core.Models.WeaponStatAmount;
using Client.Models.References;
using I2.Loc;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders
{
    public class WeaponStackSlotsHelper
    {
        // PORTED_RVA: 0x48f1078
        public static string GetSlotsInfo(References _references, WeaponInventoryStack stack)
        {
            StringBuilder sb = new StringBuilder();
            int modifiedCount = 0;
            int hiddenCount = 0;
            foreach (KeyValuePair<string, WeaponSlot> pair in stack.Slots)
            {
                WeaponSlot slot = pair.Value;
                if (slot.Description.DefaultModule != slot.CurrentModule.Id)
                {
                    WeaponModuleView moduleView = _references.WeaponModuleView[slot.CurrentModule.Id];
                    Color color = _references.WeaponModulesTooltipRarityViewDescription.ViewDescriptions[moduleView.Rarity].PointColor;
                    sb.Append(string.Format(TextHelper.WeaponModFormatStr, ColorUtility.ToHtmlStringRGBA(color), TextHelper.WeaponModItemChar));
                    modifiedCount++;
                }
                hiddenCount += slot.Description.Hidden ? 1 : 0;
            }

            if (modifiedCount == 0)
            {
                return string.Empty;
            }

            int emptyCount = stack.Description.Slots.Count - (modifiedCount + hiddenCount);
            if (emptyCount > 0)
            {
                string emptyHtml = ColorUtility.ToHtmlStringRGBA(_references.WeaponModulesTooltipRarityViewDescription.EmptyCellColor);
                string emptyStr = string.Format(TextHelper.WeaponModFormatStr, emptyHtml, new string(TextHelper.WeaponModItemChar, emptyCount));
                sb.Insert(0, emptyStr);
            }

            return string.Format(TextHelper.WeaponModsFormatStr, sb);
        }

        // PORTED_RVA: 0x48f5f34
        public static List<Color> GetSlotsColors(References references, WeaponInventoryStack stack)
        {
            List<Color> colors = new List<Color>();
            if (references == null || stack == null)
            {
                return colors;
            }

            int hiddenCount = 0;
            foreach (KeyValuePair<string, WeaponSlot> pair in stack.Slots)
            {
                WeaponSlot slot = pair.Value;
                if (slot.Description.DefaultModule != slot.CurrentModule.Id)
                {
                    WeaponModuleView moduleView = references.WeaponModuleView[slot.CurrentModule.Id];
                    colors.Add(references.WeaponModulesTooltipRarityViewDescription.ViewDescriptions[moduleView.Rarity].PointColor);
                }
                hiddenCount += slot.Description.Hidden ? 1 : 0;
            }

            if (colors.Count != 0)
            {
                int emptyCount = stack.Description.Slots.Count - (colors.Count + hiddenCount);
                for (int i = 0; i < emptyCount; i++)
                {
                    colors.Insert(0, references.WeaponModulesTooltipRarityViewDescription.EmptyCellColor);
                }
            }

            return colors;
        }

        // PORTED_RVA: 0x48f64ac
        public static IElementalAttackModifierViewContext GetElementalAttackModifierViewContext(References references, WeaponInventoryStack stack)
        {
            return GetElementalAttackViewDescription(references, stack).GetViewContext();
        }

        // PORTED_RVA: 0x48f66c0
        public static IElementalAttackViewDescription GetElementalAttackViewDescription(References references, string stackId)
        {
            if (string.IsNullOrEmpty(stackId) || !references.InventoryStacks.TryGetValue(stackId, out InventoryStackDescription stackDescription))
            {
                return BaseElementalAttackViewDescription.Instance;
            }

            IInventoryStack stack = references.GetInventoryStack(stackId);
            return GetElementalAttackViewDescription(references, stack);
        }

        // PORTED_RVA: 0x48f655c
        public static IElementalAttackViewDescription GetElementalAttackViewDescription(References references, IInventoryStack stack)
        {
            if (stack == null)
            {
                return BaseElementalAttackViewDescription.Instance;
            }

            if (stack is WeaponInventoryStack)
            {
                return GetElementalAttackViewDescriptionFromWeaponStack(references, stack);
            }

            return GetElementalAttackViewDescriptionFromItem(references, stack.Id);
        }

        // PORTED_RVA: 0x48f6be8
        public static IElementalAttackViewDescription GetElementalAttackViewDescriptionFromModule(References references, string moduleId)
        {
            if (!references.WeaponModules.ContainsKey(moduleId))
            {
                return BaseElementalAttackViewDescription.Instance;
            }

            return references.ElementalDamageRules.GetAttackTypeViewFromModule(moduleId);
        }

        // PORTED_RVA: 0x48f6cc8
        public static List<ValueTuple<Sprite, string, Color>> GetWeaponSlots(GameManager manager, WeaponInventoryStack stack)
        {
            List<ValueTuple<Sprite, string, Color>> result = new List<ValueTuple<Sprite, string, Color>>();
            Dictionary<string, WeaponModuleView> moduleViews = manager.References.WeaponModuleView;
            Dictionary<string, WeaponModuleRarityViewDescription> rarityViews = manager.References.WeaponModulesTooltipRarityViewDescription.ViewDescriptions;
            foreach (KeyValuePair<string, WeaponSlot> pair in stack.Slots)
            {
                string moduleId = pair.Value.CurrentModule.Id;
                if (moduleViews.ContainsKey(moduleId))
                {
                    WeaponModuleView view = moduleViews[moduleId];
                    if (!view.AvoidToDraw)
                    {
                        Sprite sprite = manager.LoadManager.GetSprite(view.Icon);
                        string caption = LocalizationManager.GetTermTranslation(view.Caption);
                        Color fontColor = rarityViews[view.Rarity].FontColor;
                        result.Add(new ValueTuple<Sprite, string, Color>(sprite, caption, fontColor));
                    }
                }
            }
            return result;
        }

        // PORTED_RVA: 0x48f1630
        public static ValueTuple<Sprite, string> GetPerk(GameManager manager, WeaponInventoryStack weaponStack)
        {
            string perkId = weaponStack.GetPerkId(manager.Player, manager.EntityContext.Arguments);
            Sprite sprite = null;
            string caption = null;
            if (!string.IsNullOrEmpty(perkId))
            {
                PlayerPerkView perkView = manager.References.PlayerPerkViews.Perks[perkId];
                sprite = manager.LoadManager.GetSprite(perkView.Icon);
                caption = LocalizationManager.GetTermTranslation(perkView.Caption);
            }
            return new ValueTuple<Sprite, string>(sprite, caption);
        }

        // PORTED_RVA: 0x48f179c
        public static string GetWeaponStats(References references, Player player, WeaponInventoryStack weaponStack)
        {
            WeaponItemDescription itemDescription = references.Items.Get<WeaponItemDescription>(weaponStack.Id);
            WeaponDescription weaponDescription = references.Weapons[itemDescription.WeaponId];
            IWeaponStatAmount damageAmount = references.WeaponStatAmounts["damage"];
            IWeaponStatAmount attackSpeedAmount = references.WeaponStatAmounts["attack_speed"];
            int damage = (int)Math.Round(damageAmount.Generate(player, weaponDescription, weaponStack));
            float attackSpeed = AttackSpeedCalculate(player, weaponDescription, attackSpeedAmount, weaponStack);
            int rechargeLeftCount = weaponStack.Description.GetRechargeableLeftCount(weaponStack);

            string damageLabel = LocalizationManager.GetTermTranslation(references.WeaponStatAmountsView["damage"].Name);
            string speedLabel = LocalizationManager.GetTermTranslation(references.WeaponStatAmountsView["attack_speed"].Name);
            string rechargeLabel = LocalizationManager.GetTermTranslation(references.WeaponStatAmountsView["recharge"].Name);

            StringBuilder sb = new StringBuilder();
            if (!weaponStack.Description.IsRechargeable)
            {
                sb.Append(damageLabel)
                    .Append(": ")
                    .Append(damage)
                    .AppendLine()
                    .Append(speedLabel)
                    .Append(": ")
                    .Append(string.Format("{0:F1}", attackSpeed));
            }
            else
            {
                sb.Append(damageLabel)
                    .Append(": ")
                    .Append(damage)
                    .AppendLine()
                    .Append(speedLabel)
                    .Append(": ")
                    .Append(string.Format("{0:F1}", attackSpeed))
                    .AppendLine()
                    .Append(rechargeLabel)
                    .Append(": ")
                    .Append(rechargeLeftCount);
            }

            return sb.ToString();
        }

        // PORTED_RVA: 0x48f7230
        private static float AttackSpeedCalculate(Player player, WeaponDescription weaponDescription, IWeaponStatAmount weaponSpeedAmount, WeaponInventoryStack weaponStack)
        {
            double modifier = player.Character.Stats["attack_speed_modifier"].GetAmount();
            float speed = weaponSpeedAmount.Generate(player, weaponDescription, weaponStack);
            return 1f / (weaponDescription.AttackDamageTime / (float)(modifier * (double)speed) + weaponDescription.AttackEndingTime / (float)(modifier * (double)speed));
        }

        // PORTED_RVA: 0x48f6968
        private static IElementalAttackViewDescription GetElementalAttackViewDescriptionFromWeaponStack(References references, IInventoryStack stack)
        {
            if (references.Weapons.TryGetValue(stack.Id, out WeaponDescription weaponDescription))
            {
                return references.ElementalDamageRules.GetAttackTypeView(weaponDescription, stack);
            }
            return BaseElementalAttackViewDescription.Instance;
        }

        // PORTED_RVA: 0x48f6acc
        private static IElementalAttackViewDescription GetElementalAttackViewDescriptionFromItem(References references, string itemId)
        {
            if (references.Items.TryGetValue(itemId, out ItemDescription itemDescription) && itemDescription is WeaponItemDescription weaponItemDescription)
            {
                if (references.Weapons.TryGetValue(weaponItemDescription.WeaponId, out WeaponDescription weaponDescription))
                {
                    return references.ElementalDamageRules.GetAttackTypeView(weaponDescription, null);
                }
            }
            return references.ElementalDamageRules.GetAttackTypeViewFromItem(itemId);
        }

        // PORTED_RVA: 0x48f7450
        public WeaponStackSlotsHelper()
        {
        }
    }
}
