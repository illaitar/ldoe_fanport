// PORTED_CLASS: Assets.Core.Game.Dialogs.Wardrobe.SkinButtonController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Linq;
using Assets.Core.Manager;
using Assets.Core.Models.Characters.Skins;
using Assets.Core.Models.NPC.UI.Claim;
using Extensions;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Dialogs.Wardrobe
{
    public class SkinButtonController : ControllerBase, ISelectedItem
    {
        [SerializeField]
        private SkinButtonContainer _container;
        private Color _backgroundColor;
        private CharacterSkin _skin;
        private bool _isFamilyButton;

        // PORTED_RVA: 0x4f08804
        // PORTED_RVA: 0x4f088b4
        public event Action<ISelectedItem> Selected;

        // PORTED_RVA: 0x4f08964
        public CharacterSkin Skin => _skin;

        // PORTED_RVA: 0x4f0896c
        public void Init(GameManager manager, CharacterSkin skin, bool isFamilyButton = true)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _skin = skin;
            _isFamilyButton = isFamilyButton;
            CachedGo.SetSafeActive(true);
            _container.Icon.sprite = manager.LoadManager.GetSprite(skin.ViewDescription.Icon);
            _container.RareState.State = skin.ViewDescription.RareNumber;
            SetLockState(skin.IsAvailable);
            SetNewState(IsNewSkin() && skin.IsAvailable);
            SetCurrentSkin(IsCurrentSkin(manager.Player.Character.Skins));
            _container.Button.onClick.AddListener(OnClick);
        }

        // PORTED_RVA: 0x4f08db0
        private bool IsCurrentSkin(CharacterSkins characterSkins)
        {
            if (!_isFamilyButton)
            {
                return characterSkins.CurrentSkins.Any(kvp => kvp.Value.Description.Id == _skin.Description.Id);
            }

            return _skin.ViewDescription.Family.Any(characterSkins.ContainsSkin);
        }

        // PORTED_RVA: 0x4f08f0c
        private void SetCurrentSkin(bool isCurrentSkin)
        {
            _container.Selected.enabled = isCurrentSkin;
        }

        // PORTED_RVA: 0x4f08ce4
        private bool IsNewSkin()
        {
            if (_skin != null && !string.IsNullOrEmpty(_skin.Description.BoolFlagId))
            {
                return !LdoePlayerPrefs.HasKey(_skin.Description.BoolFlagId);
            }

            return false;
        }

        // PORTED_RVA: 0x4f08f34
        private void SetSkinViewed()
        {
            if (_skin != null && !string.IsNullOrEmpty(_skin.Description.BoolFlagId))
            {
                LdoePlayerPrefs.SetInt(_skin.Description.BoolFlagId, 1);
            }
        }

        // PORTED_RVA: 0x4f08d88
        private void SetNewState(bool isNew)
        {
            _container.Notification.enabled = isNew;
        }

        // PORTED_RVA: 0x4f08c44
        private void SetLockState(bool isAvailable)
        {
            _container.Lock.enabled = !isAvailable;
            float alpha = isAvailable ? _container.ActiveColorAlpha : _container.InactiveColorAlpha;
            Color color = _container.Icon.color;
            color.a = alpha;
            _container.Icon.color = color;
        }

        // PORTED_RVA: 0x4f08fd4
        private void SetSelectedState(bool isSelected)
        {
            _container.Selection.SetSafeActive(isSelected);
            _container.SelectionBackground.enabled = isSelected;
        }

        // PORTED_RVA: 0x4f09068
        private void OnClick()
        {
            Selected?.Invoke(this);
        }

        // PORTED_RVA: 0x4f09088
        public void Select()
        {
            Selected?.Invoke(this);
        }

        // PORTED_RVA: 0x4f090a8
        public void OnSelected(ISelectedItem item)
        {
            SkinButtonController other = (SkinButtonController)item;
            bool isFamilySelected = InitedController
                && _isFamilyButton
                && _skin.ViewDescription.IsMainInFamily
                && other != null
                && _skin.ViewDescription.Family.Contains(other.Skin.ViewDescription.Id);

            bool selected = isFamilySelected || ReferenceEquals(item, this);
            SetSelectedState(selected);
            if (selected)
            {
                SetNewState(false);
                SetSkinViewed();
            }
        }

        // PORTED_RVA: 0x4f09380
        public void DeSelect()
        {
            _container.Selection.SetSafeActive(false);
            _container.SelectionBackground.enabled = false;
        }

        // PORTED_RVA: 0x4f09388
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            _skin = null;
            _container.Button.onClick.RemoveListener(OnClick);
        }

        // PORTED_RVA: 0x4f09454
        public SkinButtonController()
        {
        }
    }
}
