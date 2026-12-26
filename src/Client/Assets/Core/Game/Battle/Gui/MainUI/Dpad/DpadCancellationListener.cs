// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Dpad.DpadCancellationListener
using System;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.Resources;
using Assets.Core.Models.State;
using Common.ReactCore;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.Dpad
{
    public class DpadCancellationListener : IController
    {
        private readonly BattleController _battleController;
        private readonly IState _stunState;
        private readonly ConsumableResource _defecateResource;

        // PORTED_RVA: 0x4ce5b58
        // PORTED_RVA: 0x4ce5bf4
        public event Action Cancelled = delegate { };

        // PORTED_RVA: 0x4ce5c90
        public DpadCancellationListener(BattleController battleController)
        {
            _battleController = battleController;
            _stunState = _battleController.Character.States["stun"];
            _defecateResource = _battleController.Character.Stats.Get<ConsumableResource>("defecate");
        }

        // PORTED_RVA: 0x4ce5f0c
        public void Activate()
        {
            _battleController.DialogsController.OnDialogShow += OnDialogShow;
            _battleController.BattleUiModelView.UiSelection.Selected += OnSelectedUi;
            _battleController.BattleContext.ManagerModelView.SystemEventsModelView.OnApplicationPaused += OnApplicationPaused;
            _stunState.Changed += OnCharacterStateChanged;
            _defecateResource.AmountChanged += OnDefecateChanged;
        }

        // PORTED_RVA: 0x4ce61c8
        private void OnDialogShow(string dialogId)
        {
            CallCancelled();
        }

        // PORTED_RVA: 0x4ce6208
        private void OnSelectedUi(Selection<UiState> self, UiState oldItem, UiState newItem)
        {
            if (newItem == UiState.Builder)
            {
                CallCancelled();
            }
        }

        // PORTED_RVA: 0x4ce62a0
        private void OnApplicationPaused()
        {
            CallCancelled();
        }

        // PORTED_RVA: 0x4ce62c0
        private void OnCharacterStateChanged(IState state)
        {
            if (state.Activated)
            {
                CallCancelled();
            }
        }

        // PORTED_RVA: 0x4ce638c
        private void OnDefecateChanged(IResource resource, double oldvalue, double newvalue)
        {
            if (IsTimeToDefecate())
            {
                CallCancelled();
            }
        }

        // PORTED_RVA: 0x4ce63c4
        private bool IsTimeToDefecate()
        {
            return Mathf.Abs((float)_defecateResource.GetAmount() - _defecateResource.Maximum) < Mathf.Epsilon;
        }

        // PORTED_RVA: 0x4ce61e8
        private void CallCancelled()
        {
            Cancelled();
        }

        // PORTED_RVA: 0x4ce642c
        public void Deactivate()
        {
            _battleController.DialogsController.OnDialogShow -= OnDialogShow;
            _battleController.BattleUiModelView.UiSelection.Selected -= OnSelectedUi;
            _battleController.BattleContext.ManagerModelView.SystemEventsModelView.OnApplicationPaused -= OnApplicationPaused;
            _stunState.Changed -= OnCharacterStateChanged;
            _defecateResource.AmountChanged -= OnDefecateChanged;
        }
    }
}
