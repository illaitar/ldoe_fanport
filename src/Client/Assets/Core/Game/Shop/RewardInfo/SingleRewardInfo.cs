// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.SingleRewardInfo
using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Game.Shop.RewardInfo.AmountFormat;
using Assets.Core.Game.SyncRewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Client.Models.References;
using Client.UI.Common.Preview.RewardPreviewViewDescription;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class SingleRewardInfo
    {
        private readonly Action _viewAction;
        private IAmountFormatter _amountFormat;

        // PORTED_RVA: 0x48d32f4
        public string Id { get; }

        // PORTED_RVA: 0x48d32fc
        // PORTED_RVA: 0x48d3304
        public string AnalyticsId { get; private set; }

        // PORTED_RVA: 0x48d330c
        // PORTED_RVA: 0x48d3314
        public string SpriteId { get; private set; }

        // PORTED_RVA: 0x48d331c
        // PORTED_RVA: 0x48d3324
        public double Amount { get; private set; }

        // PORTED_RVA: 0x48d332c
        // PORTED_RVA: 0x48d3334
        public string Name { get; private set; }

        // PORTED_RVA: 0x48d333c
        // PORTED_RVA: 0x48d3344
        public string Description { get; private set; }

        // PORTED_RVA: 0x48d334c
        public string Material { get; }

        // PORTED_RVA: 0x48d3354
        // PORTED_RVA: 0x48d335c
        public bool ShowAmount { get; private set; }

        // PORTED_RVA: 0x48d3364
        public string AmountFormat { get; }

        // PORTED_RVA: 0x48d336c
        // PORTED_RVA: 0x48d3374
        public RewardType RewardType { get; private set; }

        // PORTED_RVA: 0x48d337c
        // PORTED_RVA: 0x48d3384
        public RewardLockType RewardLockType { get; private set; }

        // PORTED_RVA: 0x48d338c
        // PORTED_RVA: 0x48d3394
        public bool ClaimAvailable { get; private set; }

        // PORTED_RVA: 0x48d339c
        // PORTED_RVA: 0x48d33a4
        public bool Claimed { get; private set; }

        // PORTED_RVA: 0x48d33ac
        // PORTED_RVA: 0x48d33b4
        public IInventoryStack InventoryStack { get; private set; }

        // PORTED_RVA: 0x48d33bc
        // PORTED_RVA: 0x48d33c4
        public string ViewId { get; private set; }

        // PORTED_RVA: 0x48d33cc
        // PORTED_RVA: 0x48d33d4
        public bool IsSync { get; private set; }

        // PORTED_RVA: 0x48d33dc
        // PORTED_RVA: 0x48d33e4
        public string SkinGroup { get; private set; }

        // PORTED_RVA: 0x48d33ec
        // PORTED_RVA: 0x48d33f4
        public bool HasPerk { get; private set; }

        // PORTED_RVA: 0x48d33fc
        // PORTED_RVA: 0x48d3404
        public bool IsGlow { get; private set; }

        // PORTED_RVA: 0x48d340c
        // PORTED_RVA: 0x48d3414
        public string IconPrefab { get; private set; }

        // PORTED_RVA: 0x48d341c
        // PORTED_RVA: 0x48d3424
        public int Weight { get; private set; }

        // PORTED_RVA: 0x48d342c
        // PORTED_RVA: 0x48d3434
        public int Rarity { get; private set; }

        // PORTED_RVA: 0x48d343c
        // PORTED_RVA: 0x48d3444
        public int Rank { get; private set; }

        // PORTED_RVA: 0x48d344c
        // PORTED_RVA: 0x48d3458
        public ValueTuple<Sprite, string> Perk { get; private set; }

        // PORTED_RVA: 0x48d3464
        // PORTED_RVA: 0x48d346c
        public string Stats { get; private set; }

        // PORTED_RVA: 0x48d3474
        // PORTED_RVA: 0x48d347c
        public bool DropChanceHasBeenSet { get; private set; }

        // PORTED_RVA: 0x48d3484
        // PORTED_RVA: 0x48d348c
        public float DropChance { get; private set; }

        // PORTED_RVA: 0x48d3494
        // PORTED_RVA: 0x48d349c
        public bool HideWeaponDots { get; private set; }

        // PORTED_RVA: 0x48d34a4
        // PORTED_RVA: 0x48d34ac
        public string WeaponSlotsDots { get; private set; }

        // PORTED_RVA: 0x48d34b4
        // PORTED_RVA: 0x48d34bc
        public MercenaryRewardType MercenaryRewardType { get; private set; }

        // PORTED_RVA: 0x48d34c4
        public List<SingleRewardInfo> NestedRewards { get; }

        // PORTED_RVA: 0x48d34cc
        // PORTED_RVA: 0x48d34d4
        public IRewardPreviewDescription PreviewDescription3D { get; private set; }

        // PORTED_RVA: 0x48d34dc
        // PORTED_RVA: 0x48d34e4
        public string CatRank { get; private set; }

        // PORTED_RVA: 0x48d34f4
        // PORTED_RVA: 0x48d34fc
        public IDictionary<string, object> AdditionalData { get; private set; }

        // PORTED_RVA: 0x48beb34
        public SingleRewardInfo(
            string id,
            string spriteId,
            double amount,
            string name,
            string description,
            string material = default,
            bool showAmount = true,
            string amountFormat = default,
            Action viewAction = default,
            IEnumerable<SingleRewardInfo> nestedRewards = default)
        {
            NestedRewards = new List<SingleRewardInfo>();
            PreviewDescription3D = new EmptyRewardPreviewViewDescription(EmptyRaw.Default);
            AdditionalData = EmptyRaw.Default;
            Id = id;
            AnalyticsId = id;
            ViewId = id;
            SpriteId = spriteId;
            Amount = amount;
            Name = name;
            Description = description;
            Material = material;
            ShowAmount = showAmount;
            AmountFormat = amountFormat;
            NestedRewards.AddRange(nestedRewards ?? CollectionExtension.EmptyList<SingleRewardInfo>.Instance);
            _viewAction = viewAction;
            _amountFormat = string.IsNullOrEmpty(amountFormat)
                ? (IAmountFormatter)new SimpleAmountFormatter(amount)
                : FactoryManager.Factory.Build<IAmountFormatter>(amountFormat, amount);
        }

        // PORTED_RVA: 0x48c565c
        public void SetAnalyticsId(string analyticsId)
        {
            AnalyticsId = analyticsId;
        }

        // PORTED_RVA: 0x48d350c
        private void DebugAddressables()
        {
        }

        // PORTED_RVA: 0x48cdce0
        public void AddAmount(double amount)
        {
            Amount += amount;
            _amountFormat = string.IsNullOrEmpty(AmountFormat)
                ? (IAmountFormatter)new SimpleAmountFormatter(Amount)
                : FactoryManager.Factory.Build<IAmountFormatter>(AmountFormat, Amount);
        }

        // PORTED_RVA: 0x48c567c
        public void SetAdditionalData(IDictionary<string, object> additionalData)
        {
            AdditionalData = additionalData;
        }

        // PORTED_RVA: 0x48d3510
        public void MakeViewAction()
        {
            _viewAction?.Invoke();
        }

        // PORTED_RVA: 0x48c5664
        public void SetInventoryStack(IInventoryStack stack)
        {
            InventoryStack = stack;
        }

        // PORTED_RVA: 0x48c5234
        public void SetRarity(int rarity)
        {
            Rarity = rarity;
        }

        // PORTED_RVA: 0x48c523c
        public void SetWeight(int weight)
        {
            Weight = weight;
        }

        // PORTED_RVA: 0x48c6dc0
        public void SetRank(int rank)
        {
            Rank = rank;
        }

        // PORTED_RVA: 0x48c566c
        public void SetCatRank(string catRank)
        {
            CatRank = catRank;
        }

        // PORTED_RVA: 0x48cb154
        public void SetWeaponDots(bool hideWeaponDots, string weaponSlotsDots)
        {
            WeaponSlotsDots = weaponSlotsDots;
            HideWeaponDots = hideWeaponDots;
        }

        // PORTED_RVA: 0x48cb170
        public void SetPerk(ValueTuple<Sprite, string> perk)
        {
            Perk = perk;
        }

        // PORTED_RVA: 0x48d352c
        public List<ValueTuple<Sprite, string, Color>> GetWeaponSlots(GameManager manager)
        {
            return ShopInboxRewardInfoBuilders.WeaponStackSlotsHelper.GetWeaponSlots(manager, (WeaponInventoryStack)InventoryStack);
        }

        // PORTED_RVA: 0x48d35b8
        public List<Color> GetWeaponSlotsColors(GameManager manager)
        {
            return ShopInboxRewardInfoBuilders.WeaponStackSlotsHelper.GetSlotsColors(manager.References, InventoryStack as WeaponInventoryStack);
        }

        // PORTED_RVA: 0x48cb17c
        public void SetStats(string stats)
        {
            Stats = stats;
        }

        // PORTED_RVA: 0x48d3650
        public string GetFormattedAmount()
        {
            return _amountFormat.GetFormattedAmount();
        }

        // PORTED_RVA: 0x48d36f0
        public void SetSync(bool value)
        {
            IsSync = value;
        }

        // PORTED_RVA: 0x48d36f8
        public void SetSyncSkin(string skinGroupId)
        {
            SkinGroup = skinGroupId;
        }

        // PORTED_RVA: 0x48cb168
        public void SetHasPerk(bool value)
        {
            HasPerk = value;
        }

        // PORTED_RVA: 0x48d3700
        public void SetIconPrefab(string prefab)
        {
            IconPrefab = prefab;
        }

        // PORTED_RVA: 0x48c51f0
        public void SetViewId(string viewId)
        {
            if (!string.IsNullOrEmpty(viewId))
            {
                ViewId = viewId;
            }
        }

        // PORTED_RVA: 0x48c8474
        public void SetGlow(bool isGlow)
        {
            IsGlow = isGlow;
        }

        // PORTED_RVA: 0x48c7b48
        public void SetMercenaryRewardType(MercenaryRewardType type)
        {
            MercenaryRewardType = type;
        }

        // PORTED_RVA: 0x48c6dc8
        public void SetPreview3D(IRewardPreviewDescription previewDescription)
        {
            PreviewDescription3D = previewDescription;
        }

        // PORTED_RVA: 0x48d3708
        public IElementalAttackViewDescription GetElementalAttackViewDescription(References references)
        {
            if (InventoryStack == null)
            {
                return ShopInboxRewardInfoBuilders.WeaponStackSlotsHelper.GetElementalAttackViewDescription(references, Id);
            }
            return ShopInboxRewardInfoBuilders.WeaponStackSlotsHelper.GetElementalAttackViewDescription(references, InventoryStack);
        }

        // PORTED_RVA: 0x48c6a54
        public void SetRewardType(RewardType rewardType)
        {
            RewardType = rewardType;
        }

        // PORTED_RVA: 0x48d3730
        public void SetRewardLockType(RewardLockType rewardLockType)
        {
            RewardLockType = rewardLockType;
        }

        // PORTED_RVA: 0x48ccf7c
        public void SetClaimed(bool claimed)
        {
            Claimed = claimed;
        }

        // PORTED_RVA: 0x48cca60
        public void SetDropChance(float chance)
        {
            DropChance = chance;
            DropChanceHasBeenSet = true;
        }

        // PORTED_RVA: 0x48d3738
        public void SetClaimAvailable(bool available)
        {
            ClaimAvailable = available;
        }
    }
}
