// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationDialog
namespace Assets.Core.Game.Dialogs.Inventory.MechanicReputation
{
    public class MechanicReputationDialog : global::Assets.Core.Game.Dialogs.DialogController
    {
        public global::Assets.Core.Game.Battle.Gui.InventoryUI.InventoryUiController InventoryUiController;
        private global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationContainer _container;
        private global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandler _buttonsHandler;
        private global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationViewDescription _viewDescription;
        private readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationState> _selection = new global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationState>();
        private global::Assets.Core.Models.Resources.IExperienceResource _experience;
        private global::Assets.Core.Models.Transport.TransportModel _transportModel;
        private global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount _pointsAmount;

        // PORTED_RVA: 0x50b843c
        public override string DialogId => "mechanic_npc_dialog";

        // PORTED_RVA: 0x50b847c
        protected override global::UnityEngine.GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x50b8494
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x50b8498
        protected override void OnShow()
        {
            string transportId = GetParam<string>("transport_id", "motorcycle");
            _viewDescription = new global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationViewDescription((global::System.Collections.Generic.IDictionary<string, object>)DialogDescription.Params[transportId]);
            _container = InventoryUiController.Container.Get<global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationContainer>(_viewDescription.PanelId);
            _container.Root.SetActive(true);
            InventoryUiController.Show();
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(true);
            DialogsController.SceneController.SetEnableFog(false);
            _buttonsHandler = new global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandler(Manager, DialogsController.SceneController, InventoryUiController);
            _container.MechanicExchange.Init(Manager, InventoryUiController, _viewDescription, _selection);
            _container.MechanicPerks.Init(Manager, _selection, _viewDescription);
            _transportModel = Manager.Player.Transport.Get<global::Assets.Core.Models.Transport.TransportModel>(_viewDescription.TransportId);
            _experience = _transportModel.Resources.Get<global::Assets.Core.Models.Resources.IExperienceResource>(_viewDescription.ResourceId);
            _container.AnimatedExperienceBar.Init(_experience, _viewDescription.LevelsDescription, _viewDescription.DefaultLevelDescription, OnStats);
            var perkDescriptions = Manager.References.TransportPerks[_viewDescription.TransportId];
            _pointsAmount = Manager.References.Amounts[perkDescriptions.PointsAmountId].Amount;
            UpdateMaxLevelState();
            Attach();
            _selection.Item = NeedMechanicPanel()
                ? global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationState.MechanicPerks
                : global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationState.MechanicExchange;
        }

        // PORTED_RVA: 0x50ba0d4
        protected override void OnHide()
        {
            _container.Root.SetActive(false);
            InventoryUiController.Hide();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
            DialogsController.SceneController.SetEnableFog(true);
            InnerDispose();
        }

        // PORTED_RVA: 0x50ba32c
        private void OnSelected(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationState> self, global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationState oldItem, global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationState newItem)
        {
            UpdateMessage();
            UpdateMaxLevelState();
        }

        // PORTED_RVA: 0x50ba344
        private void UpdateMessage()
        {
            if (_container.ExchangeBubble == null)
            {
                return;
            }
            string messageKey = _selection.Item == global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationState.MechanicPerks
                ? _viewDescription.PerksMessage
                : _viewDescription.ExchangeMessage;
            string message = global::I2.Loc.LocalizationManager.GetTranslation(messageKey);
            string npcName = global::I2.Loc.LocalizationManager.GetTranslation(_viewDescription.NpcName);
            _container.ExchangeBubble.Draw(npcName, message);
        }

        // PORTED_RVA: 0x50ba4a8
        private void OnLevelChanged(global::Assets.Core.Models.Resources.IResource resource, int oldValue, int newValue)
        {
            UpdateMaxLevelState();
            if (NeedMechanicPanel())
            {
                _selection.Item = global::Assets.Core.Game.Dialogs.Inventory.MechanicReputation.MechanicReputationState.MechanicPerks;
            }
        }

        // PORTED_RVA: 0x50b9a30
        private void UpdateMaxLevelState()
        {
            int currentLevelIndex = _experience.CurrentLevelIndex;
            int levelsCount = _experience.Levels.Count;
            double points = _pointsAmount.Generate(Manager.Player, Manager.EntityContext.Arguments);
            _container.MechanicExchangeMaxLevel.State = (points <= 0d && currentLevelIndex + 1 >= levelsCount) ? 1 : 0;
        }

        // PORTED_RVA: 0x50b9e7c
        private bool NeedMechanicPanel()
        {
            int currentLevelIndex = _experience.CurrentLevelIndex;
            int levelsCount = _experience.Levels.Count;
            double points = _pointsAmount.Generate(Manager.Player, Manager.EntityContext.Arguments);
            return points > 0d && currentLevelIndex + 1 >= levelsCount;
        }

        // PORTED_RVA: 0x50ba51c
        private void OnStats()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            var param = new global::System.Collections.Generic.Dictionary<string, object>();
            param.Add("transport_id", _viewDescription.TransportId);
            var modal = Manager.ModelView.DialogsModel.OverlayDialogs.GetDialogModel(_viewDescription.StatsDialogId).Get<global::Assets.Core.Game.Dialogs.IModalWindow>();
            modal.SetupParams(param);
            modal.Show();
        }

        // PORTED_RVA: 0x50ba640
        protected override void OnNativeReturn()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x50b9ca8
        private void Attach()
        {
            _selection.Selected += OnSelected;
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            _experience.LevelChanged += OnLevelChanged;
        }

        // PORTED_RVA: 0x50ba648
        private void Detach()
        {
            _selection.Selected -= OnSelected;
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            if (_experience != null)
            {
                _experience.LevelChanged -= OnLevelChanged;
            }
        }

        // PORTED_RVA: 0x50ba220
        private void InnerDispose()
        {
            Detach();
            _buttonsHandler?.Dispose();
            _buttonsHandler = null;
            if (_container != null)
            {
                _container.MechanicExchange.Dispose();
                _container.MechanicPerks.Dispose();
                _container.AnimatedExperienceBar.Dispose();
                _container = null;
            }
        }

        // PORTED_RVA: 0x50ba830
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x50ba834
        public MechanicReputationDialog()
        {
        }
    }
}
