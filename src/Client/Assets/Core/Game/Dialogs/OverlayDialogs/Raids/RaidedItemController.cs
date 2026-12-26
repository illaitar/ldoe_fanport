// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Raids.RaidedItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Assets.Core.Models.ElementalDamageRules;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Raids
{
    public class RaidedItemController : ControllerBase, IElementalAttackModifierContainer
    {
        public GameObject Root;
        public Image Icon;
        public CustomText CountLabel;
        [SerializeField]
        private StateElementBase _elementalModifierEnabledState;
        [SerializeField]
        private Image _elementalModifierIcon;
        private GameManager _manager;

        // PORTED_RVA: 0x4f6fa30
        public void Init(GameManager manager, string stackId, int count)
        {
            _manager = manager;
            Icon.sprite = _manager.LoadManager.GetSprite(_manager.References.InventoryStackViews[stackId].Sprite);
            Icon.SetNativeSize();
            WeaponStackSlotsHelper.GetElementalAttackViewDescription(_manager.References, stackId).Draw(this, _manager.LoadManager.GetSprite);
            CountLabel.text = count.ToString();
        }

        // PORTED_RVA: 0x4f6fd98
        public void SetElementalModifierActive(bool isActive)
        {
            if (_elementalModifierEnabledState != null)
            {
                _elementalModifierEnabledState.State = isActive ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x4f6fe34
        public void SetElementalModifierSpriteItem(Sprite spriteItem)
        {
            if (_elementalModifierIcon != null)
            {
                _elementalModifierIcon.sprite = spriteItem;
            }
        }

        // PORTED_RVA: 0x4f6fecc
        public void SetElementalModifierDescription(string description)
        {
        }

        // PORTED_RVA: 0x4f6fed0
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x4f6fed4
        public RaidedItemController()
        {
        }
    }
}
