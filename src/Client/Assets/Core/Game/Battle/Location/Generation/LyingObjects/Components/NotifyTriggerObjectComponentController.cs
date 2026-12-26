// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.NotifyTriggerObjectComponentController
using System.Collections;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Models.Unlock;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public sealed class NotifyTriggerObjectComponentController : LocationObjectModelComponentController<NotifyLocationObjectTriggerComponentDescription>
    {
        private string _triggerComponentId;
        private Coroutine _showNotificationCoroutine;

        // PORTED_RVA: 0x4b14464
        public NotifyTriggerObjectComponentController(BattleContext context, ILocationObjectContainer container, LocationObjectModel locationObject, NotifyLocationObjectTriggerComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
        }

        // PORTED_RVA: 0x4b144dc
        protected override void OnInit()
        {
            _triggerComponentId = ComponentDescription.GetTriggerId(_context.LocationModel, _locationObject);
            _context.LocationModel.TriggerChanged += OnLocationTriggerChanged;
            UpdateByTrigger(ComponentDescription.CheckTrigger(_context.LocationModel, _locationObject));
        }

        // PORTED_RVA: 0x4b148b4
        private void OnLocationTriggerChanged(string triggerId, bool value)
        {
            if (triggerId == _triggerComponentId)
            {
                UpdateByTrigger(value);
            }
        }

        // PORTED_RVA: 0x4b145c0
        private void UpdateByTrigger(bool triggerChecked)
        {
            StopShowingCoroutine();
            if (!(_locationObject is ILockModel lockModel && lockModel.IsUnlocked) && triggerChecked)
            {
                string label = !string.IsNullOrEmpty(ComponentDescription.NotificationTerm)
                    ? LocalizationManager.GetTermTranslation(ComponentDescription.NotificationTerm)
                    : string.Empty;
                _showNotificationCoroutine = _locationObjectContainer.StartCoroutine(ShowNotificationCoroutine(label));
                return;
            }

            _context.ManagerModelView.LocationNotificationModelView.Hide(_locationObjectContainer.GetTransform());
        }

        // PORTED_RVA: 0x4b149cc
        private IEnumerator ShowNotificationCoroutine(string label)
        {
            bool shown = _context.ManagerModelView.LocationNotificationModelView.Show(
                _locationObjectContainer.GetTransform(),
                ComponentDescription.Offset,
                label,
                ComponentDescription.NotificationIcon);
            WaitForSeconds wait = new WaitForSeconds(0.5f);
            while (!shown)
            {
                yield return wait;
                shown = _context.ManagerModelView.LocationNotificationModelView.Show(
                    _locationObjectContainer.GetTransform(),
                    ComponentDescription.Offset,
                    label,
                    ComponentDescription.NotificationIcon);
            }

            _showNotificationCoroutine = null;
        }

        // PORTED_RVA: 0x4b148fc
        private void StopShowingCoroutine()
        {
            if (_showNotificationCoroutine != null)
            {
                _locationObjectContainer.StopCoroutine(_showNotificationCoroutine);
                _showNotificationCoroutine = null;
            }
        }

        // PORTED_RVA: 0x4b14a7c
        protected override void OnDispose()
        {
            StopShowingCoroutine();
            if (_context != null)
            {
                _context.LocationModel.TriggerChanged -= OnLocationTriggerChanged;
                _context.ManagerModelView.LocationNotificationModelView.Hide(_locationObjectContainer.GetTransform());
            }
        }
    }
}
