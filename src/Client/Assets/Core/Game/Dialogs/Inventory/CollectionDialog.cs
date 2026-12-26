// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CollectionDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Building.BuildingCommunications;
using Assets.Core.Models.Builder.Building.BuildingCommunications.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Client.Helpers;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class CollectionDialog : BaseCollectionDialog
    {
        private CollectionContainer _collectionContainer;
        private IRequirementObserver _availableStateObserver;

        // PORTED_RVA: 0x502a8d4
        public override string DialogId => "collection";

        // PORTED_RVA: 0x502a914
        protected override void OnShow()
        {
            _collectionContainer = InventoryUiController.Container.Get<CollectionContainer>(DialogId);
            _container = _collectionContainer;
            base.OnShow();
            _availableStateObserver = FactoryManager.Factory.Build<IRequirementObserver>(
                _collectionView.AvailableCollectionRequirement.Type,
                Manager.Player,
                _collectionView.AvailableCollectionRequirement);
            _collectionContainer.SetupBlueprintIcon(_collectionView, Manager);
            UpdateLockedPanel();
            Attach();
        }

        // PORTED_RVA: 0x502ab98
        private void UpdateLockedPanel()
        {
            bool isAvailable = CheckUse();
            string text = LocalizationManager.GetTermTranslation(_collectionView.AvailableCollectionTerm.GetLabel(Manager.Player, Manager.EntityContext.Arguments));
            (bool isConsumer, bool available, int water, int electricity) parameters = GetBuildingParameters(isAvailable);
            if (parameters.isConsumer)
            {
                _collectionContainer.UpdateLockedPanelView(parameters.available, text, parameters.water, parameters.electricity);
            }
            else
            {
                _collectionContainer.UpdateLockedPanelView(parameters.available, 0, text);
            }
        }

        // PORTED_RVA: 0x502ad68
        private void Attach()
        {
            if (_building != null)
            {
                _building.ConsumptionsChanged += OnConsumptionChanged;
            }
            _availableStateObserver.Attach();
            _availableStateObserver.Changed += OnAvailableStateUpdate;
        }

        // PORTED_RVA: 0x502b130
        private void OnAvailableStateUpdate(IRequirementObserver observer)
        {
            UpdateLockedPanel();
        }

        // PORTED_RVA: 0x502b134
        private void OnConsumptionChanged(IBuilding obj)
        {
            UpdateLockedPanel();
        }

        // PORTED_RVA: 0x502b138
        private (int, int) GetCommunicationsValues()
        {
            int water = 0;
            int electricity = 0;
            if (_building != null && _building.BuildingCommunications.IsConsumer)
            {
                foreach (BuildingCommunication communication in _building.BuildingCommunications.GetDisabledConsumerCommunications())
                {
                    if (communication.Description is ConsumerCommunicationBuildingDescription consumerDesc)
                    {
                        double rawValue = consumerDesc.ConsumptionAmount.Generate(Manager.Player, Manager.EntityContext.Arguments);
                        int amount = double.IsInfinity(rawValue) ? int.MinValue : (int)rawValue;
                        string supplyId = consumerDesc.SupplyId;
                        if (supplyId == "new_base_supply_electricity")
                        {
                            electricity = amount;
                        }
                        else if (supplyId == "new_base_supply_water")
                        {
                            water = amount;
                        }
                    }
                }
            }
            return (water, electricity);
        }

        // PORTED_RVA: 0x502b82c
        protected override void UpdateCollectionButtons()
        {
            (int water, int electricity) commValues = GetCommunicationsValues();
            bool isBuilt = Collection.IsBuilt;
            bool canUse = CheckUse();
            bool hasShopPack = OfferHelper.ThereIsAvailableShopPack(Manager, Collection.Description.CompleteShopPackId);
            bool commOk = commValues.water == 0 && commValues.electricity == 0;
            _container.FinalizeButton.ChangeInteractable(canUse && (isBuilt ? commOk : hasShopPack));
            _container.SetupCollectionFinalizeButtonView(Collection.Description, _collectionView, isBuilt, hasShopPack);
            if (_container.AutofillButton != null)
            {
                _container.AutofillButton.Button.interactable = !isBuilt && canUse && BuilderCollectionFillerHelper.HasNeededStacks(Player, Collection);
            }
        }

        // PORTED_RVA: 0x502af80
        private (bool, bool, int, int) GetBuildingParameters(bool isAvailable)
        {
            if (_building != null && _building.BuildingCommunications.IsConsumer)
            {
                (int water, int electricity) commValues = GetCommunicationsValues();
                bool commOk = commValues.water == 0 && commValues.electricity == 0;
                return (true, commOk && isAvailable, commValues.water, commValues.electricity);
            }
            return (false, isAvailable, 0, 0);
        }

        // PORTED_RVA: 0x502bb14
        protected override bool CheckUse()
        {
            if (!_collectionView.AvailableCollectionRequirement.Check(Manager.Player, Manager.EntityContext.Arguments))
            {
                return false;
            }
            return Player.GlobalMapMovement.InsideHomeLocation || _collectionView.AlwaysAvailable;
        }

        // PORTED_RVA: 0x502bc24
        protected override void FailFinalizeCollection(Arguments args)
        {
            base.FailFinalizeCollection(args);
            if (!string.IsNullOrEmpty(_collectionView.FailNotificationTerm))
            {
                _collectionContainer.ShowFailNotification(LocalizationManager.GetTermTranslation(_collectionView.FailNotificationTerm));
            }
        }

        // PORTED_RVA: 0x502bd00
        private void Detach()
        {
            if (_building != null)
            {
                _building.ConsumptionsChanged -= OnConsumptionChanged;
            }
            if (_availableStateObserver != null)
            {
                _availableStateObserver.Detach();
                _availableStateObserver.Changed -= OnAvailableStateUpdate;
            }
        }

        // PORTED_RVA: 0x502bf28
        protected override void OnHide()
        {
            Detach();
            base.OnHide();
        }

        // PORTED_RVA: 0x502bf40
        protected override void OnDispose()
        {
            Detach();
            base.OnDispose();
        }

        // PORTED_RVA: 0x502bf64
        public CollectionDialog()
        {
        }
    }
}
