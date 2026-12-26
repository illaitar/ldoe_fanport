// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.HardMode.BunkerHardReputationRewardController
using System;
using Assets.Core.Extensions;
using Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Assets.Core.Models.ElementalDamageRules;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.HardMode
{
    public class BunkerHardReputationRewardController : ControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IElementalAttackModifierContainer
    {
        [Space]
        public GameObject Root;
        public RectTransform TransformRoot;
        [Space]
        public Image Icon;
        public Image ArrowImage;
        public Image LevelBackground;
        public Image ClaimImage;
        public CustomText LevelLabel;
        [Space]
        public Color32 UnclaimedColor = new Color32(53, 55, 50, 255);
        public Color32 ClaimedColor = new Color32(13, 63, 63, 255);
        [Space]
        [SerializeField]
        private StateElementBase _elementalModifierEnabledState;
        [SerializeField]
        private Image _elementalModifierIcon;
        private BunkerHardReputationViewDescription _view;
        private BunkerHardReputationRewardViewDescription _rewardView;
        private GameManager _manager;

        // PORTED_RVA: 0x50c319c
        public void Init(GameManager manager, BunkerHardReputationViewDescription view, string rewardKey)
        {
            _rewardView = view.Rewards[rewardKey];
            _manager = manager;
            short levelIndex = Convert.ToInt16(rewardKey);
            LevelLabel.text = (levelIndex + 1).ToString() + " " + LocalizationManager.GetTranslation("ui_inventory_character_lvl");
            ArrowImage.enabled = _rewardView.IsModification;
            Icon.sprite = manager.LoadManager.GetSprite(_rewardView.RewardIcon);
            Icon.SetNativeSize();
            WeaponStackSlotsHelper.GetElementalAttackViewDescription(_manager.References, _rewardView.StackId).Draw(this, _manager.LoadManager.GetSprite);

            double currentLevel = manager.Player.Resources[view.CountResourceId].GetAmount();
            ClaimImage.enabled = levelIndex <= currentLevel;
            LevelLabel.enabled = currentLevel < levelIndex;
            LevelBackground.SetPreparedColor(currentLevel < levelIndex ? UnclaimedColor : ClaimedColor);
            Root.SetSafeActive(true);
        }

        // PORTED_RVA: 0x50c3650
        public void OnPointerDown(PointerEventData eventData)
        {
            Vector3 offset = Vector3.up * TransformRoot.rect.height * 0.5f;
            if (!string.IsNullOrEmpty(_rewardView.StackId))
            {
                _manager.ModelView.TooltipModelView.ShowStackTooltipByTag(_rewardView.StackId, TransformRoot.position, offset);
            }
            else
            {
                _manager.ModelView.TooltipModelView.ShowTooltip(_rewardView.Caption, _rewardView.Description, TransformRoot.position, offset);
            }
        }

        // PORTED_RVA: 0x50c37ec
        public void OnPointerUp(PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x50c3818
        public void SetElementalModifierActive(bool isActive)
        {
            if (_elementalModifierEnabledState != null)
            {
                _elementalModifierEnabledState.State = isActive ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x50c38b4
        public void SetElementalModifierSpriteItem(Sprite spriteItem)
        {
            if (_elementalModifierIcon != null)
            {
                _elementalModifierIcon.sprite = spriteItem;
            }
        }

        // PORTED_RVA: 0x50c394c
        public void SetElementalModifierDescription(string description)
        {
        }

        // PORTED_RVA: 0x50c3950
        public override void Dispose()
        {
            Root.SetSafeActive(false);
        }

        // PORTED_RVA: 0x50c3960
        public BunkerHardReputationRewardController()
        {
        }
    }
}
