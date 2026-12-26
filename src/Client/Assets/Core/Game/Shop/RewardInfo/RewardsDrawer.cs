// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.RewardsDrawer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Manager;
using Core.Game.Shop.Controllers.Abonement;
using Framework.Legacy.Core.Either;
using UnityEngine;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public static class RewardsDrawer
    {
        // PORTED_RVA: 0x48f3f18
        public static void DrawRewards(GameManager manager, IReadOnlyList<RewardCell> rewardCells, IEnumerable<SingleRewardInfo> rewardInfos)
        {
            if (rewardCells.Count == 0)
            {
                return;
            }

            int i = 0;
            foreach (SingleRewardInfo info in rewardInfos)
            {
                if (i >= rewardCells.Count)
                {
                    break;
                }

                if (!rewardCells[i].InitedController)
                {
                    rewardCells[i].Init(manager, info);
                }

                rewardCells[i].SetRewardInfo(info);
                rewardCells[i].SetTooltipEnableState(true);
                rewardCells[i].Draw();
                i++;
            }

            for (; i < rewardCells.Count; i++)
            {
                rewardCells[i].Dispose();
            }
        }

        // PORTED_RVA: 0x681ebc4
        public static IList<T> CreateAndDrawRewards<T>(GameManager manager, IEnumerable<SingleRewardInfo> rewardInfos, Transform parent, IEither<string, GameObject> rewardCellPrefabInfo, Action<T, SingleRewardInfo> setupCallback = default) where T : RewardCell
        {
            List<T> result = new List<T>();
            GameObject prefabGo = rewardCellPrefabInfo.IsLeft
                ? manager.LoadManager.GetLoader(LoaderType.Other).Get<GameObject>(rewardCellPrefabInfo.AsLeft)
                : rewardCellPrefabInfo.AsRight;
            T prefab = prefabGo.GetComponent<T>();

            foreach (SingleRewardInfo info in rewardInfos)
            {
                if (info.Amount == 0.0)
                {
                    continue;
                }

                T cell = UnityEngine.Object.Instantiate(prefab, parent);
                cell.Init(manager, info);
                cell.SetTooltipEnableState(true);
                setupCallback?.Invoke(cell, info);
                cell.Draw();
                result.Add(cell);
            }

            return result;
        }

        // PORTED_RVA: 0x48f45f8
        public static void CreateAndPrepareAnimationAbonementRewards(GameManager manager, IList<ShopAbonementGetRewardItemController> rewardCells, IEnumerable<SingleRewardInfo> rewardInfos)
        {
            SingleRewardInfo[] infos = rewardInfos.ToArray();
            int missing = infos.Length - rewardCells.Count;
            for (int j = 0; j < missing; j++)
            {
                rewardCells.Add(UnityEngine.Object.Instantiate(rewardCells[0], rewardCells[0].Container.RootTransform.parent));
            }

            int i = 0;
            for (; i < infos.Length; i++)
            {
                if (!rewardCells[i].InitedController)
                {
                    rewardCells[i].Init(manager, infos[i]);
                }

                rewardCells[i].PrepareToAnimation();
            }

            for (; i < rewardCells.Count; i++)
            {
                rewardCells[i].Dispose();
            }
        }

        // PORTED_RVA: 0x48f4aac
        public static int GetRewardsGridState(int rewardsCount)
        {
            if (rewardsCount < 2)
            {
                return rewardsCount == 1 ? 0 : 4;
            }

            if (rewardsCount < 5)
            {
                return 1;
            }

            switch (rewardsCount)
            {
                case 5:
                case 6:
                    return 0;
                case 7:
                case 8:
                    return 1;
                case 9:
                case 10:
                    return 2;
                case 11:
                case 12:
                    return 3;
                case 13:
                case 14:
                    return 4;
                case 15:
                    return 2;
                default:
                    return 4;
            }
        }
    }
}
