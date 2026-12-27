// PORTED_CLASS: Assets.Core.Game.Dialogs.Midseasons.CellsControllers.WeatherDialogItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog;
using Assets.Core.Game.UI.State;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Midseasons.CellsControllers
{
    public sealed class WeatherDialogItem : BaseInteractiveDialogItem
    {
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private StateGraphicColor _weatherShiningState;
        private string _tooltipDescription;
        private string _tooltipName;

        // PORTED_RVA: 0x4fc69b8
        protected override void OnInit(params object[] args)
        {
            string iconId = args.GetValue<string>(0);
            _tooltipName = args.GetValue<string>(1);
            _tooltipDescription = args.GetValue<string>(2);
            SetIcon(_manager, iconId);
            _weatherShiningState.State = args.GetValue<int>(3);
        }

        // PORTED_RVA: 0x4fc6aac
        public void Show()
        {
            _root.SetSafeActive(true);
        }

        // PORTED_RVA: 0x4fc6abc
        public void Hide()
        {
            _root.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4fc6acc
        protected override bool IsCallClicked()
        {
            return false;
        }

        // PORTED_RVA: 0x4fc6ad4
        protected override void InnerOnPointerClick()
        {
        }

        // PORTED_RVA: 0x4fc6ad8
        protected override void OnItemSelected(bool isSelected)
        {
        }

        // PORTED_RVA: 0x4fc6adc
        protected override void InnerDispose()
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x4fc6b08
        protected override void InnerOnPointerDown()
        {
            if (!_isInited)
            {
                return;
            }

            Vector3 position = _icon.rectTransform.position;
            Vector3 offset = Vector3.up * _icon.rectTransform.rect.height * 0.5f;
            _manager.ModelView.TooltipModelView.ShowTooltip(_tooltipName, _tooltipDescription, position, offset);
        }

        // PORTED_RVA: 0x4fc6c8c
        protected override void InnerOnPointerUp()
        {
            if (!_isInited)
            {
                return;
            }

            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x4fc6cc8
        public WeatherDialogItem()
        {
        }
    }
}
