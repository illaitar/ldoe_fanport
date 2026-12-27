// PORTED_CLASS: Assets.Core.Game.Dialogs.Store.EndGame.EndGameShopItemDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.Tween;
using Assets.Core.Game.UI.State;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.UI.Common.Preview;
using Assets.Core.UI.Common.PriceView;
using Assets.Core.UI.Common.ResourceView;
using Client.UI.Common.ClickHoldController;
using Client.UI.Common.RewardCustomStats;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Store.EndGame
{
    public class EndGameShopItemDialogContainer : MonoBehaviour, IElementalAttackModifierContainer
    {
        [SerializeField]
        private GameObject _elementalGo;
        [SerializeField]
        private Image _elementalIcon;
        [SerializeField]
        private CustomText _elementalDescription;
        [SerializeField]
        private CanvasGroup _rootCanvasGroup;
        [SerializeField]
        private Image _backgroundImage;
        [field: SerializeField]
        public Localize BuyItemNotificationLocalize { get; private set; }
        [field: SerializeField]
        public AlphaAnimation ItemsSendTextAnimation { get; private set; }
        [field: SerializeField]
        public ResourceView CurrencyResourceView { get; private set; }
        [field: SerializeField]
        public PriceView PriceView { get; private set; }
        [field: SerializeField]
        public StateElementBase RarityState { get; private set; }
        [field: SerializeField]
        public GameObject SoldGO { get; private set; }
        [field: SerializeField]
        public GameObject LockGO { get; private set; }
        [field: SerializeField]
        public CustomText LockText { get; private set; }
        [field: SerializeField]
        public GameObject Blueprint { get; private set; }
        [field: SerializeField]
        public GameObject Upgrade { get; private set; }
        [field: SerializeField]
        public Image UpgradeImage { get; private set; }
        [field: SerializeField]
        public CustomText HeaderText { get; private set; }
        [field: SerializeField]
        public CustomText DescriptionText { get; private set; }
        [field: SerializeField]
        public CustomText SubtitleText { get; private set; }
        [field: SerializeField]
        public GameObject LimitGO { get; private set; }
        [field: SerializeField]
        public CustomText Limit { get; private set; }
        [field: SerializeField]
        public Button BuyButton { get; private set; }
        [field: SerializeField]
        public PreviewRewardView Preview { get; private set; }
        [field: SerializeField]
        public RewardCustomStatsView CustomStatsView { get; private set; }
        [field: SerializeField]
        public GuiClickController CurrencyResourceGuiClickController { get; private set; }

        // PORTED_RVA: 0x4e1cd10
        public void SetInteractable(bool isActive)
        {
            _rootCanvasGroup.blocksRaycasts = isActive;
            _backgroundImage.raycastTarget = isActive;
        }

        // PORTED_RVA: 0x4e1f354
        public void SetElementalModifierActive(bool isActive)
        {
            _elementalGo.SetSafeActive(isActive);
        }

        // PORTED_RVA: 0x4e1f360
        public void SetElementalModifierSpriteItem(Sprite spriteItem)
        {
            _elementalIcon.sprite = spriteItem;
        }

        // PORTED_RVA: 0x4e1f378
        public void SetElementalModifierDescription(string description)
        {
            _elementalDescription.text = description;
        }

        // PORTED_RVA: 0x4e1f390
        public EndGameShopItemDialogContainer()
        {
        }
    }
}
