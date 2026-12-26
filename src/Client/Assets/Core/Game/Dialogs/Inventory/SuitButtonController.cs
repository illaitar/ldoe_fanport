// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.SuitButtonController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Assets.Core.Models.Characters.Skins;
using Assets.Core.Models.Characters.Views;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class SuitButtonController : ControllerBase
    {
        public StateGameObject ViewState;
        public Image Icon;
        private GameManager _manager;
        private CharacterSkins _skins;

        // PORTED_RVA: 0x5079018
        public void Init(GameManager manager)
        {
            _manager = manager;
            _skins = manager.Player.Character.Skins;
            UpdateSuitButton();
            _skins.Changed += UpdateSuitButton;
        }

        // PORTED_RVA: 0x507d0e4
        private void UpdateSuitButton()
        {
            bool isDefault = IsDefault();
            ViewState.State = isDefault ? 0 : 1;
            if (!isDefault)
            {
                Icon.sprite = _manager.LoadManager.GetSprite(IconId());
            }
        }

        // PORTED_RVA: 0x507d174
        private bool IsDefault()
        {
            foreach (KeyValuePair<string, CharacterSkin> skin in _skins.CurrentSkins)
            {
                if (skin.Value.ViewDescription.SkinCategory != SkinCategories.SUIT)
                {
                    return true;
                }

                if (!_skins.IsDefaultSkin(skin.Value.Description.Id))
                {
                    return false;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x507d554
        private string IconId()
        {
            foreach (KeyValuePair<string, CharacterSkin> skin in _skins.CurrentSkins)
            {
                if (skin.Value.ViewDescription.SkinCategory == SkinCategories.SUIT)
                {
                    return skin.Value.ViewDescription.Icon;
                }
            }

            return string.Empty;
        }

        // PORTED_RVA: 0x507d994
        public override void Dispose()
        {
            _skins.Changed -= UpdateSuitButton;
        }

        // PORTED_RVA: 0x507da24
        public SuitButtonController()
        {
        }
    }
}
