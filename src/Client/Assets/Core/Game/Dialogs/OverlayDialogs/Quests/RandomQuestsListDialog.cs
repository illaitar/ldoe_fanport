// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Quests.RandomQuestsListDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Content;
using Assets.Core.Models.Resources;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Quests
{
    public class RandomQuestsListDialog : ModalDialogController
    {
        public CustomText Title;
        public Image Portrait;
        [Space]
        public CustomText Message;
        public List<QuestItemController> Items;
        [Space]
        public Button CompleteQuestButton;
        public GameObject RewardInfoGo;
        private Selection<QuestItemController> _currentQuest;
        private RandomQuestsViewDescription _description;
        private int _actualPeriod;
        private bool _completed;
        private int _nowPeriod;
        private bool _rewardTaken;
        private IResource _rewardTakenResource;

        // PORTED_RVA: 0x4f77608
        protected override void OnInit()
        {
            base.OnInit();
            _currentQuest = new Selection<QuestItemController>();
        }

        // PORTED_RVA: 0x4f77690
        public void Setup(string contentId)
        {
            _currentQuest.Item = null;
            ContentView contentView = _manager.References.ContentViews[contentId];
            _description = new RandomQuestsViewDescription(contentView.ParamsNode);
            _rewardTakenResource = _manager.Player.Resources[_description.RewardTakenResourceId];
            double actualPeriodAmount = _manager.Player.Resources[_description.ActualPeriodResource].GetAmount();
            _actualPeriod = !double.IsInfinity(actualPeriodAmount) ? (int)actualPeriodAmount : int.MinValue;
            double nowPeriodAmount = _manager.References.Amounts[_description.NowPeriodAmount].Amount.Generate(_manager.Player);
            _nowPeriod = !double.IsInfinity(nowPeriodAmount) ? (int)nowPeriodAmount : int.MinValue;
            if (_actualPeriod < _nowPeriod)
            {
                foreach (RandomQuestViewDescription questDesc in _description.Quests[_actualPeriod].Quests.Values)
                {
                    _manager.References.Rewards[questDesc.ResetQuestProgressRewardId].Reward.Award(_manager.Player);
                }

                _manager.Player.Resources[_description.ActualPeriodResource].SetAmount(_nowPeriod);
                _actualPeriod = _nowPeriod;
            }

            foreach (QuestItemController item in Items)
            {
                item.Dispose();
            }

            int index = 0;
            foreach (RandomQuestViewDescription questDesc in _description.Quests[_actualPeriod].Quests.Values)
            {
                Items[index].Init(_manager, _currentQuest, questDesc);
                index++;
            }

            Title.text = LocalizationManager.GetTermTranslation(contentView.Name, true, 0, true, false, null, null, true);
            Portrait.sprite = _manager.LoadManager.GetSprite(contentView.Sprite);
            UpdateComplete();
            Attach();
        }

        // PORTED_RVA: 0x4f7902c
        private void Attach()
        {
            _currentQuest.Selected += OnSelectedQuest;
            CompleteQuestButton.onClick.AddListener(OnCompleteClick);
        }

        // PORTED_RVA: 0x4f79134
        private void Detach()
        {
            if (_currentQuest != null)
            {
                _currentQuest.Selected -= OnSelectedQuest;
            }

            CompleteQuestButton.onClick.RemoveListener(OnCompleteClick);
        }

        // PORTED_RVA: 0x4f7923c
        private void OnCompleteClick()
        {
            _rewardTakenResource.SetAmount(_actualPeriod);
            Arguments arguments = new Arguments();
            arguments.AddEntity("location", _manager.LocationsManager.Current);
            _manager.References.Rewards[_description.Quests[_actualPeriod].CompleteReward].Reward.Award(_manager.Player, arguments);
            UpdateComplete();
        }

        // PORTED_RVA: 0x4f789bc
        private void UpdateComplete()
        {
            _completed = true;
            foreach (RandomQuestViewDescription questDesc in _description.Quests[_actualPeriod].Quests.Values)
            {
                if (!_manager.References.Requirements[questDesc.RequirementId].Requirement.Check(_manager.Player))
                {
                    _completed = false;
                    break;
                }
            }

            _rewardTaken = _completed && _rewardTakenResource.GetAmount() >= _actualPeriod;
            CompleteQuestButton.interactable = !_rewardTaken;
            CompleteQuestButton.gameObject.SetSafeActive(_completed);
            RewardInfoGo.SetSafeActive(!_completed);
            string messageTerm = _rewardTaken ? _description.CompleteWessage : _description.WelcomeMessage;
            Message.text = LocalizationManager.GetTermTranslation(messageTerm, true, 0, true, false, null, null, true);
        }

        // PORTED_RVA: 0x4f794ec
        private void OnSelectedQuest(Selection<QuestItemController> self, QuestItemController olditem, QuestItemController newitem)
        {
            if (_rewardTaken)
            {
                return;
            }

            Message.SetText(LocalizationManager.GetTermTranslation(newitem.Description.Message, true, 0, true, false, null, null, true));
        }

        // PORTED_RVA: 0x4f795b0
        protected override void OnHide()
        {
            base.OnHide();
            foreach (QuestItemController item in Items)
            {
                item.Dispose();
            }

            Detach();
        }

        // PORTED_RVA: 0x4f79700
        protected override void OnNativeReturn()
        {
            Hide();
        }

        // PORTED_RVA: 0x4f79710
        public override void Dispose()
        {
            Detach();
            base.Dispose();
        }

        // PORTED_RVA: 0x4f7972c
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4f797c0
        public RandomQuestsListDialog()
        {
        }
    }
}
