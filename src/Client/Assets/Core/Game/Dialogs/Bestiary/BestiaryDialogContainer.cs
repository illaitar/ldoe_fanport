// PORTED_CLASS: Assets.Core.Game.Dialogs.Bestiary.BestiaryDialogContainer
using Assets.Core.UI.Common.ResourceView;
using Assets.Core.UI.Common.TimerView.View;
using Client.UI.Common.TabView.View;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Bestiary
{
    public class BestiaryDialogContainer : MonoBehaviour
    {
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private Button _closeButton;
        [Space]
        [SerializeField]
        private TimerView _timerView;
        [SerializeField]
        private ResourceViewBase _currencyView;
        [SerializeField]
        private ResourceViewBase _lvlView;
        [Space]
        [SerializeField]
        private RectTransform _tabsRoot;
        [SerializeField]
        private TabView _tabTemplate;
        [Space]
        [SerializeField]
        private BestiaryPageContainer _bestiaryPageContainer;

        // PORTED_RVA: 0x52a96f8
        public GameObject Root => _root;

        // PORTED_RVA: 0x52a9700
        public Button CloseButton => _closeButton;

        // PORTED_RVA: 0x52a9708
        public ITimerView TimerView => _timerView;

        // PORTED_RVA: 0x52a9710
        public IResourceView CurrencyView => _currencyView;

        // PORTED_RVA: 0x52a9718
        public IResourceView LvlView => _lvlView;

        // PORTED_RVA: 0x52a9720
        public RectTransform TabsRoot => _tabsRoot;

        // PORTED_RVA: 0x52a9728
        public TabView TabTemplate => _tabTemplate;

        // PORTED_RVA: 0x52a9730
        public BestiaryPageContainer BestiaryPageContainer => _bestiaryPageContainer;

        // PORTED_RVA: 0x52a9738
        // PORTED_RVA: 0x52a9740
        [field: SerializeField]
        public Button TutorialButton { get; private set; }

        // PORTED_RVA: 0x52a9748
        public BestiaryDialogContainer()
        {
        }
    }
}
