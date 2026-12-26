// PORTED_CLASS: Assets.Core.Game.Dialogs.Healer.HealerDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager.LocalCommands;
using Assets.Core.Manager.ModelViews.Ads;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Healer;
using Assets.Core.Models.Healer.View;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Models.Unit;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace Assets.Core.Game.Dialogs.Healer
{
    public class HealerDialog : ModalDialogController
    {
        public CanvasGroup CanvasGroup;
        public Button LaterButton;
        public CustomText Timer;
        public HealerDialogItemController[] Items;
        public AdsButtonContainer AdsEatContainer;
        public AdsButtonContainer AdsRerollContainer;
        private Selection<HealerDialogItemController> _selection;
        private IPlayerHealerModel _healer;
        private HealerView _healerView;
        private AdsButtonController _adsEatController;
        private AdsButtonController _adsRerollController;
        private Coroutine _timerCoroutine;
        private Coroutine _adsStatusCoroutine;
        private WaitForSeconds _timerWait;

        // PORTED_RVA: 0x4ff98c8
        protected override void OnInit()
        {
            base.OnInit();
            _healer = _manager.Player.PlayerHealerModel;
            _healerView = _manager.References.HealerViews["0"];
            _timerWait = new WaitForSeconds(1f);
            _selection = new Selection<HealerDialogItemController>();
            for (int i = 0; i < Items.Length; i++)
            {
                Items[i].Init(_manager, i, _selection);
            }

            _selection.Selected += OnSelected;
            LaterButton.onClick.AddListener(OnLateButtonClick);

            _adsEatController = new AdsButtonController(_manager, AdsEatContainer, "healer");
            _adsEatController.Activate();
            _adsEatController.Clicked += OnEatButtonClick;

            _adsRerollController = new AdsButtonController(_manager, AdsRerollContainer, "healer_reroll");
            _adsRerollController.Activate();
            _adsRerollController.Clicked += OnRerollButtonClick;

            CallInited();
        }

        // PORTED_RVA: 0x4ff9df8
        private void OnSelected(Selection<HealerDialogItemController> self, HealerDialogItemController oldItem, HealerDialogItemController newItem)
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
            if (newItem != null)
            {
                _manager.Player.AddStateTrigger("healer_item_selected");
            }
            else
            {
                _manager.Player.RemoveStateTrigger("healer_item_selected");
            }

            UpdateButtons();
        }

        // PORTED_RVA: 0x4ff9ee8
        private void UpdateButtons()
        {
            _adsRerollController.SetInteractable(_manager.ModelView.AdsModelView.CheckAvailable(_manager.EntityContext, "healer_reroll"));
            _adsEatController.SetInteractable(_selection.Item != null && _manager.ModelView.AdsModelView.CheckAvailable(_manager.EntityContext, "healer"));
        }

        // PORTED_RVA: 0x4ffa034
        private void OnLateButtonClick()
        {
            Hide();
        }

        // PORTED_RVA: 0x4ffa03c
        private void OnEatButtonClick()
        {
            if (!_manager.ModelView.AdsModelView.CheckAvailable(_manager.EntityContext, "healer"))
            {
                return;
            }

            _healer.SelectItem(_selection.Item.Index);
            IEither<Unit, string> buffName = _healer.GetBuffName();
            if (buffName.IsRight)
            {
                _manager.AnalyticsManager.HealerAdsStart(buffName.AsRight);
            }

            Hide();
        }

        // PORTED_RVA: 0x4ffa2d0
        private async void OnRerollButtonClick()
        {
            if (_manager.ModelView.AdsModelView.CheckAvailable(_manager.EntityContext, "healer_reroll"))
            {
                HealerRerollLocalCommand command = new HealerRerollLocalCommand(_manager.Player, new SpendAdImpressionCommand(_manager.Player));
                RewardedAdsContext adsContext = new RewardedAdsContext(_manager.EntityContext, "healer_reroll");
                if (await _manager.EntityContext.LocalCommandController.TryExecuteAction<IAdsContext>(command, _manager.ModelView.AdsModelView.ShowAds, adsContext))
                {
                    _healer.Reroll();
                }
            }
        }

        // PORTED_RVA: 0x4ffa378
        private void OnRerolled()
        {
            _selection.Item = null;
            _adsEatController.SetInteractable(false);
            for (int i = 0; i < Items.Length; i++)
            {
                Items[i].Setup(_healerView.Items[_healer.Indices[i]]);
            }

            UpdateButtons();
        }

        // PORTED_RVA: 0x4ffa5e4
        private IEnumerator AdsStatusRoutine()
        {
            while (true)
            {
                yield return _timerWait;
                UpdateButtons();
            }
        }

        // PORTED_RVA: 0x4ffa678
        private void StartTimer()
        {
            StopTimer();
            _timerCoroutine = StartCoroutine(TimerRoutine());
        }

        // PORTED_RVA: 0x4ffa6b0
        private void StopTimer()
        {
            if (_timerCoroutine == null)
            {
                return;
            }

            StopCoroutine(_timerCoroutine);
            _timerCoroutine = null;
        }

        // PORTED_RVA: 0x4ffa6e0
        private IEnumerator TimerRoutine()
        {
            double time = 5.0;
            do
            {
                time = _healer.LastTs + _healerView.Duration - _manager.TsNow.Now;
                Timer.text = string.Format("{0}", TextHelper.ParsTime(time));
                yield return _timerWait;
            }
            while (time > 2.0);

            _timerCoroutine = null;
            Hide();
        }

        // PORTED_RVA: 0x4ffa74c
        private void StopAdsStatusCoroutine()
        {
            if (_adsStatusCoroutine == null)
            {
                return;
            }

            StopCoroutine(_adsStatusCoroutine);
            _adsStatusCoroutine = null;
        }

        // PORTED_RVA: 0x4ffa7a4
        protected override void OnShow()
        {
            base.OnShow();
            for (int i = 0; i < Items.Length; i++)
            {
                Items[i].Setup(_healerView.Items[_healer.Indices[i]]);
            }

            _healer.OnRerolled += OnRerolled;
            StartTimer();
            UpdateButtons();
            _adsStatusCoroutine = StartCoroutine(AdsStatusRoutine());
        }

        // PORTED_RVA: 0x4ffaa44
        protected override void OnShown()
        {
            base.OnShown();
            CanvasGroup.interactable = true;
        }

        // PORTED_RVA: 0x4ffaa70
        protected override void OnHide()
        {
            base.OnHide();
            StopTimer();
            StopAdsStatusCoroutine();
            _healer.OnRerolled -= OnRerolled;
            _selection.Item = null;
            CanvasGroup.interactable = false;
        }

        // PORTED_RVA: 0x4ffabbc
        protected override void OnNativeReturn()
        {
            OnCancel(null);
        }

        // PORTED_RVA: 0x4ffabd0
        public override void Dispose()
        {
            LaterButton.onClick.RemoveListener(OnLateButtonClick);
            if (_adsEatController != null)
            {
                _adsEatController.Clicked -= OnEatButtonClick;
                _adsEatController.Deactivate();
                _adsEatController = null;
            }

            if (_adsRerollController != null)
            {
                _adsRerollController.Clicked -= OnRerollButtonClick;
                _adsRerollController.Deactivate();
                _adsRerollController = null;
            }

            if (_selection != null)
            {
                _selection.Selected -= OnSelected;
            }
            _selection = null;

            StopTimer();
            StopAdsStatusCoroutine();

            for (int i = 0; i < Items.Length; i++)
            {
                Items[i].Dispose();
            }

            _healer = null;
            _timerWait = null;
            _healerView = null;
            base.Dispose();
        }

        // PORTED_RVA: 0x4ffae50
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4ffaee4
        public HealerDialog()
        {
        }
    }
}
