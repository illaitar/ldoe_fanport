// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard.InvestigationBoardDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard
{
    public class InvestigationBoardDialogController : ModalDialogController
    {
        [Space]
        [SerializeField]
        private InvestigationBoardDialogContainer _container;

        private readonly Selection<IInvestigationBoardItem> _boardSelection;
        private InvestigationBoardViewDescription _viewDescription;
        private PlayerStorageModel _boardStorageModel;
        private InvestigationCardCommander _cardCommander;
        private IInvestigationBoardItemGenerator _itemGenerator;

        // PORTED_RVA: 0x4f883a0
        public InvestigationBoardDialogController()
        {
            _boardSelection = new Selection<IInvestigationBoardItem>();
        }

        // PORTED_RVA: 0x4f84f14
        protected override void OnShow()
        {
            base.OnShow();
            NotCache = true;
            _boardStorageModel = _manager.Player.PlayerStorages.GetModel("investigation_board_model");
            _viewDescription = new InvestigationBoardViewDescription(_manager, _manager.References.ContentViews["investigation_board_dialog"].ParamsNode);
            _cardCommander = new InvestigationCardCommander(_boardSelection, _container.CardContainer);
            _itemGenerator = new InvestigationBoardItemGenerator(_manager, _container);
            _container.ClaimRewardText.SetText(LocalizationManager.GetTermTranslation(_viewDescription.ClaimRewardTextTerm, true));
            UpdateBoard();
            UpdateItemStates();
            Attach();
        }

        // PORTED_RVA: 0x4f86368
        private void UpdateBoard()
        {
            _boardSelection.Item = null;
            DetachBoardItems();
            GenerateBoardItems();
            UpdateBoardItemsView();
            UpdateItemStates();
            UpdateTimer();
            AttachBoardItems();
            _boardSelection.Item = _itemGenerator.Items[0];
        }

        // PORTED_RVA: 0x4f864f0
        private void OnBoardItemSelected(Selection<IInvestigationBoardItem> self, IInvestigationBoardItem olditem, IInvestigationBoardItem newitem)
        {
            UpdateItemStates();
        }

        // PORTED_RVA: 0x4f86bb0
        private void GenerateBoardItems()
        {
            _itemGenerator.GenerateItems(_viewDescription, _boardStorageModel);
        }

        // PORTED_RVA: 0x4f86fe4
        private void UpdateItemStates()
        {
            foreach (IInvestigationBoardItem item in _itemGenerator.Items)
            {
                item.UpdateSelection(_boardSelection.Item);
            }
        }

        // PORTED_RVA: 0x4f86c60
        private void UpdateBoardItemsView()
        {
            foreach (IInvestigationBoardItem item in _itemGenerator.Items)
            {
                item.SetupView();
            }
        }

        // PORTED_RVA: 0x4f87b7c
        private void OnItemCompleted(IInvestigationBoardItem item)
        {
            UpdateBoard();
        }

        // PORTED_RVA: 0x4f87b80
        private void OnItemContainerButtonClick(InvestigationBoardItemContainer container)
        {
            int index = Array.IndexOf(_container.ItemContainers, container);
            _boardSelection.Item = _itemGenerator.Items[index];
        }

        // PORTED_RVA: 0x4f87398
        private void UpdateTimer()
        {
            double resetTs = _viewDescription.ResetTSAmount.Generate(_manager.Player);
            double timeLeft = Math.Max(0.0, resetTs - _manager.TsNow.Now);
            _container.State.State = timeLeft <= 0.0 ? 1 : 0;
            _container.Timer.text = TextHelper.ParsTimeWithoutSeconds(Math.Max(0.0, resetTs + 1.0 - _manager.TsNow.Now));
        }

        // PORTED_RVA: 0x4f87d00
        private void OnSecondsRateTick()
        {
            if (_viewDescription.GenerateNewQuestsRequirement.Check(_manager.Player, _manager.EntityContext.Arguments))
            {
                UpdateBoard();
            }
            else
            {
                UpdateTimer();
            }
        }

        // PORTED_RVA: 0x4f87e10
        protected override void OnNativeReturn()
        {
            Hide();
        }

        // PORTED_RVA: 0x4f87e20
        private void OnCloseButtonClick()
        {
            Hide();
        }

        // PORTED_RVA: 0x4f87640
        private void AttachBoardItems()
        {
            foreach (IInvestigationBoardItem item in _itemGenerator.Items)
            {
                item.ItemContainer.AttachSelfButton();
                item.ItemContainer.SelfButtonClicked += OnItemContainerButtonClick;
                if (item is IInvestigationItemCompleteSender completeSender)
                {
                    completeSender.Completed += OnItemCompleted;
                }
            }
        }

        // PORTED_RVA: 0x4f86670
        private void DetachBoardItems()
        {
            foreach (IInvestigationBoardItem item in _itemGenerator.Items)
            {
                item.ItemContainer.DetachSelfButton();
                item.ItemContainer.SelfButtonClicked -= OnItemContainerButtonClick;
                if (item is IInvestigationItemCompleteSender completeSender)
                {
                    completeSender.Completed -= OnItemCompleted;
                }
            }
        }

        // PORTED_RVA: 0x4f864f4
        private void Attach()
        {
            _container.CloseButton.onClick.AddListener(OnCloseButtonClick);
            _manager.ModelView.SecondsRate.OnTick += OnSecondsRateTick;
            _boardSelection.Selected += OnBoardItemSelected;
        }

        // PORTED_RVA: 0x4f880b0
        private void Detach()
        {
            _container.CloseButton.onClick.RemoveListener(OnCloseButtonClick);
            _manager.ModelView.SecondsRate.OnTick -= OnSecondsRateTick;
            _boardSelection.Selected -= OnBoardItemSelected;
        }

        // PORTED_RVA: 0x4f8823c
        protected override void OnHidden()
        {
            base.OnHidden();
            Detach();
            DetachBoardItems();
            _cardCommander.Dispose();
            _itemGenerator.DisposeItems();
        }

        // PORTED_RVA: 0x4f8830c
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }
    }
}
