// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EquipmentSet.EquipmentSetNotifiesController
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Resources;
using Extensions;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.EquipmentSet
{
    public sealed class EquipmentSetNotifiesController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly EquipmentSetNotifyContainer _container;
        private readonly EquipmentSetDialogButtonsHandler _buttonsHandler;
        private readonly Button _dressButton;
        private readonly Button _undressButton;
        private readonly EquipmentSetStorageDialogDescription _description;
        private readonly Dictionary<string, EquipmentSetNotifyItemController> _statControllers = new Dictionary<string, EquipmentSetNotifyItemController>();
        private readonly List<IResource> _statsResources = new List<IResource>();
        private ITimer _resourceChangeAwaitTimer;
        private readonly Dictionary<string, Func<double, double>> _statsModifierFuncs = new Dictionary<string, Func<double, double>>();
        private readonly HashSet<string> _changedResources = new HashSet<string>();
        private string _currentStatTitleTerm;

        // PORTED_RVA: 0x50e36dc
        public EquipmentSetNotifiesController(
            GameManager manager,
            EquipmentSetDialogButtonsHandler buttonsHandler,
            Button dressButton,
            Button undressButton,
            EquipmentSetStorageDialogDescription description,
            EquipmentSetNotifyContainer container)
        {
            _manager = manager;
            _buttonsHandler = buttonsHandler;
            _dressButton = dressButton;
            _undressButton = undressButton;
            _description = description;
            _container = container;
            _statsModifierFuncs.Add("move_speed_modifier", GetMoveSpeedBySpeedModifier);
            _currentStatTitleTerm = _description.DefaultStatTitleTerm;
            for (int i = 0; i < _description.Stats.Count && i < _container.StatsContainer.Count; i++)
            {
                string statId = _description.Stats[i];
                IResource statResource = _manager.Player.Character.Stats[statId];
                _statsResources.Add(statResource);
                Func<double, double> valueModifier = _statsModifierFuncs.GetValue(statId, GetSameValue);
                _statControllers.Add(statId, new EquipmentSetNotifyItemController(_manager, statResource, _container.StatsContainer[i], valueModifier));
            }
            _container.StopAnimation();
        }

        // PORTED_RVA: 0x50e3d44
        protected override void OnActivate()
        {
            foreach (EquipmentSetNotifyItemController itemController in _statControllers.Values)
            {
                itemController.Activate();
            }
            Attach();
        }

        // PORTED_RVA: 0x50e42a8
        protected override void OnDeactivate()
        {
            Detach();
            foreach (EquipmentSetNotifyItemController itemController in _statControllers.Values)
            {
                itemController.Deactivate();
            }
            _container.StopAnimation();
        }

        // PORTED_RVA: 0x50e3ea4
        private void Attach()
        {
            foreach (IResource resource in _statsResources)
            {
                resource.AmountChanged += OnResourceChanged;
            }
            _buttonsHandler.OnTakeAll += OnTakeAll;
            _buttonsHandler.OnPutAll += OnPutAll;
            _dressButton.onClick.AddListener(OnDressButtonClicked);
            _undressButton.onClick.AddListener(OnUndressButtonClicked);
        }

        // PORTED_RVA: 0x50e4414
        private void Detach()
        {
            _dressButton.onClick.RemoveListener(OnDressButtonClicked);
            _undressButton.onClick.RemoveListener(OnUndressButtonClicked);
            _buttonsHandler.OnTakeAll -= OnTakeAll;
            _buttonsHandler.OnPutAll -= OnPutAll;
            foreach (IResource resource in _statsResources)
            {
                resource.AmountChanged -= OnResourceChanged;
            }
        }

        // PORTED_RVA: 0x50e4804
        private void OnTakeAll(bool moveAllResult)
        {
            if (!moveAllResult)
            {
                NotifyInventoryIsFull();
            }
        }

        // PORTED_RVA: 0x50e4810
        public void NotifyInventoryIsFull()
        {
            _container.ShowLabelNotify("ui_notify_inventory_is_full");
        }

        // PORTED_RVA: 0x50e4948
        private void OnPutAll(bool moveAllResult)
        {
            if (!moveAllResult)
            {
                _container.ShowLabelNotify("container_is_full_label");
            }
        }

        // PORTED_RVA: 0x50e49ac
        private void OnDressButtonClicked()
        {
            _currentStatTitleTerm = _description.DressStatTitleTerm;
        }

        // PORTED_RVA: 0x50e49c8
        private void OnUndressButtonClicked()
        {
            _currentStatTitleTerm = _description.UndressStatTitleTerm;
        }

        // PORTED_RVA: 0x50e49e4
        private void OnResourceChanged(IResource resource, double oldValue, double newValue)
        {
            _changedResources.Add(resource.Id);
            if (_resourceChangeAwaitTimer == null)
            {
                _resourceChangeAwaitTimer = _manager.ModelView.Timers.BuildTimer(0.1f, OnResourceChangeAwaitTimerExpired);
                return;
            }
            _resourceChangeAwaitTimer.Restart();
        }

        // PORTED_RVA: 0x50e4c28
        private void OnResourceChangeAwaitTimerExpired(ITimer timer)
        {
            _container.ShowStatsNotify(_currentStatTitleTerm);
            foreach (string statId in _statControllers.Keys)
            {
                _statControllers[statId].UpdateActive(_changedResources.Contains(statId));
            }
            _changedResources.Clear();
            _currentStatTitleTerm = _description.DefaultStatTitleTerm;
        }

        // PORTED_RVA: 0x50e4f58
        private double GetMoveSpeedBySpeedModifier(double speedModifier)
        {
            return StatsCalculatorHelper.GetMoveSpeedBySpeedModifier(_manager.Player.Character, speedModifier);
        }

        // PORTED_RVA: 0x50e4f9c
        private static double GetSameValue(double originalValue)
        {
            return originalValue;
        }
    }
}
