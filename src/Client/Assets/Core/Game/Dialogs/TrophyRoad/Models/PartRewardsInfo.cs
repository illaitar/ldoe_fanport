// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.Models.PartRewardsInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Shop.RewardInfo;

namespace Assets.Core.Game.Dialogs.TrophyRoad.Models
{
    public struct PartRewardsInfo
    {
        // PORTED_RVA: 0x4df354c
        // PORTED_RVA: 0x4df3554
        public IEnumerable<SingleRewardInfo> FreeRewardsInfo { get; set; }

        // PORTED_RVA: 0x4df355c
        // PORTED_RVA: 0x4df3564
        public IEnumerable<SingleRewardInfo> FreeSyncRewardsInfo { get; set; }

        // PORTED_RVA: 0x4df356c
        // PORTED_RVA: 0x4df3574
        public IEnumerable<SingleRewardInfo> PremiumRewardsInfo { get; set; }

        // PORTED_RVA: 0x4df357c
        // PORTED_RVA: 0x4df3584
        public IEnumerable<SingleRewardInfo> PremiumSyncRewardsInfo { get; set; }

        // PORTED_RVA: 0x4df358c
        // PORTED_RVA: 0x4df3594
        public bool ClaimAvailable { get; set; }

        // PORTED_RVA: 0x4df359c
        // PORTED_RVA: 0x4df35a4
        public bool IsFreeRewardsClaimed { get; set; }

        // PORTED_RVA: 0x4df35ac
        // PORTED_RVA: 0x4df35b4
        public bool IsFreeSyncRewardsClaimed { get; set; }

        // PORTED_RVA: 0x4df35bc
        // PORTED_RVA: 0x4df35c4
        public bool IsPremiumRewardsClaimed { get; set; }

        // PORTED_RVA: 0x4df35cc
        // PORTED_RVA: 0x4df35d4
        public bool IsPremiumSyncRewardsClaimed { get; set; }

        // PORTED_RVA: 0x4df35dc
        // PORTED_RVA: 0x4df35e4
        public bool FreeRewardsShowSyncFirst { get; set; }

        // PORTED_RVA: 0x4df35ec
        // PORTED_RVA: 0x4df35f4
        public bool PremiumRewardsShowSyncFirst { get; set; }

        // PORTED_RVA: 0x4df35fc
        // PORTED_RVA: 0x4df3604
        public bool IsPremiumAvailable { get; set; }

        // PORTED_RVA: 0x4df360c
        // PORTED_RVA: 0x4df3614
        public bool IsFreeRewardsLocked { get; set; }

        // PORTED_RVA: 0x4df361c
        public bool IsAnyReadyForClaim()
        {
            return !IsFreeRewardsClaimed || !IsFreeSyncRewardsClaimed || (IsPremiumAvailable && (!IsPremiumSyncRewardsClaimed || !IsPremiumRewardsClaimed));
        }

        // PORTED_RVA: 0x4df365c
        public void CopyAllRewardsTo(List<SingleRewardInfo> destination)
        {
            if (destination == null)
            {
                throw new ArgumentNullException(nameof(destination));
            }

            destination.Clear();
            CopyRewardsTo(destination, false, FreeRewardsShowSyncFirst);
            CopyRewardsTo(destination, true, PremiumRewardsShowSyncFirst);
        }

        // PORTED_RVA: 0x4df372c
        private void CopyRewardsTo(List<SingleRewardInfo> destination, bool premium, bool syncFirst)
        {
            IEnumerable<SingleRewardInfo> primary = premium ? PremiumRewardsInfo : FreeRewardsInfo;
            IEnumerable<SingleRewardInfo> sync = premium ? PremiumSyncRewardsInfo : FreeSyncRewardsInfo;
            bool primaryClaimed = premium ? IsPremiumRewardsClaimed : IsFreeRewardsClaimed;
            bool syncClaimed = premium ? IsPremiumSyncRewardsClaimed : IsFreeSyncRewardsClaimed;
            if (syncFirst)
            {
                AppendRewards(destination, sync, premium, syncClaimed);
                AppendRewards(destination, primary, premium, primaryClaimed);
            }
            else
            {
                AppendRewards(destination, primary, premium, primaryClaimed);
                AppendRewards(destination, sync, premium, syncClaimed);
            }
        }

        // PORTED_RVA: 0x4df3804
        private void AppendRewards(List<SingleRewardInfo> destination, IEnumerable<SingleRewardInfo> source, bool premium, bool claimed)
        {
            if (source is IReadOnlyList<SingleRewardInfo> list)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    SingleRewardInfo reward = list[i];
                    ApplyRewardState(reward, premium, claimed);
                    destination.Add(reward);
                }

                return;
            }

            foreach (SingleRewardInfo reward in source)
            {
                ApplyRewardState(reward, premium, claimed);
                destination.Add(reward);
            }
        }

        // PORTED_RVA: 0x4df3cd4
        private void ApplyRewardState(SingleRewardInfo reward, bool premium, bool claimed)
        {
            reward.SetRewardType(reward.RewardType >= RewardType.BluePrint ? reward.RewardType : (premium ? RewardType.Premium : RewardType.Common));
            reward.SetRewardLockType(premium && !IsPremiumAvailable ? RewardLockType.Premium : (IsFreeRewardsLocked ? RewardLockType.Common : RewardLockType.Unlock));
            reward.SetClaimed(claimed);
            reward.SetClaimAvailable(ClaimAvailable && (!premium || IsPremiumAvailable));
        }

        // PORTED_RVA: 0x4df3d80
        public IEnumerable<SingleRewardInfo> GetAllRewardsInfo()
        {
            foreach (SingleRewardInfo reward in GetFreeRewardsInfo())
            {
                yield return reward;
            }

            foreach (SingleRewardInfo reward in GetPremiumRewardsInfo())
            {
                yield return reward;
            }
        }

        // PORTED_RVA: 0x4df3e40
        public IEnumerable<SingleRewardInfo> GetFreeRewardsInfo()
        {
            if (FreeRewardsShowSyncFirst)
            {
                foreach (SingleRewardInfo reward in GetSyncFreeRewardsInfo())
                {
                    yield return reward;
                }

                foreach (SingleRewardInfo reward in GetSingleFreeRewardsInfo())
                {
                    yield return reward;
                }
            }
            else
            {
                foreach (SingleRewardInfo reward in GetSingleFreeRewardsInfo())
                {
                    yield return reward;
                }

                foreach (SingleRewardInfo reward in GetSyncFreeRewardsInfo())
                {
                    yield return reward;
                }
            }
        }

        // PORTED_RVA: 0x4df3f00
        private IEnumerable<SingleRewardInfo> GetSyncFreeRewardsInfo()
        {
            foreach (SingleRewardInfo reward in FreeSyncRewardsInfo)
            {
                ApplyRewardState(reward, false, IsFreeSyncRewardsClaimed);
                yield return reward;
            }
        }

        // PORTED_RVA: 0x4df3fc0
        private IEnumerable<SingleRewardInfo> GetSingleFreeRewardsInfo()
        {
            foreach (SingleRewardInfo reward in FreeRewardsInfo)
            {
                ApplyRewardState(reward, false, IsFreeRewardsClaimed);
                yield return reward;
            }
        }

        // PORTED_RVA: 0x4df4080
        public IEnumerable<SingleRewardInfo> GetPremiumRewardsInfo()
        {
            if (PremiumRewardsShowSyncFirst)
            {
                foreach (SingleRewardInfo reward in GetSyncPremiumRewardsInfo())
                {
                    yield return reward;
                }

                foreach (SingleRewardInfo reward in GetSinglePremiumRewardsInfo())
                {
                    yield return reward;
                }
            }
            else
            {
                foreach (SingleRewardInfo reward in GetSinglePremiumRewardsInfo())
                {
                    yield return reward;
                }

                foreach (SingleRewardInfo reward in GetSyncPremiumRewardsInfo())
                {
                    yield return reward;
                }
            }
        }

        // PORTED_RVA: 0x4df4140
        private IEnumerable<SingleRewardInfo> GetSyncPremiumRewardsInfo()
        {
            foreach (SingleRewardInfo reward in PremiumSyncRewardsInfo)
            {
                ApplyRewardState(reward, true, IsPremiumSyncRewardsClaimed);
                yield return reward;
            }
        }

        // PORTED_RVA: 0x4df4200
        private IEnumerable<SingleRewardInfo> GetSinglePremiumRewardsInfo()
        {
            foreach (SingleRewardInfo reward in PremiumRewardsInfo)
            {
                ApplyRewardState(reward, true, IsPremiumRewardsClaimed);
                yield return reward;
            }
        }
    }
}
