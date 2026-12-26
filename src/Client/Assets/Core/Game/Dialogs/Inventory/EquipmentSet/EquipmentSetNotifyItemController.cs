// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EquipmentSet.EquipmentSetNotifyItemController
using System;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Resources;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.EquipmentSet
{
    public class EquipmentSetNotifyItemController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly IResource _resource;
        private readonly EquipmentSetStatDiffNotifyContainer _container;
        private double _oldStatValue;
        private readonly Func<double, double> _valueModifier;
        private ITimer _resourceChangeAwaitTimer;

        // PORTED_RVA: 0x50e3cac
        public EquipmentSetNotifyItemController(
            GameManager manager,
            IResource resource,
            EquipmentSetStatDiffNotifyContainer container,
            Func<double, double> valueModifier)
        {
            _manager = manager;
            _resource = resource;
            _container = container;
            _valueModifier = valueModifier;
        }

        // PORTED_RVA: 0x50e4fb8
        protected override void OnActivate()
        {
            string iconPath = _manager.References.StatsViewDescriptions[_resource.Id].Icon;
            Sprite sprite = _manager.LoadManager.GetSprite(iconPath);
            _container.UpdateIcon(sprite);
            _resource.AmountChanged += OnResourceChanged;
        }

        // PORTED_RVA: 0x50e51b4
        protected override void OnDeactivate()
        {
            _resource.AmountChanged -= OnResourceChanged;
            _resourceChangeAwaitTimer?.Stop();
        }

        // PORTED_RVA: 0x50e5330
        private void OnResourceChanged(IResource resource, double oldValue, double newValue)
        {
            if (_resourceChangeAwaitTimer == null || _resourceChangeAwaitTimer.IsCompleted)
            {
                _oldStatValue = oldValue;
            }
            if (_resourceChangeAwaitTimer == null)
            {
                _resourceChangeAwaitTimer = _manager.ModelView.Timers.BuildTimer(0.1f, OnResourceChangeAwaitTimerExpired);
                return;
            }
            _resourceChangeAwaitTimer.Restart();
        }

        // PORTED_RVA: 0x50e554c
        private void OnResourceChangeAwaitTimerExpired(ITimer timer)
        {
            double currentAmount = _resource.GetAmount();
            bool hasDiff = Math.Abs(currentAmount - _oldStatValue) > 0.001;
            _container.Root.SetSafeActive(hasDiff);
            if (hasDiff)
            {
                _container.UpdateView(_valueModifier(_oldStatValue), _valueModifier(currentAmount));
            }
            _oldStatValue = currentAmount;
        }

        // PORTED_RVA: 0x50e4f38
        public void UpdateActive(bool active)
        {
            _container.Root.SetSafeActive(active);
        }
    }
}
