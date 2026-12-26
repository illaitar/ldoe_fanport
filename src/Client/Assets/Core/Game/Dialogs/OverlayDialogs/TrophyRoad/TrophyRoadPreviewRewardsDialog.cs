// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.TrophyRoad.TrophyRoadPreviewRewardsDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.TrophyRoad;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.TrophyRoad
{
    public class TrophyRoadPreviewRewardsDialog : ModalDialogController
    {
        [SerializeField]
        private TrophyRoadPreviewRewardsDialogContainer _container;

        private readonly List<(TrophyRoadPartRewardCell, TrophyRoadRewardPreviewData, SingleRewardInfo)> _cells =
            new List<(TrophyRoadPartRewardCell, TrophyRoadRewardPreviewData, SingleRewardInfo)>();

        private GameObject _premiumPrefab;
        private GameObject _commonPrefab;

        // PORTED_RVA: 0x4f292e0
        protected override void OnInit()
        {
            var loader = _manager.LoadManager.GetLoader(LoaderType.Dialogs);
            _premiumPrefab = loader.Get<GameObject>("prefab_PremiumRewardCellPreview");
            _commonPrefab = loader.Get<GameObject>("prefab_RewardCellPreview");
        }

        // PORTED_RVA: 0x4f293b0
        protected override void OnShow()
        {
            _container.CaptionLocalize.Term = GetParam<string>("title_term");
            _container.DescriptionLocalize.Term = GetParam<string>("description_term");
            var rewards = GetParam<IEnumerable<TrophyRoadRewardPreviewData>>("rewards");
            _cells.AddRange(BuildCells(rewards, _commonPrefab, _premiumPrefab, _container.CellsRoot));
            InitCells(_cells, _manager);
            foreach (var (cell, _, _) in _cells)
            {
                cell.Draw();
            }

            Attach();
        }

        // PORTED_RVA: 0x4f2a090
        private void OnPremiumStateChanged()
        {
            foreach (var (cell, data, _) in _cells)
            {
                var state = TrophyRoadHelper.GetRewardState(_manager.Player, data);
                cell.SetCellState(state);
            }
        }

        // PORTED_RVA: 0x4f29624
        private IEnumerable<(TrophyRoadPartRewardCell, TrophyRoadRewardPreviewData, SingleRewardInfo)> BuildCells(
            IEnumerable<TrophyRoadRewardPreviewData> rewards,
            GameObject commonPrefab,
            GameObject premiumPrefab,
            Transform cellsRoot)
        {
            var result = new List<(TrophyRoadPartRewardCell, TrophyRoadRewardPreviewData, SingleRewardInfo)>(rewards.Count());
            foreach (var reward in rewards)
            {
                var prefab = reward.RewardType != RewardType.Common ? premiumPrefab : commonPrefab;
                foreach (var info in reward.RewardsInfos)
                {
                    var cell = BuildSingleCell(prefab, cellsRoot);
                    result.Add((cell, reward, info));
                }
            }

            return result;
        }

        // PORTED_RVA: 0x4f2a20c
        private static TrophyRoadPartRewardCell BuildSingleCell(GameObject prefab, Transform root)
        {
            return Object.Instantiate(prefab, root).GetComponent<TrophyRoadPartRewardCell>();
        }

        // PORTED_RVA: 0x4f29c88
        private static void InitCells(
            IEnumerable<(TrophyRoadPartRewardCell, TrophyRoadRewardPreviewData, SingleRewardInfo)> cells,
            GameManager manager)
        {
            foreach (var (cell, data, info) in cells)
            {
                cell.Init(manager, info);
                cell.SetCellState(TrophyRoadHelper.GetRewardState(manager.Player, data));
            }
        }

        // PORTED_RVA: 0x4f2a2ac
        protected override void OnNativeReturn()
        {
            if (IsShow)
            {
                Hide();
            }
        }

        // PORTED_RVA: 0x4f29f90
        private void Attach()
        {
            _manager.Player.TrophyRoad.PremiumStateChanged += OnPremiumStateChanged;
        }

        // PORTED_RVA: 0x4f2a2b4
        private void Detach()
        {
            _manager.Player.TrophyRoad.PremiumStateChanged -= OnPremiumStateChanged;
        }

        // PORTED_RVA: 0x4f2a3b4
        protected override void OnHidden()
        {
            Detach();
            base.OnHidden();
            foreach (var (cell, _, _) in _cells)
            {
                cell.Dispose();
            }

            _cells.Clear();
        }

        // PORTED_RVA: 0x4f2a540
        protected override void OnDispose()
        {
            Detach();
        }

        // PORTED_RVA: 0x4f2a55c
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4f2a5f0
        public TrophyRoadPreviewRewardsDialog()
        {
        }
    }
}
