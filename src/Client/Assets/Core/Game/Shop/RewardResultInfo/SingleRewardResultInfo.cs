// PORTED_CLASS: Assets.Core.Game.Shop.RewardResultInfo.SingleRewardResultInfo
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.SyncRewardInfo;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Game.Shop.RewardResultInfo
{
    public class SingleRewardResultInfo
    {
        // PORTED_RVA: 0x48c18bc
        // PORTED_RVA: 0x48c18c4
        public string Id { get; private set; }

        // PORTED_RVA: 0x48c18cc
        // PORTED_RVA: 0x48c18d4
        public string SpriteId { get; private set; }

        // PORTED_RVA: 0x48c18dc
        // PORTED_RVA: 0x48c18e4
        public double Amount { get; private set; }

        // PORTED_RVA: 0x48c18ec
        // PORTED_RVA: 0x48c18f4
        public string Name { get; private set; }

        // PORTED_RVA: 0x48c18fc
        // PORTED_RVA: 0x48c1904
        public string Description { get; private set; }

        // PORTED_RVA: 0x48c190c
        // PORTED_RVA: 0x48c1914
        public string Material { get; private set; }

        // PORTED_RVA: 0x48c191c
        // PORTED_RVA: 0x48c1924
        public IInventoryStack InventoryStack { get; private set; }

        // PORTED_RVA: 0x48c192c
        // PORTED_RVA: 0x48c1934
        public string WeaponSlots { get; private set; }

        // PORTED_RVA: 0x48c193c
        // PORTED_RVA: 0x48c1944
        public bool HidePoints { get; private set; }

        // PORTED_RVA: 0x48c194c
        // PORTED_RVA: 0x48c1954
        public bool IsMerged { get; private set; }

        // PORTED_RVA: 0x48c195c
        public bool IsNotEmpty => !string.IsNullOrEmpty(SpriteId);

        // PORTED_RVA: 0x48c197c
        // PORTED_RVA: 0x48c1984
        public string ViewId { get; private set; }

        // PORTED_RVA: 0x48c198c
        // PORTED_RVA: 0x48c1994
        public string CatRank { get; private set; }

        // PORTED_RVA: 0x48c199c
        // PORTED_RVA: 0x48c19a4
        public bool IsReplaced { get; private set; }

        // PORTED_RVA: 0x48c19ac
        // PORTED_RVA: 0x48c19b4
        public SingleRewardInfo ReplaceableRewardInfo { get; private set; }

        // PORTED_RVA: 0x48c19bc
        // PORTED_RVA: 0x48c19c4
        public MercenaryRewardType MercenaryRewardType { get; private set; }

        // PORTED_RVA: 0x48bfe70
        public SingleRewardResultInfo(string id, string spriteId, double amount, string name, string description, string material = default)
        {
            Id = id;
            SpriteId = spriteId;
            Amount = amount;
            Name = name;
            Description = description;
            Material = material;
        }

        // PORTED_RVA: 0x48c0778
        public void SetReplaceableReward(SingleRewardInfo replaceableRewardInfo)
        {
            ReplaceableRewardInfo = replaceableRewardInfo;
            IsReplaced = true;
        }

        // PORTED_RVA: 0x48c19cc
        public void SetWeaponInfo(WeaponInventoryStack stack, string weaponSlots, bool hidePoints)
        {
            InventoryStack = stack;
            WeaponSlots = weaponSlots;
            HidePoints = hidePoints;
        }

        // PORTED_RVA: 0x48c1a08
        public void SetViewId(string viewId)
        {
            ViewId = viewId;
        }

        // PORTED_RVA: 0x48c1a10
        public static IEnumerable<SingleRewardResultInfo> Merge(IList<SingleRewardResultInfo> rewardResultInfos)
        {
            for (int i = 0; i < rewardResultInfos.Count; i++)
            {
                SingleRewardResultInfo current = rewardResultInfos[i];
                for (int j = i; j < rewardResultInfos.Count; j++)
                {
                    SingleRewardResultInfo other = rewardResultInfos[j];
                    if (current != other && !other.IsMerged)
                    {
                        current.TryToMerge(other);
                    }
                }
            }
            return rewardResultInfos.Where(resultInfo => !resultInfo.IsMerged);
        }

        // PORTED_RVA: 0x48c1d00
        private void TryToMerge(SingleRewardResultInfo otherRewardResultInfo)
        {
            if (!otherRewardResultInfo.IsMerged && CheckSimilarity(otherRewardResultInfo))
            {
                Merge(otherRewardResultInfo);
            }
        }

        // PORTED_RVA: 0x48c1db4
        private void Merge(SingleRewardResultInfo otherRewardResultInfo)
        {
            otherRewardResultInfo.SetMerged();
            Amount += otherRewardResultInfo.Amount;
        }

        // PORTED_RVA: 0x48c1ddc
        private void SetMerged()
        {
            IsMerged = true;
        }

        // PORTED_RVA: 0x48c1d50
        private bool CheckSimilarity(SingleRewardResultInfo otherRewardResultInfo)
        {
            if (otherRewardResultInfo.Id != Id || otherRewardResultInfo.WeaponSlots != WeaponSlots)
            {
                return false;
            }
            return CheckStackSimilarity(otherRewardResultInfo);
        }

        // PORTED_RVA: 0x48c1de8
        private bool CheckStackSimilarity(SingleRewardResultInfo otherRewardResultInfo)
        {
            if (otherRewardResultInfo.InventoryStack == null && InventoryStack == null)
            {
                return true;
            }
            if (otherRewardResultInfo.InventoryStack != null && InventoryStack != null)
            {
                return otherRewardResultInfo.InventoryStack.Id == InventoryStack.Id;
            }
            return false;
        }

        // PORTED_RVA: 0x48c1f24
        public void SetMercenaryRewardType(MercenaryRewardType type)
        {
            MercenaryRewardType = type;
        }

        // PORTED_RVA: 0x48bff10
        public void SetInventoryStack(IInventoryStack stack)
        {
            InventoryStack = stack;
        }

        // PORTED_RVA: 0x48bff18
        public void SetCatRank(string catRank)
        {
            CatRank = catRank;
        }
    }
}
