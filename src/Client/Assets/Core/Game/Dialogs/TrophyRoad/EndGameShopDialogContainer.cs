// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.EndGameShopDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.ContentAddressable.Atlases.UI;
using Assets.Core.Game.UI.State;
using Assets.Core.UI.Common.ResourceView;
using Client.UI.Common.ClickHoldController;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.TrophyRoad
{
    public class EndGameShopDialogContainer : MonoBehaviour
    {
        // PORTED_RVA: 0x4decc40
        // PORTED_RVA: 0x4decc48
        [field: SerializeField]
        public GameObject Root { get; private set; }

        // PORTED_RVA: 0x4decc50
        // PORTED_RVA: 0x4decc58
        [field: SerializeField]
        public Button InfoButton { get; private set; }

        // PORTED_RVA: 0x4decc60
        // PORTED_RVA: 0x4decc68
        [field: SerializeField]
        public Button CloseButton { get; private set; }

        // PORTED_RVA: 0x4decc70
        // PORTED_RVA: 0x4decc78
        [field: SerializeField]
        public LimitedResourceView CurrencyResourceView { get; private set; }

        // PORTED_RVA: 0x4decc80
        // PORTED_RVA: 0x4decc88
        [field: SerializeField]
        public RectTransform BlocksRoot { get; private set; }

        // PORTED_RVA: 0x4decc90
        // PORTED_RVA: 0x4decc98
        [field: SerializeField]
        public float BlocksPadding { get; private set; } = 16f;

        // PORTED_RVA: 0x4decca0
        // PORTED_RVA: 0x4decca8
        [field: SerializeField]
        public float AppearDialogAnimationDelay { get; private set; } = 0.15f;

        // PORTED_RVA: 0x4deccb0
        // PORTED_RVA: 0x4deccb8
        [field: SerializeField]
        public float HideAnimationDelay { get; private set; } = 0.25f;

        // PORTED_RVA: 0x4deccc0
        // PORTED_RVA: 0x4deccc8
        [field: SerializeField]
        public Animation HideAnimation { get; private set; }

        // PORTED_RVA: 0x4deccd0
        // PORTED_RVA: 0x4deccd8
        [field: SerializeField]
        public GuiClickController CurrencyResourceGuiClickController { get; private set; }

        // PORTED_RVA: 0x4decce0
        // PORTED_RVA: 0x4decce8
        [field: SerializeField]
        public List<EndGameShopCategoryButtonContainer> CategoriesButtons { get; private set; }

        // PORTED_RVA: 0x4deccf0
        // PORTED_RVA: 0x4deccf8
        [field: SerializeField]
        public StateElementBase LockBlockState { get; private set; }

        // PORTED_RVA: 0x4decd00
        // PORTED_RVA: 0x4decd08
        [field: SerializeField]
        public Localize LockTerm { get; private set; }

        // PORTED_RVA: 0x4decd10
        // PORTED_RVA: 0x4decd18
        [field: SerializeField]
        public ScrollRect CategoryItemsScroll { get; private set; }

        // PORTED_RVA: 0x4decd20
        // PORTED_RVA: 0x4decd28
        [field: SerializeField]
        public UIGradientImage BackgroundGradient { get; private set; }

        // PORTED_RVA: 0x4decd30
        // PORTED_RVA: 0x4decd38
        [field: SerializeField]
        public UIGradientImage AdditionalGradient { get; private set; }

        // PORTED_RVA: 0x4decd40
        public EndGameShopDialogContainer()
        {
        }
    }
}
