// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.SingleRewardInfoSerializer
using System.Collections.Generic;
using Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public sealed class SingleRewardInfoSerializer
    {
        private readonly PlayerStorageModel _storage;
        private readonly GameManager _manager;

        // PORTED_RVA: 0x48d3740
        public SingleRewardInfoSerializer(PlayerStorageModel storage, GameManager manager)
        {
            _storage = storage;
            _manager = manager;
        }

        // PORTED_RVA: 0x48d3784
        public void SerializeInfo(string id, SingleRewardInfo info)
        {
            Dictionary<string, object> data = new Dictionary<string, object>();
            data.Add("id", info.Id);
            data.Add("rarity", info.Rarity);
            data.Add("amount", info.Amount);
            data.Add("show_amount", info.ShowAmount);
            data.Add("hide_weapon_dots", info.HideWeaponDots);
            data.Add("is_sync", info.IsSync);
            data.Add("has_perk", info.HasPerk);
            data.Add("is_glow", info.IsGlow);

            if (!string.IsNullOrEmpty(info.SpriteId))
            {
                data.Add("sprite", info.SpriteId);
            }
            if (!string.IsNullOrEmpty(info.IconPrefab))
            {
                data.Add("icon", info.IconPrefab);
            }
            if (!string.IsNullOrEmpty(info.Stats))
            {
                data.Add("stats", info.Stats);
            }
            if (!string.IsNullOrEmpty(info.AmountFormat))
            {
                data.Add("amount_format", info.AmountFormat);
            }
            if (!string.IsNullOrEmpty(info.Name))
            {
                data.Add("name", info.Name);
            }
            if (!string.IsNullOrEmpty(info.Description))
            {
                data.Add("description", info.Description);
            }
            if (!string.IsNullOrEmpty(info.Material))
            {
                data.Add("material", info.Material);
            }
            if (!string.IsNullOrEmpty(info.ViewId))
            {
                data.Add("view_id", info.ViewId);
            }
            if (!string.IsNullOrEmpty(info.WeaponSlotsDots))
            {
                data.Add("weapon_slots_dots", info.WeaponSlotsDots);
            }
            if (!string.IsNullOrEmpty(info.SkinGroup))
            {
                data.Add("skin_group", info.SkinGroup);
            }

            if (info.InventoryStack != null)
            {
                Dictionary<string, object> stackData = new Dictionary<string, object>();
                stackData.Add("id", info.InventoryStack.Id);
                stackData.Add("type", info.InventoryStack.Type);
                stackData.Add("amount", info.InventoryStack.GetAmount());
                stackData.Add("additional_data", info.InventoryStack.AdditionalData);
                if (info.InventoryStack is WeaponInventoryStack weaponStack)
                {
                    stackData.Add("slots", weaponStack.GetStringSlots());
                }
                data.Add("inventory_stack", stackData);
            }

            _storage.SetProperty(id, data);
        }

        // PORTED_RVA: 0x48d3fa4
        public SingleRewardInfo GetFromSave(string saveId)
        {
            if (!_storage.PropertiesNode.ContainsKey(saveId))
            {
                return new SingleRewardInfo(string.Empty, string.Empty, 0.0, string.Empty, string.Empty, string.Empty);
            }

            IDictionary<string, object> node = _storage.PropertiesNode.GetNode(saveId);
            SingleRewardInfo info = new SingleRewardInfo(
                node.GetString("id", string.Empty),
                node.GetString("sprite", string.Empty),
                node.GetDouble("amount"),
                node.GetString("name", string.Empty),
                node.GetString("description", string.Empty),
                node.GetString("material", string.Empty),
                node.GetBool("show_amount", false),
                node.GetString("amount_format", string.Empty));

            if (node.TryGetValue("inventory_stack", out object stackObj))
            {
                IDictionary<string, object> stackNode = (IDictionary<string, object>)stackObj;
                IInventoryStack stack = _manager.References.BuildInventoryStack(stackNode.GetString("id", string.Empty), stackNode);
                info.SetInventoryStack(stack);
                if (info.InventoryStack is WeaponInventoryStack weaponStack)
                {
                    bool hideWeaponDots = node.GetBool("hide_weapon_dots");
                    string slotsInfo = WeaponStackSlotsHelper.GetSlotsInfo(_manager.References, weaponStack);
                    info.SetWeaponDots(hideWeaponDots, slotsInfo);
                    string perkId = weaponStack.GetPerkId(_manager.Player, _manager.EntityContext.Arguments);
                    info.SetHasPerk(!string.IsNullOrEmpty(perkId));
                    info.SetPerk(WeaponStackSlotsHelper.GetPerk(_manager, weaponStack));
                    info.SetStats(WeaponStackSlotsHelper.GetWeaponStats(_manager.References, _manager.Player, weaponStack));
                }
                info.SetRarity(stack.AdditionalData.GetInt("rarity_state", 0));
                info.SetWeight(stack.AdditionalData.GetInt("weight", 0));
                info.SetRank(SingleRewardBuilderHelper.CalculateRank(_manager, stack.Id));
            }

            info.SetViewId(node.GetString("view_id", string.Empty));
            info.SetSync(node.GetBool("is_sync", false));
            info.SetSyncSkin(node.GetString("skin_group", string.Empty));
            info.SetIconPrefab(node.GetString("icon", string.Empty));
            info.SetHasPerk(node.GetBool("has_perk", false));
            info.SetGlow(node.GetBool("is_glow", false));
            return info;
        }
    }
}
