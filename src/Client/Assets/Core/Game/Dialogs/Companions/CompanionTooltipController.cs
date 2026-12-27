// PORTED_CLASS: Assets.Core.Game.Dialogs.Companions.CompanionTooltipController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Manager;
using Common.ReactCore;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs.Companions
{
    internal sealed class CompanionTooltipController : IController, ILongPressHandler
    {
        private readonly GameManager _manager;
        private readonly VisualElement _target;
        private readonly Func<(string caption, string description)> _getText;
        private readonly Func<(string expiringText, double expiringTs)> _getExpiring;
        private readonly LongPressManipulator _longPress;
        private bool _wasLongPress;

        // PORTED_RVA: 0x5309424
        public CompanionTooltipController(GameManager manager, VisualElement target, Func<(string, string)> getText, Func<(string, double)> getExpiring = null)
        {
            _longPress = new LongPressManipulator(LongPressManipulator.DefaultHoldMs, TrickleDown.TrickleDown);
            _manager = manager;
            _target = target;
            _getText = getText;
            _getExpiring = getExpiring;
            _longPress.Handler = this;
        }

        // PORTED_RVA: 0x5309600
        public void Activate()
        {
            _target.RegisterCallback<PointerDownEvent>(OnPointerDown, TrickleDown.TrickleDown);
            _target.AddManipulator(_longPress);
        }

        // PORTED_RVA: 0x5309800
        public void Deactivate()
        {
            _target.UnregisterCallback<PointerDownEvent>(OnPointerDown, TrickleDown.TrickleDown);
            _target.RemoveManipulator(_longPress);
            _wasLongPress = false;
        }

        // PORTED_RVA: 0x5310d58
        public bool ConsumeLongPress()
        {
            bool result = _wasLongPress;
            _wasLongPress = false;
            return result;
        }

        // PORTED_RVA: 0x531354c
        public void OnLongPressStarted()
        {
            var (caption, description) = _getText();
            var (expiringText, expiringTs) = _getExpiring != null ? _getExpiring() : default((string, double));
            _manager.ModelView.TooltipModelView.ShowTranslatedTooltip(
                caption,
                description,
                Vector3.zero,
                Vector3.zero,
                expiringText,
                expiringTs);
            _wasLongPress = true;
        }

        // PORTED_RVA: 0x5313694
        public void OnLongPressEnded()
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x53136c0
        private void OnPointerDown(PointerDownEvent evt)
        {
            _wasLongPress = false;
        }
    }
}
