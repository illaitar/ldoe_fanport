// PORTED_CLASS: Assets.Core.Game.Dialogs.ArenaDialog.ArenaDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.ArenaDialog.Descriptions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Models.Content;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.ArenaDialog
{
    public class ArenaDialog : DialogController, ICancelHandler, IEventSystemHandler
    {
        public ArenaDialogContainer Container;
        private readonly Selection<ArenaItemViewDescription> _selection = new Selection<ArenaItemViewDescription>();
        private ArenaViewDescription _viewDescription;

        // PORTED_RVA: 0x52d35c4
        public override string DialogId => "arena";

        // PORTED_RVA: 0x52d3604
        protected override GameObject GetRoot()
        {
            return Container.Root;
        }

        // PORTED_RVA: 0x52d361c
        protected override void OnInit()
        {
            Container.CloseButton.onClick.AddListener(OnNativeReturn);
            Container.FightButton.onClick.AddListener(OnFightClick);
        }

        // PORTED_RVA: 0x52d3714
        protected override void OnShow()
        {
            Container.Root.SetActive(true);
            string contentViewId = GetParam<string>("content_view");
            ContentView contentView = Manager.References.ContentViews[contentViewId];
            _viewDescription = new ArenaViewDescription(contentView.ParamsNode);
            for (int i = 0; i < _viewDescription.Items.Count; i++)
            {
                Container.Items[i].Init(Manager, _selection, _viewDescription.Items[i]);
            }

            _selection.Item = _viewDescription.Items.FirstOrDefault();
            UpdateViewState();
            Attach();
        }

        // PORTED_RVA: 0x52d40f8
        private void UpdateViewState()
        {
            Container.FightButton.interactable = CheckToFight();
            UpdateRewards();
        }

        // PORTED_RVA: 0x52d423c
        private void UpdateRewards()
        {
            int i = 0;
            foreach (SingleRewardInfo reward in GetRewards())
            {
                if (i >= Container.RewardCells.Length)
                {
                    break;
                }

                Container.RewardCells[i].Dispose();
                Container.RewardCells[i].Init(Manager, reward);
                Container.RewardCells[i].Draw();
                i++;
            }

            for (; i < Container.RewardCells.Length; i++)
            {
                Container.RewardCells[i].Hide();
            }
        }

        // PORTED_RVA: 0x52d4660
        private IEnumerable<SingleRewardInfo> GetRewards()
        {
            foreach (IReward reward in _selection.Item.Rewards)
            {
                IEnumerable<SingleRewardInfo> info = FactoryManager.Factory.Build<IRewardInfo>(reward.Type, Manager, reward).GetInfo();
                if (info.Any())
                {
                    yield return info.FirstOrDefault();
                }
            }
        }

        // PORTED_RVA: 0x52d41e0
        private bool CheckToFight()
        {
            return _selection.Item != null && _selection.Item.CheckToFight(Player);
        }

        // PORTED_RVA: 0x52d4800
        protected override void OnHide()
        {
            Container.Root.SetActive(false);
            InnerDispose();
        }

        // PORTED_RVA: 0x52d48a8
        private void OnSelected(
            Selection<ArenaItemViewDescription> self,
            ArenaItemViewDescription oldItem,
            ArenaItemViewDescription newItem)
        {
            if (newItem != oldItem)
            {
                UpdateViewState();
            }
        }

        // PORTED_RVA: 0x52d48b8
        private void OnFightClick()
        {
            Container.FightButton.interactable = false;
            StartFightAction();
        }

        // PORTED_RVA: 0x52d48ec
        private void StartFightAction()
        {
            if (!CheckToFight())
            {
                return;
            }

            _selection.Item.StartFight(Player);
            Manager.SoundManager.PlaySound(_viewDescription.StartSound);
            CloseDialog();
        }

        // PORTED_RVA: 0x52d4a70
        public void OnCancel(BaseEventData eventData)
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x52d4a78
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x52d413c
        private void Attach()
        {
            _selection.Selected += OnSelected;
        }

        // PORTED_RVA: 0x52d4a80
        private void Detach()
        {
            _selection.Selected -= OnSelected;
        }

        // PORTED_RVA: 0x52d4834
        private void InnerDispose()
        {
            Detach();
            for (int i = 0; i < Container.Items.Length; i++)
            {
                Container.Items[i].Dispose();
            }
        }

        // PORTED_RVA: 0x52d4b24
        protected override void OnDispose()
        {
            StopAllCoroutines();
            Container.CloseButton.onClick.RemoveListener(OnNativeReturn);
            Container.FightButton.onClick.RemoveListener(OnFightClick);
            InnerDispose();
        }

        // PORTED_RVA: 0x52d4c30
        public ArenaDialog()
        {
        }
    }
}
