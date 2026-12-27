// PORTED_CLASS: Assets.Core.Game.Dialogs.BirthdayWindow.BirthdaySkinIcon
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Characters.Skins;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.BirthdayWindow
{
    public sealed class BirthdaySkinIcon : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly BirthdaySkinIconContainer _container;
        private CharacterSkin _skin;

        // PORTED_RVA: 0x52a5508
        public BirthdaySkinIcon(GameManager manager, BirthdaySkinIconContainer container)
        {
            _manager = manager;
            _container = container;
        }

        // PORTED_RVA: 0x52a7900
        public void SetupSkin(CharacterSkin skin)
        {
            _skin = skin;
        }

        // PORTED_RVA: 0x52a7908
        protected override void OnActivate()
        {
            _container.Root.SetSafeActive(true);
            _container.Icon.sprite = _manager.LoadManager.GetSprite(_skin.ViewDescription.Icon);
            _container.RareState.State = _skin.ViewDescription.RareNumber;
            _container.PointerDowned += OnPointerDowned;
            _container.PointerUpped += OnPointerUpped;
            SetLockState(_skin.IsAvailable);
        }

        // PORTED_RVA: 0x52a7d38
        private void OnPointerUpped()
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x52a7d64
        private void OnPointerDowned()
        {
            RectTransform rectTransform = _container.Icon.rectTransform;
            _manager.ModelView.TooltipModelView.ShowTooltip(
                _skin.ViewDescription.NameTerm,
                _skin.ViewDescription.DescriptionTerm,
                rectTransform.position,
                Vector3.forward * -300f);
        }

        // PORTED_RVA: 0x52a7c98
        private void SetLockState(bool isAvailable)
        {
            _container.Lock.enabled = !isAvailable;
            float alpha = isAvailable ? _container.ActiveColorAlpha : _container.InactiveColorAlpha;
            Color color = _container.Icon.color;
            color.a = alpha;
            _container.Icon.color = color;
        }

        // PORTED_RVA: 0x52a7f5c
        protected override void OnDeactivate()
        {
            _container.PointerDowned -= OnPointerDowned;
            _container.PointerUpped -= OnPointerUpped;
            _manager.ModelView.TooltipModelView.HideTooltip();
            _container.Root.SetSafeActive(false);
        }
    }
}
