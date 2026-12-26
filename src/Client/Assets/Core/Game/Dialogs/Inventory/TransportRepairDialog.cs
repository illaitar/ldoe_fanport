// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.TransportRepairDialog
using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Transport;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class TransportRepairDialog : DialogController
    {
        public InventoryUiController InventoryUiController;
        private TransportRepairContainer _container;
        private TransportRepairItemsViewDescription _description;
        private LimitedResource _healthResource;
        private InventoryButtonsHandler _buttonsHandler;
        private Coroutine _animatedHealCoroutine;
        private TransportModel _transportModel;
        private TransportRepairCellsController _cellsController;

        // PORTED_RVA: 0x5085cf8
        public override string DialogId => "transport_repair";

        // PORTED_RVA: 0x5085d38
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x5085d50
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x5085d54
        protected override void OnShow()
        {
            string param = GetParam("transport_id", "motorcycle");
            _container = InventoryUiController.Container.Get<TransportRepairContainer>("transport_repair");
            _description = new TransportRepairItemsViewDescription(DialogDescription.Params.GetNode(param));
            _container.DropController.Init(Manager, InventoryUiController, _description.ItemsList);
            _buttonsHandler = new InventoryButtonsHandler(Manager, DialogsController.SceneController, InventoryUiController);
            InventoryUiController.Container.CloseButton.onClick.AddListener(OnCloseClick);
            InventoryUiController.Container.LootSlotsController.Container.Root.SetActive(true);
            _container.DropController.OnDropStack += OnStackDropped;
            _transportModel = Manager.Player.Transport.Get<TransportModel>(param);
            _healthResource = (LimitedResource)Manager.Player.Transport.Get<TransportModel>(param).Health;
            _healthResource.AmountChanged += OnHealthChanged;
            _cellsController = new TransportRepairCellsController(Manager, _healthResource, _description, _container);
            _cellsController.Activate();
            UpdateHealthBar();
            UpdateHealthAmount();
            UpdateTipState();
            UpdateTransportTypeState();
            SetNewBarValue();
            _container.Root.SetSafeActive(true);
            InventoryUiController.Show();
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
        }

        // PORTED_RVA: 0x5086548
        private void SetNewBarValue()
        {
            _container.CurrentHpBar.fillAmount = (float)(_healthResource.GetAmount() / (float)_healthResource.Maximum);
        }

        // PORTED_RVA: 0x50865b0
        private void OnCloseClick()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x50865c0
        private void OnHealthChanged(IResource resource, double oldvalue, double newvalue)
        {
            if (!InitedController)
            {
                return;
            }
            UpdateHealthBar();
            UpdateHealthAmount();
            UpdateTipState();
        }

        // PORTED_RVA: 0x508644c
        private void UpdateTipState()
        {
            _container.TipState.State = _healthResource.GetAmount() >= (float)_healthResource.Maximum ? 1 : 0;
        }

        // PORTED_RVA: 0x50864c4
        private void UpdateTransportTypeState()
        {
            _container.TransportTypeState.State = _transportModel.TransportType == "motorcycle" ? 0 : 1;
        }

        // PORTED_RVA: 0x50862b0
        private void UpdateHealthBar()
        {
            _container.HealthAmountText.text = string.Format("{0}/{1}", _healthResource.GetAmount(), _healthResource.Maximum);
        }

        // PORTED_RVA: 0x5086394
        private void UpdateHealthAmount()
        {
            _container.RepairedHpBar.fillAmount = (float)(_healthResource.GetAmount() / (float)_healthResource.Maximum);
            if (_animatedHealCoroutine == null)
            {
                _animatedHealCoroutine = StartCoroutine(AnimateHpBar());
            }
        }

        // PORTED_RVA: 0x50865ec
        private IEnumerator AnimateHpBar()
        {
            while (Math.Abs(_container.CurrentHpBar.fillAmount - (float)(_healthResource.GetAmount() / (float)_healthResource.Maximum)) > 0f)
            {
                _container.CurrentHpBar.fillAmount = Mathf.MoveTowards(_container.CurrentHpBar.fillAmount, _container.RepairedHpBar.fillAmount, Time.deltaTime * 5f);
                yield return new WaitForEndOfFrame();
            }
            _animatedHealCoroutine = null;
        }

        // PORTED_RVA: 0x5086680
        private void OnStackDropped(IInventoryCell cell)
        {
            double currentHealth = _healthResource.GetAmount();
            float maxHealth = _healthResource.Maximum;
            int repairReward = _description.GetRepairReward(cell.Stack.Id);
            string stackId = !cell.IsEmpty() ? cell.Stack.Id : string.Empty;
            int totalRepair = 0;
            double missingHealth = maxHealth - currentHealth;
            while (!cell.IsEmpty() && currentHealth < _healthResource.Maximum)
            {
                cell.Stack.ChangeAmount(-1);
                currentHealth += repairReward;
                totalRepair += repairReward;
            }
            Arguments arguments = new Arguments();
            int healAmount = (int)Math.Min(totalRepair, missingHealth);
            arguments.AddDouble("heal_amount", healAmount);
            Manager.References.Rewards[_description.RewardId].Reward.Award(Manager.Player, arguments);
            Dictionary<string, object> data = new Dictionary<string, object>
            {
                { "value_2", (_transportModel.TransportLevelIndex + 1).ToString() }
            };
            _cellsController.CallOnTransportRepaired(stackId, healAmount);
            if (_transportModel.TransportType == "atv")
            {
                Manager.AnalyticsManager.SendAtvTrack("repair", stackId, healAmount, Manager.LocationsManager.GetCurrentLocationId(), _transportModel.TransportLevelIndex + 1);
            }
            else
            {
                Manager.AnalyticsManager.CustomTrack(true, true, _transportModel.TransportDescription.AnalyticsId, "repair", stackId, healAmount, Manager.LocationsManager.GetCurrentLocationId(), data);
            }
        }

        // PORTED_RVA: 0x5086e78
        private void ButtonsHandlerDispose()
        {
            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
                _buttonsHandler = null;
            }
        }

        // PORTED_RVA: 0x5086eb4
        protected override void OnHide()
        {
            _container.Root.SetSafeActive(false);
            InnerDispose();
            InventoryUiController.Hide();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.LootSlotsController.Container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x5087188
        protected override void OnNativeReturn()
        {
            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x5086f5c
        private void InnerDispose()
        {
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(OnCloseClick);
            if (_animatedHealCoroutine != null)
            {
                StopCoroutine(_animatedHealCoroutine);
            }
            if (_healthResource != null)
            {
                _healthResource.AmountChanged -= OnHealthChanged;
            }
            if (_container != null)
            {
                _container.DropController.OnDropStack -= OnStackDropped;
                _container = null;
            }
            ButtonsHandlerDispose();
            InventoryUiController.Container.DragAndDropCellController.Dispose();
            if (_cellsController != null)
            {
                _cellsController.Deactivate();
            }
        }

        // PORTED_RVA: 0x50871a0
        protected override void OnDispose()
        {
            if (IsShow)
            {
                InnerDispose();
            }
        }

        // PORTED_RVA: 0x50871b0
        public TransportRepairDialog()
        {
        }
    }
}
