// PORTED_CLASS: Assets.Core.Game.Dialogs.BattlerGarage.Collection.BattlerTransportCollectionController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.BattlerGarage.Collection.CollectionItem;
using Assets.Core.Game.Dialogs.BattlerGarage.Modules;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.Mercenaries.Descriptions;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.NewMercenaries;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using I2.Loc;
using Models.Model.Battler.Transport;
using Models.Model.Battler.Transport.Data;
using UnityEngine;

using Extensions;

namespace Assets.Core.Game.Dialogs.BattlerGarage.Collection
{
    public class BattlerTransportCollectionController : ControllerBase
    {
        [SerializeField]
        private BattlerTransportCollectionContainer _container;
        private GameManager _manager;
        private BattlerTransportViewModel _battlerGarageViewModel;
        private IBuildingCollection _currentCollection;
        private BattlerTransportCollectionDescription _currentCollectionDescription;

        // PORTED_RVA: 0x52ac1dc
        // PORTED_RVA: 0x52ac634
        public event Action OnLevelUp;

        // PORTED_RVA: 0x52abe90
        public void Init(GameManager manager, BattlerTransportViewModel barracksMercenaryViewModel)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _battlerGarageViewModel = barracksMercenaryViewModel;
            foreach (BattlerTransportCollectionItemController item in _container.Items)
            {
                item.Init(_manager, _battlerGarageViewModel);
            }

            _battlerGarageViewModel.TransportSelection.Selected += OnTransportSelected;
            _manager.Player.NewMercenaries.TransportUpdated += OnTransportCollectionUpdated;
            _container.UpgradeButton.onClick.AddListener(OnUpgradeButtonClicked);
            _container.AutoFillButton.onClick.AddListener(OnAutoFillButtonClicked);
        }

        // PORTED_RVA: 0x52b1568
        private async void OnUpgradeButtonClicked()
        {
            if (_currentCollectionDescription == null || _currentCollection == null)
            {
                return;
            }

            if (!_currentCollection.CheckToComplete(_manager.Player))
            {
                ShowFailNotify();
                return;
            }

            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            _container.UpgradeButton.interactable = false;
            _currentCollection.StartComplete(_manager.Player, _manager.EntityContext.Arguments);
            IEither<IValue, IValue> result = await MercenariesSender.UpgradeTransport(_manager.Player, _battlerGarageViewModel.TransportSelection.Item.Id);
            if (result.IsRight)
            {
                _currentCollectionDescription.UpgradeReward.Award(_manager.Player, _manager.EntityContext.Arguments);
                OnLevelUp?.Invoke();
            }
            else
            {
                ShowFailNotify();
            }

            _container.UpgradeButton.interactable = true;
        }

        // PORTED_RVA: 0x52b1610
        private void OnAutoFillButtonClicked()
        {
            if (_currentCollectionDescription == null || _currentCollection == null)
            {
                return;
            }

            BuilderCollectionFillerHelper.AutoFillCollection(_manager.Player, _currentCollection, _manager.ModelView.DialogsModel.OverlayDialogs);
        }

        // PORTED_RVA: 0x52b1670
        private void ShowFailNotify()
        {
            string term = _manager.References.CollectionViews[_currentCollection.Description.Id].FailNotificationTerm;
            if (string.IsNullOrEmpty(term))
            {
                return;
            }

            _container.FailUpgradeNotify.Show(LocalizationManager.GetTermTranslation(term, true));
        }

        // PORTED_RVA: 0x52b1868
        private void OnTransportCollectionUpdated()
        {
            NewMercenaryTransportDescription selected = _battlerGarageViewModel.TransportSelection.Item;
            UpdateView(selected);
        }

        // PORTED_RVA: 0x52b1954
        private void OnTransportSelected(
            Selection<NewMercenaryTransportDescription> self,
            NewMercenaryTransportDescription olditem,
            NewMercenaryTransportDescription newitem)
        {
            UpdateView(newitem);
        }

        // PORTED_RVA: 0x52b18bc
        private void UpdateView(NewMercenaryTransportDescription transportDescription)
        {
            IEither<IValue, IBattlerTransport> transportGetting = _manager.Player.NewMercenaries.Transports.Get(transportDescription.Id);
            UpdateCurrentCollection(transportDescription, transportGetting);
            UpdateState(transportDescription, transportGetting);
            UpdateButtonActiveState(transportDescription, transportGetting);
            UpdateButtonState(transportDescription, transportGetting);
        }

        // PORTED_RVA: 0x52b195c
        private void UpdateCurrentCollection(
            NewMercenaryTransportDescription transportDescription,
            IEither<IValue, IBattlerTransport> transportGetting)
        {
            if (_currentCollection != null)
            {
                _currentCollection.Changed -= OnCollectionChanged;
            }

            int grade = transportGetting.IsRight ? transportGetting.AsRight.Grade.Value : 0;
            BattlerTransportCollectionDescription collectionDescription = transportDescription.Collections[grade];
            _currentCollection = _manager.Player.Collections.Get<IBuildingCollection>(collectionDescription.CollectionId);
            _currentCollectionDescription = collectionDescription;
            _currentCollection.Changed += OnCollectionChanged;

            foreach (BattlerTransportCollectionItemController item in _container.Items)
            {
                item.ResetCollectionView();
            }

            int index = 0;
            foreach (string key in _currentCollection.Amounts.Keys)
            {
                _container.Items[index].UpdateCollection(_currentCollection, key);
                index++;
                if (index >= _container.Items.Count)
                {
                    break;
                }
            }
        }

        // PORTED_RVA: 0x52b317c
        private void OnCollectionChanged(IBuildingCollection collection)
        {
            foreach (BattlerTransportCollectionItemController item in _container.Items)
            {
                item.UpdateView();
            }

            UpdateButtonsInteractable(collection);
        }

        // PORTED_RVA: 0x52b2ce8
        private void UpdateButtonState(
            NewMercenaryTransportDescription transportDescription,
            IEither<IValue, IBattlerTransport> transportGetting)
        {
            if (!BattlerTransportDescription.Enum.TryFromId(transportDescription.Id, out IBattlerTransportDescription _))
            {
                return;
            }

            if (!transportGetting.IsLeft)
            {
                if (!transportGetting.IsRight)
                {
                    UpdateButtonsInteractable(_currentCollection);
                    return;
                }

                IBattlerTransport transport = transportGetting.AsRight;
                if (transport.Grade.Value >= transport.Description.Grades.Length - 1)
                {
                    return;
                }
            }

            UpdateButtonsInteractable(_currentCollection);
        }

        // PORTED_RVA: 0x52b3300
        private void UpdateButtonsInteractable(IBuildingCollection collection)
        {
            bool isBuilt = collection.IsBuilt;
            bool hasNeededStacks = BuilderCollectionFillerHelper.HasNeededStacks(_manager.Player, collection);
            _container.UpgradeButton.gameObject.SetSafeActive(isBuilt);
            _container.BuyButton.gameObject.SetSafeActive(!(isBuilt || hasNeededStacks));
            _container.AutoFillButton.gameObject.SetSafeActive(hasNeededStacks && !isBuilt);
        }

        // PORTED_RVA: 0x52b285c
        private void UpdateButtonActiveState(
            NewMercenaryTransportDescription transportDescription,
            IEither<IValue, IBattlerTransport> transportGetting)
        {
            if (!BattlerTransportDescription.Enum.TryFromId(transportDescription.Id, out IBattlerTransportDescription _) || transportGetting.IsLeft)
            {
                _container.ButtonsState.State = 1;
                return;
            }

            IBattlerTransport transport = transportGetting.AsRight;
            int grade = transport.Grade.Value;
            int gradesCount = transport.Description.Grades.Length;
            bool reqMet = transport.Description.Grades[grade].CheckRequirement(_manager.Player.Context.SyncModels.UserEntities.UserEntity);
            int state = !reqMet ? 1 : 0;
            if (grade >= gradesCount - 1)
            {
                state = 1;
            }

            _container.ButtonsState.State = state;
        }

        // PORTED_RVA: 0x52b21b4
        private void UpdateState(
            NewMercenaryTransportDescription transportDescription,
            IEither<IValue, IBattlerTransport> transportGetting)
        {
            int state = 1;
            if (BattlerTransportDescription.Enum.TryFromId(transportDescription.Id, out IBattlerTransportDescription _))
            {
                if (transportGetting.IsRight)
                {
                    IBattlerTransport transport = transportGetting.AsRight;
                    bool reqMet = transport.Description.Grades[transport.Grade.Value].CheckRequirement(_manager.Player.Context.SyncModels.UserEntities.UserEntity);
                    int grade = transport.Grade.Value;
                    int maxGrade = transport.Description.Grades.Length - 1;
                    if (grade >= maxGrade || !reqMet)
                    {
                        string text = grade < maxGrade
                            ? string.Format(LocalizationManager.GetTranslation(_battlerGarageViewModel.ViewDescription.RequirementCheckLabel, true), _battlerGarageViewModel.ViewDescription.RequiredLvlAmount.Generate(_manager.Player))
                            : LocalizationManager.GetTranslation(_battlerGarageViewModel.ViewDescription.MaxGradeLabel, true);
                        _container.MessageTerm.text = text;
                        state = 1;
                    }
                    else
                    {
                        _container.MessageTerm.text = LocalizationManager.GetTranslation(_battlerGarageViewModel.ViewDescription.CollectionPanelLabel, true);
                        state = 2;
                    }
                }
                else
                {
                    _container.MessageTerm.text = LocalizationManager.GetTranslation(_battlerGarageViewModel.ViewDescription.CollectionPanelLabel, true);
                    state = 2;
                }
            }

            _container.State.State = state;
        }

        // PORTED_RVA: 0x52b3444
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            if (_currentCollection != null)
            {
                _currentCollection.Changed -= OnCollectionChanged;
            }

            _battlerGarageViewModel.TransportSelection.Selected -= OnTransportSelected;
            _manager.Player.NewMercenaries.TransportUpdated -= OnTransportCollectionUpdated;
            _container.UpgradeButton.onClick.RemoveListener(OnUpgradeButtonClicked);
            _container.AutoFillButton.onClick.RemoveListener(OnAutoFillButtonClicked);
            foreach (BattlerTransportCollectionItemController item in _container.Items)
            {
                item.Dispose();
            }
        }

        // PORTED_RVA: 0x52b3808
        public BattlerTransportCollectionController()
        {
        }
    }
}
