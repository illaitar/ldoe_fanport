// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CatHouse.CatRewardsInfoDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any.Addressable;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Features.InfoView;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward.WeightReward;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.CatHouse
{
    public class CatRewardsInfoDialog : ModalDialogController
    {
        [SerializeField]
        private CatRewardsInfoDialogContainer _container;

        private CatRewardsInfoDescription _dialogDescription;
        private Dictionary<int, List<SingleRewardInfo>> _rewardsByRank;
        private readonly List<CatRewardsTabController> _tabControllers = new List<CatRewardsTabController>();
        private Selection<int> _rankSelection;

        // PORTED_RVA: 0x5163910
        protected override void OnShow()
        {
            _dialogDescription = new CatRewardsInfoDescription(string.Empty, _description?.Params);
            _container.Title.text = LocalizationManager.GetTermTranslation(_dialogDescription.Title, true, 0, true, false, null, null, true);

            _rankSelection = new Selection<int>();
            _rankSelection.Item = 1;

            PrepareRewardData();
            InitTabs();
            InitAdapter();

            _rankSelection.Selected += OnRankChanged;
            ShowRank(_rankSelection.Item);
        }

        // PORTED_RVA: 0x5163b4c
        private void PrepareRewardData()
        {
            _rewardsByRank = new Dictionary<int, List<SingleRewardInfo>>();
            Dictionary<int, Dictionary<string, IWeightReward>> rewardsByRank = _manager.Player.CatsModel.GetRewardsByRank();
            foreach (KeyValuePair<int, Dictionary<string, IWeightReward>> pair in rewardsByRank)
            {
                (int rank, Dictionary<string, IWeightReward> rewards) = pair;
                _rewardsByRank[rank] = BuildRewardInfos(rewards);
            }
        }

        // PORTED_RVA: 0x5163d70
        private void InitTabs()
        {
            foreach (KeyValuePair<int, List<SingleRewardInfo>> pair in _rewardsByRank)
            {
                (int rank, List<SingleRewardInfo> _) = pair;
                if (rank > _container.TabsContainers.Length)
                {
                    break;
                }

                CatRewardsTabController tabController = new CatRewardsTabController(rank, _rankSelection, _container.TabsContainers[rank - 1]);
                tabController.Activate();
                _tabControllers.Add(tabController);
            }
        }

        // PORTED_RVA: 0x516401c
        private void InitAdapter()
        {
            BundleLoader loader = _manager.LoadManager.GetLoader(LoaderType.Other);
            GameObject prefab = loader.Get<GameObject>("prefab_CatRewardInfoCell");
            CatRewardCell cellPrefab = prefab.GetComponent<CatRewardCell>();
            InfoItemListOSAAdapter adapter = _container.OsaAdapter;
            adapter.SetItems(_manager, _rewardsByRank[1], cellPrefab, adapter.Parameters.RowPrefab, adapter.Parameters.ItemsPerRow);
        }

        // PORTED_RVA: 0x5164ca4
        private void OnRankChanged(Selection<int> self, int oldRank, int newRank)
        {
            ShowRank(newRank);
        }

        // PORTED_RVA: 0x5164138
        private void ShowRank(int rank)
        {
            if (!_rewardsByRank.TryGetValue(rank, out List<SingleRewardInfo> rewards))
            {
                return;
            }

            _container.OsaAdapter.ResetData(rewards);
            _container.OsaAdapter.Refresh(false, false);
        }

        // PORTED_RVA: 0x51641f0
        private List<SingleRewardInfo> BuildRewardInfos(Dictionary<string, IWeightReward> rankRewards)
        {
            float totalWeight = 0f;
            foreach (KeyValuePair<string, IWeightReward> pair in rankRewards)
            {
                totalWeight += (float)pair.Value.Weight.Generate(_manager.Player);
            }

            Dictionary<string, (SingleRewardInfo, List<(double, float)>)> grouped = new Dictionary<string, (SingleRewardInfo, List<(double, float)>)>();
            foreach (KeyValuePair<string, IWeightReward> pair in rankRewards)
            {
                SingleRewardInfo info = pair.Value.Reward.GetInfo(_manager).First();
                double weight = pair.Value.Weight.Generate(_manager.Player);
                float chance = totalWeight > 0f ? ((float)weight / totalWeight) * 100f : 0f;

                if (!grouped.TryGetValue(info.Id, out (SingleRewardInfo, List<(double, float)>) entry))
                {
                    entry = (info, new List<(double, float)>());
                    grouped[info.Id] = entry;
                }

                entry.Item2.Add((info.Amount, chance));
            }

            List<SingleRewardInfo> result = new List<SingleRewardInfo>();
            foreach (KeyValuePair<string, (SingleRewardInfo, List<(double, float)>)> pair in grouped)
            {
                (string _, (SingleRewardInfo info, List<(double, float)> variants)) = pair;
                string variantsText = string.Join(", ", variants.Select(v =>
                    string.Format("{0} {1} - <color=#F5F3EB>{2:F1}%</color>", v.Item1, LocalizationManager.GetTermTranslation("ui_unit_counter_label", true, 0, true, false, null, null, true), v.Item2)));
                result.Add(new SingleRewardInfo(info.Id, info.SpriteId, info.Amount, info.Name, variantsText));
            }

            return result;
        }

        // PORTED_RVA: 0x5164cac
        protected override void OnHide()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x5164ecc
        protected override void OnNativeReturn()
        {
            OnBackgroundButtonClick();
        }

        // PORTED_RVA: 0x5164edc
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x5164f70
        protected override void OnDispose()
        {
            base.OnDispose();
            InnerDispose();
        }

        // PORTED_RVA: 0x5164cc8
        private void InnerDispose()
        {
            _rankSelection.Selected -= OnRankChanged;
            foreach (CatRewardsTabController controller in _tabControllers)
            {
                controller.Deactivate();
            }

            _tabControllers.Clear();
            _rewardsByRank.Clear();
        }

        // PORTED_RVA: 0x5164f8c
        public CatRewardsInfoDialog()
        {
        }
    }
}
