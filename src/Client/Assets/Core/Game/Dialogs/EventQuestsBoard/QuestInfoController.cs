// PORTED_CLASS: Assets.Core.Game.Dialogs.EventQuestsBoard.QuestInfoController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Globalization;
using Assets.Core.Game.Dialogs.EventQuestsBoard.Descriptions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.EventQuestsBoard
{
    public class QuestInfoController : ControllerBase
    {
        [Space]
        public CustomText Name;
        public CustomText Description;
        public CustomText RewardLabel;
        public CustomText PriceLabel;
        [Space]
        public Button SkipButton;
        [Space]
        public QuestTaskContainer Task;

        private GameManager _manager;
        private Selection<QuestController> _selection;
        private ISyncPriceAction _actionDescription;
        private EventQuestsBoardItemViewDescription _view;
        private IServerCommandModel _commandModel;

        // PORTED_RVA: 0x519a730
        // PORTED_RVA: 0x519a92c
        public event Action Changed;

        // PORTED_RVA: 0x519966c
        public void Init(GameManager manager, Selection<QuestController> selection)
        {
            _manager = manager;
            _selection = selection;
            _commandModel = _manager.Player.ServerCommandModel;
            Attach();
        }

        // PORTED_RVA: 0x519c1b4
        private void OnSelected(Selection<QuestController> self, QuestController oldItem, QuestController newItem)
        {
            _view = newItem.View;
            _actionDescription = _manager.References.SyncActions[_view.SkipActionId];
            UpdateView();
        }

        // PORTED_RVA: 0x519c258
        private void UpdateView()
        {
            Name.text = LocalizationManager.GetTermTranslation(_view.Name, true);
            Description.text = LocalizationManager.GetTermTranslation(_view.Description, true);
            RewardLabel.text = LocalizationManager.GetTermTranslation(_view.RewardText, true);
            double price = _actionDescription.SyncPrice.GetAmount(_manager.Player);
            PriceLabel.text = price.ToString(CultureInfo.InvariantCulture);
            bool complete = _manager.References.Requirements[_view.RequirementId].Requirement.Check(_manager.Player);
            double amount = _manager.References.Amounts[_view.TaskAmountId].Amount.Generate(_manager.Player);
            Task.Setup(
                LocalizationManager.GetTermTranslation(_view.TaskName, true),
                amount.ToString(CultureInfo.InvariantCulture),
                _view.TaskMax,
                complete);
            SkipButton.interactable = !complete;
        }

        // PORTED_RVA: 0x519c9d4
        private void OnSkipButtonClick()
        {
            SkipButton.interactable = false;
            if (_actionDescription.Check(_manager.Player))
            {
                _actionDescription.Make("event_quests_board", _manager.Player);
                _manager.SoundManager.PlaySound("sounds_other_coin");
            }
            else if (!_actionDescription.CheckPrice(_manager.Player))
            {
                Dictionary<string, object> param = new Dictionary<string, object>
                {
                    { "category", "money" }
                };
                _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", param);
            }
        }

        // PORTED_RVA: 0x519ccfc
        private void OnActionExecuted()
        {
            _selection.Item.UpdateView(_view);
            UpdateView();
            Changed?.Invoke();
        }

        // PORTED_RVA: 0x519bfec
        private void Attach()
        {
            _selection.Selected += OnSelected;
            _commandModel.OnExecuted += OnActionExecuted;
            SkipButton.onClick.AddListener(OnSkipButtonClick);
        }

        // PORTED_RVA: 0x519cd78
        private void Detach()
        {
            _selection.Selected -= OnSelected;
            _commandModel.OnExecuted -= OnActionExecuted;
            SkipButton.onClick.RemoveListener(OnSkipButtonClick);
        }

        // PORTED_RVA: 0x519cf40
        public override void Dispose()
        {
            Detach();
        }

        // PORTED_RVA: 0x519cf44
        public QuestInfoController()
        {
        }
    }
}
