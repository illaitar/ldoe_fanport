// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.GoToLocationDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any.Tween;
using Assets.Core.Game.Battle.Gui.MainUI.Currency;
using Assets.Core.Game.Battle.Touch;
using Assets.Core.Game.Dialogs.GoToLocation.States.Movements;
using Assets.Core.Game.GlobalMap.EnergyBar;
using Assets.Core.Game.GlobalMap.FuelBar;
using Assets.Core.Game.UI.State;
using Assets.Core.Models.Content;
using Assets.Core.UI.Common.PriceView;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace Assets.Core.Game.Dialogs.GoToLocation
{
    public sealed class GoToLocationDialogContainer : MonoBehaviour
    {
        private enum MovementButtonsLayoutState
        {
            AllAvailable = 0,
            WalkAndRide = 1,
            WalkAndRun = 2,
            RunAndRide = 3,
            SingleAvailable = 4,
        }

        private enum WatchtowerAvailabilityState
        {
            NotAvailable = 0,
            Available = 1,
        }

        [SerializeField]
        private Button _closeButton;

        [SerializeField]
        private Image _backgroundImage;

        [SerializeField]
        private RectTransform[] _swipeBlockers;

        [SerializeField]
        private CustomText _title;

        [SerializeField]
        private Image _locationIcon;

        [SerializeField]
        private StateElementBase _locationAvailabilityState;

        [SerializeField]
        private StateElementBase _transportAvailabilityLayoutState;

        [SerializeField]
        private StateElementBase _watchtowerAvailabilityState;

        [SerializeField]
        private LocationStatsContainer _locationStatsContainer;

        [SerializeField]
        private LocationRewardsContainer _locationRewardsContainer;

        [SerializeField]
        private LocationEncounterContainer _locationEncounterContainer;

        [SerializeField]
        private LocationBossEncounterContainer _locationBossEncounterContainer;

        [SerializeField]
        private CustomText _requirementLabel;

        [SerializeField]
        private Button _requirementButton;

        [SerializeField]
        private MovementsContainer _movementsContainer;

        [SerializeField]
        private Button _refreshButton;

        [SerializeField]
        private GameObject _refreshButtonGO;

        [SerializeField]
        private CustomText _refreshButtonAmount;

        [SerializeField]
        private CustomText _refreshAttempts;

        [SerializeField]
        private AlphaAnimation _refreshAnimation;

        [SerializeField]
        private EnergyController _energyController;

        [SerializeField]
        private FuelBarController _fuelBarController;

        [SerializeField]
        private CurrencyController _currencyController;

        [SerializeField]
        private List<LocationEffectView> _locationEffectList;

        [SerializeField]
        private CustomText _requiredResourceAmount;

        [SerializeField]
        private CustomText _requiredResourceLabel;

        [SerializeField]
        private Image _requiredResourceIcon;

        private ValueTuple<RectTransform, GameObject>[] _swipeBlockersTuples = Array.Empty<ValueTuple<RectTransform, GameObject>>();

        [field: SerializeField]
        // PORTED_RVA: 0x5006568
        // PORTED_RVA: 0x5007443
        public GameObject LocationEffectRoot { get; private set; }

        [field: SerializeField]
        // PORTED_RVA: 0x5006574
        // PORTED_RVA: 0x5007472
        public PriceView BlueButtonPriceView { get; private set; }

        [field: SerializeField]
        // PORTED_RVA: 0x500657c
        // PORTED_RVA: 0x5007501
        public PriceView OrangeButtonPriceView { get; private set; }

        [field: SerializeField]
        // PORTED_RVA: 0x5006584
        // PORTED_RVA: 0x5007530
        public StateElementBase WarningInfoState { get; private set; }

        [field: SerializeField]
        // PORTED_RVA: 0x500658c
        // PORTED_RVA: 0x5007555
        public Localize WarningInfoLocalize { get; private set; }

        [field: SerializeField]
        // PORTED_RVA: 0x5006594
        // PORTED_RVA: 0x5007581
        public Image WarningInfoImage { get; private set; }

        // PORTED_RVA: 0x5006570
        public Button CloseButton => _closeButton;

        // PORTED_RVA: 0x5006578
        public Button RequirementButton => _requirementButton;

        // PORTED_RVA: 0x5006580
        public LocationRewardsContainer LocationRewardsContainer => _locationRewardsContainer;

        // PORTED_RVA: 0x5006588
        public LocationEncounterContainer LocationEncounterContainer => _locationEncounterContainer;

        // PORTED_RVA: 0x5006590
        public LocationBossEncounterContainer LocationBossEncounterContainer => _locationBossEncounterContainer;

        // PORTED_RVA: 0x5006598
        public Button RefreshButton => _refreshButton;

        // PORTED_RVA: 0x50065a0
        public AlphaAnimation RefreshAnimation => _refreshAnimation;

        // PORTED_RVA: 0x50065a8
        public IEnumerable<MovementControllerBase> MovementControllers => _movementsContainer.MovementControllers;

        // PORTED_RVA: 0x50065c0
        public IEnumerable<MovementControllerBase> AutoPassControllers => _movementsContainer.AutoPassControllers;

        // PORTED_RVA: 0x50065d8
        public MovementsContainer MovementsContainer => _movementsContainer;

        // PORTED_RVA: 0x50065e0
        public EnergyController EnergyController => _energyController;

        // PORTED_RVA: 0x50065e8
        public FuelBarController FuelBarController => _fuelBarController;

        // PORTED_RVA: 0x50065f0
        public CurrencyController CurrencyController => _currencyController;

        // PORTED_RVA: 0x50065f8
        public List<LocationEffectView> LocationEffectList => _locationEffectList;

        // PORTED_RVA: 0x5006600
        public bool IsRefreshButtonAvailable => _refreshButtonGO.activeSelf;

        // PORTED_RVA: 0x5006618
        private void Awake()
        {
            _swipeBlockersTuples = new ValueTuple<RectTransform, GameObject>[_swipeBlockers.Length];
            for (int i = 0; i < _swipeBlockers.Length; i++)
            {
                RectTransform blocker = _swipeBlockers[i];
                _swipeBlockersTuples[i] = new ValueTuple<RectTransform, GameObject>(blocker, blocker.gameObject);
            }
        }

        // PORTED_RVA: 0x5005404
        public void SetHeader(string opponentName, string defaultTitleTerm, Sprite locationImage)
        {
            string titleText;
            if (!string.IsNullOrEmpty(opponentName))
            {
                string baseTemplate = LocalizationManager.GetTermTranslation("ui_destination_players_base");
                titleText = string.Format(baseTemplate, TextHelper.CorrectName(_title.font, opponentName));
            }
            else
            {
                titleText = LocalizationManager.GetTermTranslation(defaultTitleTerm);
            }
            _title.SetText(titleText);
            _locationIcon.sprite = locationImage;
        }

        internal void SetTitleOverride(string customTitle)
        {
            if (_title != null && !string.IsNullOrEmpty(customTitle))
            {
                _title.SetText(customTitle);
            }
        }

        // PORTED_RVA: 0x500673c
        public void SetLocationAvailability(LocationAvailabilityState state, string descriptionTerm = null)
        {
            _locationAvailabilityState.State = (int)state;
            _requirementLabel.text = !string.IsNullOrEmpty(descriptionTerm)
                ? LocalizationManager.GetTermTranslation(descriptionTerm)
                : string.Empty;
        }

        // PORTED_RVA: 0x5006824
        public void SetRequiredResource(ValueTuple<int, int> resourceAmount, string labelTerm, Sprite resourceIcon)
        {
            _requiredResourceAmount.text = string.Format("{0}/{1}", resourceAmount.Item1, resourceAmount.Item2);
            _requiredResourceLabel.text = LocalizationManager.GetTermTranslation(labelTerm);
            _requiredResourceIcon.sprite = resourceIcon;
        }

        // PORTED_RVA: 0x500696c
        public void SetMovementButtonsLayout(bool rideActive, bool walkActive, bool runActive)
        {
            MovementButtonsLayoutState state;
            if (!rideActive)
            {
                state = walkActive && runActive
                    ? MovementButtonsLayoutState.WalkAndRun
                    : MovementButtonsLayoutState.SingleAvailable;
            }
            else if (walkActive)
            {
                state = runActive
                    ? MovementButtonsLayoutState.AllAvailable
                    : MovementButtonsLayoutState.WalkAndRide;
            }
            else
            {
                state = runActive
                    ? MovementButtonsLayoutState.RunAndRide
                    : MovementButtonsLayoutState.SingleAvailable;
            }
            _transportAvailabilityLayoutState.State = (int)state;
        }

        // PORTED_RVA: 0x500557c
        public void SetWatchtowerAvailability(bool isAvailable)
        {
            _watchtowerAvailabilityState.State = (int)(isAvailable ? WatchtowerAvailabilityState.Available : WatchtowerAvailabilityState.NotAvailable);
        }

        // PORTED_RVA: 0x500559c
        public void SetThreatLevel(ContentView[] threatContentViews, Func<string, Sprite> spriteGetter)
        {
            _locationStatsContainer.SetThreatLevel(threatContentViews, spriteGetter);
        }

        // PORTED_RVA: 0x5006b08
        public void UpdateRefreshButton(bool active, int amount = 0, int currentAttempts = 0, int maxAttempts = 0)
        {
            _refreshButtonGO.SetSafeActive(active);
            if (!active)
            {
                return;
            }
            _refreshButtonAmount.text = amount.ToString();
            _refreshAttempts.text = string.Concat(currentAttempts.ToString(), "/", maxAttempts.ToString());
        }

        // PORTED_RVA: 0x5003dec
        public void SetBackgroundRaycast(bool value)
        {
            _backgroundImage.raycastTarget = value;
        }

        // PORTED_RVA: 0x50052bc
        public bool IsBackGround(TouchControllerGesture gesture)
        {
            Canvas rootCanvas = _backgroundImage.canvas.rootCanvas;
            Camera worldCamera = rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : rootCanvas.worldCamera;
            for (int i = 0; i < _swipeBlockersTuples.Length; i++)
            {
                if (_swipeBlockersTuples[i].Item2.activeInHierarchy &&
                    RectTransformUtility.RectangleContainsScreenPoint(_swipeBlockersTuples[i].Item1, gesture.Position, worldCamera))
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x5006be0
        public GoToLocationDialogContainer()
        {
        }
    }
}
