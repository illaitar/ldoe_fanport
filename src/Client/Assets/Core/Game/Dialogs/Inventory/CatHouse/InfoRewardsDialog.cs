// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CatHouse.InfoRewardsDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any.Addressable;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.CatHouse
{
    public class InfoRewardsDialog : ModalDialogController
    {
        [SerializeField]
        private InfoRewardsDialogContainer _container;

        private InfoRewardsDialogDescription _dialogDescription;
        private IList<RewardCell> _rewardCells;

        // PORTED_RVA: 0x5162498
        protected override void OnShow()
        {
            _dialogDescription = new InfoRewardsDialogDescription(string.Empty, _description?.Params);
            _container.Title.text = LocalizationManager.GetTermTranslation(_dialogDescription.Title, true, 0, true, false, null, null, true);
            DrawRewards();
        }

        // PORTED_RVA: 0x5162a1c
        private void DrawRewards()
        {
            BundleLoader loader = _manager.LoadManager.GetLoader(LoaderType.Other);
            RewardCell rewardCellTemplate = loader.Get<GameObject>("prefab_GeneralItemCellBig").GetComponent<RewardCell>();
            _rewardCells = new List<RewardCell>();

            for (int i = 0; i < _dialogDescription.Rewards.Count && i < _container.GroupsParents.Length; i++)
            {
                IArguments arguments = _manager.EntityContext.Arguments;
                arguments.Set("show_drop_chances", true);
                IEnumerable<SingleRewardInfo> rewards = _dialogDescription.Rewards[i]
                    .GetInfo(_manager, arguments, true)
                    .OrderByDescending(info => info.DropChance);

                foreach (SingleRewardInfo rewardInfo in rewards)
                {
                    rewardInfo.SetDropChance(rewardInfo.DropChance * 100f);
                    _rewardCells.Add(CreateRewardCell(_container.GroupsParents[i], rewardCellTemplate, rewardInfo));
                }

                if (i < _container.GroupsTitles.Length)
                {
                    string groupTerm = LocalizationManager.GetTermTranslation(_dialogDescription.GroupTerm, true, 0, true, false, null, null, true);
                    _container.GroupsTitles[i].SetText(string.Format(groupTerm, i + 1));
                }
            }
        }

        // PORTED_RVA: 0x51632a4
        private RewardCell CreateRewardCell(RectTransform root, RewardCell rewardCellTemplate, SingleRewardInfo rewardInfo)
        {
            RewardCell cell = Instantiate(rewardCellTemplate, root, false);
            cell.Init(_manager, rewardInfo);
            cell.Draw();
            return cell;
        }

        // PORTED_RVA: 0x5163364
        private void ClearRewardsCells()
        {
            foreach (RewardCell cell in _rewardCells)
            {
                cell.Dispose();
                Destroy(cell.gameObject);
            }

            _rewardCells.Clear();
        }

        // PORTED_RVA: 0x51636dc
        protected override void OnNativeReturn()
        {
            OnBackgroundButtonClick();
        }

        // PORTED_RVA: 0x51636ec
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x5163780
        protected override void OnDispose()
        {
            ClearRewardsCells();
            base.OnDispose();
        }

        // PORTED_RVA: 0x516379c
        public InfoRewardsDialog()
        {
        }
    }
}
