// PORTED_CLASS: Assets.Core.Game.Dialogs.Rituals.CommuneRitualsDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle.Gui.MainUI.Currency;
using Assets.Core.Game.Dialogs.EventCalendar.Events.BossCalendarPanel;
using Assets.Core.Game.UI.State;
using Assets.Core.UI.Common.ResourceView;
using Assets.Core.UI.Common.TimerView.View;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Rituals
{
    public class CommuneRitualsDialogContainer : MonoBehaviour
    {
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private Button _closeButton;
        [Space]
        [SerializeField]
        private ResourceViewBase _currencyView;
        [SerializeField]
        private TimerView _timerView;
        [SerializeField]
        private PriceWithFreeStateButtonContainer _startButton;
        [Space]
        [SerializeField]
        private CommuneRitualsCardContainer[] _cardContainers;
        [Space]
        [SerializeField]
        private StateElementBase _resourceState;
        [SerializeField]
        private CustomText _resourceAmountLabel;
        [SerializeField]
        private CurrencyController _currencyController;

        // PORTED_RVA: 0x4ea2498
        public GameObject Root => _root;

        // PORTED_RVA: 0x4ea24a0
        public Button CloseButton => _closeButton;

        // PORTED_RVA: 0x4ea24a8
        public IResourceView CurrencyView => _currencyView;

        // PORTED_RVA: 0x4ea24b0
        public ITimerView TimerView => _timerView;

        // PORTED_RVA: 0x4ea24b8
        public IPriceButtonContainer StartButtonContainer => _startButton;

        // PORTED_RVA: 0x4ea24c0
        public CommuneRitualsCardContainer[] CardContainers => _cardContainers;

        // PORTED_RVA: 0x4ea24c8
        public StateElementBase ResourceState => _resourceState;

        // PORTED_RVA: 0x4ea24d0
        public CustomText ResourceAmountLabel => _resourceAmountLabel;

        // PORTED_RVA: 0x4ea24d8
        public CurrencyController CurrencyController => _currencyController;

        // PORTED_RVA: 0x4ea24e0
        public CommuneRitualsDialogContainer()
        {
        }
    }
}
