// PORTED_CLASS: Assets.Core.Game.Dialogs.Midseasons.MidSeasonDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.EventCalendar.Core.Models.Items;
using Assets.Core.Game.Shop;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.Resources;
using Core.Sync.Controllers.Ui;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace Assets.Core.Game.Dialogs.Midseasons
{
    public class MidSeasonDialog : ModalDialogController
    {
        public MidSeasonDialogContainer Container;
        private MidSeasonViewDescription _description;
        private UiSelectController _buttonSelectController;
        private int _currentPanelId;
        private IRequirementObserver _endEventObserver;
        private bool _needToUpdateTimer;
        private string _eventId;

        // PORTED_RVA: 0x4fbac10
        protected override void OnInit()
        {
            InitControllers();
        }

        // PORTED_RVA: 0x4fbac14
        private void InitControllers()
        {
            foreach (MidSeasonPanelControllerBase controller in Container.MidSeasonPanelControllers)
            {
                if (controller != null)
                {
                    controller.Init(_manager, Id);
                }
            }
        }

        // PORTED_RVA: 0x4fbada0
        protected override void OnShow()
        {
            string contentId = GetParam<string>("content_id", "midseason_dialog");
            int panelId = GetParam<int>("panel_id", 0);
            _eventId = GetParam<string>("event_id", "zombie_hunting");
            _description = new MidSeasonViewDescription(_manager, contentId, _manager.References.ContentViews[contentId].ParamsNode);
            _endEventObserver = FactoryManager.Factory.Build<IRequirementObserver>(_description.EndEventRequirement.Type, _manager.Player, _description.EndEventRequirement);
            Container.Root.SetSafeActive(true);
            DrawResources();
            _buttonSelectController = new UiSelectController(_manager.SoundManager, Container.GroupSelect, _description.TabClickSound);
            _buttonSelectController.Activate();
            _buttonSelectController.SetSelectItem("rewards");
            SwitchPanelDialog(panelId);
            Attach();
        }

        // PORTED_RVA: 0x4fbb1e8
        private void DrawResources()
        {
            Container.FirstCurrencyImage.sprite = _manager.LoadManager.GetSprite(_manager.References.ResourceViewDescriptions[_description.FirstCurrencyResource.Id].Icon);
            Container.SecondCurrencyImage.sprite = _manager.LoadManager.GetSprite(_manager.References.ResourceViewDescriptions[_description.SecondCurrencyResource.Id].Icon);
            Container.ThirdCurrencyImage.sprite = _manager.LoadManager.GetSprite(_manager.References.ServerResourceViewDescriptions[_description.SyncResource.Id].Icon);
            Container.FirstCurrencyText.SetText(string.Format("{0}", (int)_description.FirstCurrencyResource.GetAmount()));
            Container.SecondCurrencyText.SetText(string.Format("{0}", (int)_description.SecondCurrencyResource.GetAmount()));
            Container.ThirdCurrencyText.SetText(((int)_description.SyncResource.Amount).ToString());
        }

        // PORTED_RVA: 0x4fbb780
        private void SwitchPanelDialog(int index)
        {
            _currentPanelId = index;
            HideControllers();
            Container.DialogState.State = index;
            if (index < Container.MidSeasonPanelControllers.Count && Container.MidSeasonPanelControllers[index] != null)
            {
                Container.MidSeasonPanelControllers[index].Show(_description);
            }

            for (int i = 0; i < Container.MidSeasonPanelSelections.Count; i++)
            {
                Image selection = Container.MidSeasonPanelSelections[i];
                selection.enabled = index == i;
                selection.gameObject.SetSafeActive(index == i);
            }

            SetupEndEventState();
        }

        // PORTED_RVA: 0x4fbb948
        private void Attach()
        {
            AttachEndEventObserver();
            Container.CloseButton.onClick.AddListener(OnCloseButtonClicked);
            Container.FirstSwitchButton.onClick.AddListener(OnFirstStateButtonClicked);
            Container.SecondSwitchButton.onClick.AddListener(OnSecondStateButtonClicked);
            Container.ThirdSwitchButton.onClick.AddListener(OnThirdStateButtonClicked);
            Container.BuyFirstCurrencyButton.onClick.AddListener(OnFirstCurrencyBuyClicked);
            Container.BuySecondCurrencyButton.onClick.AddListener(OnSecondCurrencyBuyClicked);
            Container.BuyThirdCurrencyButton.onClick.AddListener(OnThirdCurrencyBuyClicked);
            _description.FirstCurrencyResource.AmountChanged += OnFirstCurrencyResourceChanged;
            _description.SecondCurrencyResource.AmountChanged += OnSecondCurrencyResourceChanged;
            _description.SyncResource.AmountChanged += OnSyncResourceChanged;
            _manager.ModelView.SecondsRate.OnTick += OnSecondsRateTick;
            _manager.Player.EventCalendar.EventChanged += CalendarEventsChanged;
        }

        // PORTED_RVA: 0x4fbbf00
        private void CalendarEventsChanged(IEventCalendarItemModel eventModel)
        {
            if (string.IsNullOrEmpty(_eventId) || eventModel.Id != _eventId || !eventModel.IsExpired() || eventModel.IsVisible())
            {
                return;
            }

            SetupEndEventState();
        }

        // PORTED_RVA: 0x4fbc098
        private void SetupEndEventState()
        {
            if (_endEventObserver == null || Container == null)
            {
                return;
            }

            bool isEventActive = _endEventObserver.Check();
            Container.EndEventState.State = isEventActive ? 0 : 1;
            Container.BuyFirstCurrencyButton.interactable = isEventActive;
            Container.BuySecondCurrencyButton.interactable = isEventActive;
            Container.BuyThirdCurrencyButton.interactable = isEventActive;
            _needToUpdateTimer = !isEventActive;
            if (!isEventActive)
            {
                OnSecondsRateTick();
            }
        }

        // PORTED_RVA: 0x4fbc21c
        protected override void OnHide()
        {
            InnerDispose();
            if (Container != null)
            {
                HideControllers();
            }

            Container.Root.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4fbc2ac
        private void InnerDispose()
        {
            Detach();
            _endEventObserver = null;
            if (_buttonSelectController != null)
            {
                _buttonSelectController.Deactivate();
                _buttonSelectController = null;
            }
        }

        // PORTED_RVA: 0x4fbc2f8
        private void HideControllers()
        {
            foreach (MidSeasonPanelControllerBase controller in Container.MidSeasonPanelControllers)
            {
                if (controller != null)
                {
                    controller.Hide();
                }
            }
        }

        // PORTED_RVA: 0x4fbc47c
        private void OnSecondsRateTick()
        {
            if (!_needToUpdateTimer)
            {
                return;
            }

            double lastTs = _description.LastTsAmountToGetReward.Generate(_manager.Player);
            double remaining = Math.Max(0.0, lastTs + 1.0 - _manager.TsNow.Now);
            Container.LastTsToGetRewardTimer.text = TextHelper.ParsTime(remaining);
        }

        // PORTED_RVA: 0x4fbc68c
        private void OnEndEventObserverChanged(IRequirementObserver observer)
        {
            SetupEndEventState();
        }

        // PORTED_RVA: 0x4fbc690
        private void OnSecondCurrencyBuyClicked()
        {
            ShopDialogController shopDialog = _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.GetDialog<ShopDialogController>("shop");
            shopDialog?.OpenShopPackDialog(_description.SecondCurrencyPackDescription);
        }

        // PORTED_RVA: 0x4fbc74c
        private void OnFirstCurrencyBuyClicked()
        {
            ShopDialogController shopDialog = _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.GetDialog<ShopDialogController>("shop");
            shopDialog?.OpenShopPackDialog(_description.FirstCurrencyPackDescription);
        }

        // PORTED_RVA: 0x4fbc808
        private void OnThirdCurrencyBuyClicked()
        {
            Hide();
            IDictionary<string, object> dialogParams = new Dictionary<string, object>
            {
                { "category", _description.ThirdCurrencyShopCategoryId },
                { "action", new Action(() => OnShopHide(_manager, _currentPanelId)) }
            };
            _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", dialogParams);
        }

        // PORTED_RVA: 0x4fbc984
        private void OnShopHide(GameManager manager, int currentPanelId)
        {
            IDictionary<string, object> dialogParams = new Dictionary<string, object>
            {
                { "content_id", "midseason_dialog" },
                { "panel_id", currentPanelId }
            };
            manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams("midseason_dialog", dialogParams));
        }

        // PORTED_RVA: 0x4fbcb18
        private void OnFirstCurrencyResourceChanged(global::Assets.Core.Models.Resources.IResource resource, double oldvalue, double newvalue)
        {
            Container.FirstCurrencyText.SetText(string.Format("{0}", (int)newvalue));
        }

        // PORTED_RVA: 0x4fbcbd4
        private void OnSecondCurrencyResourceChanged(global::Assets.Core.Models.Resources.IResource resource, double oldvalue, double newvalue)
        {
            Container.SecondCurrencyText.SetText(string.Format("{0}", (int)newvalue));
        }

        // PORTED_RVA: 0x4fbcc90
        private void OnSyncResourceChanged(Framework.Legacy.Ecs.Resource.IResource resource, long oldamount, long newamount)
        {
            Container.ThirdCurrencyText.SetText(string.Format("{0}", (int)newamount));
        }

        // PORTED_RVA: 0x4fbcd2c
        private void OnThirdStateButtonClicked()
        {
            if (Container.DialogState.State == 2)
            {
                return;
            }

            SwitchPanelDialog(2);
        }

        // PORTED_RVA: 0x4fbcd74
        private void OnSecondStateButtonClicked()
        {
            if (Container.DialogState.State == 1)
            {
                return;
            }

            SwitchPanelDialog(1);
        }

        // PORTED_RVA: 0x4fbcdbc
        private void OnFirstStateButtonClicked()
        {
            if (Container.DialogState.State == 0)
            {
                return;
            }

            SwitchPanelDialog(0);
        }

        // PORTED_RVA: 0x4fbce00
        private void OnCloseButtonClicked()
        {
            Hide();
        }

        // PORTED_RVA: 0x4fbce10
        protected override void OnNativeReturn()
        {
            Hide();
        }

        // PORTED_RVA: 0x4fbce20
        private void DisposeControllers()
        {
            foreach (MidSeasonPanelControllerBase controller in Container.MidSeasonPanelControllers)
            {
                if (controller != null)
                {
                    controller.Dispose();
                }
            }
        }

        // PORTED_RVA: 0x4fbcfa4
        private void AttachEndEventObserver()
        {
            _endEventObserver.Attach();
            _endEventObserver.Completed += OnEndEventObserverChanged;
            _endEventObserver.Incompleted += OnEndEventObserverChanged;
        }

        // PORTED_RVA: 0x4fbd184
        private void Detach()
        {
            DetachEndEventObserver();
            if (Container != null)
            {
                Container.CloseButton.onClick.RemoveListener(OnCloseButtonClicked);
                Container.FirstSwitchButton.onClick.RemoveListener(OnFirstStateButtonClicked);
                Container.SecondSwitchButton.onClick.RemoveListener(OnSecondStateButtonClicked);
                Container.ThirdSwitchButton.onClick.RemoveListener(OnThirdStateButtonClicked);
                Container.BuyFirstCurrencyButton.onClick.RemoveListener(OnFirstCurrencyBuyClicked);
                Container.BuySecondCurrencyButton.onClick.RemoveListener(OnSecondCurrencyBuyClicked);
                Container.BuyThirdCurrencyButton.onClick.RemoveListener(OnThirdCurrencyBuyClicked);
            }

            if (_description != null)
            {
                _description.FirstCurrencyResource.AmountChanged -= OnFirstCurrencyResourceChanged;
                _description.SecondCurrencyResource.AmountChanged -= OnSecondCurrencyResourceChanged;
                _description.SyncResource.AmountChanged -= OnSyncResourceChanged;
            }

            _manager.ModelView.SecondsRate.OnTick -= OnSecondsRateTick;
            _manager.Player.EventCalendar.EventChanged -= CalendarEventsChanged;
        }

        // PORTED_RVA: 0x4fbd784
        private void DetachEndEventObserver()
        {
            if (_endEventObserver == null)
            {
                return;
            }

            _endEventObserver.Detach();
            _endEventObserver.Completed -= OnEndEventObserverChanged;
            _endEventObserver.Incompleted -= OnEndEventObserverChanged;
        }

        // PORTED_RVA: 0x4fbd97c
        protected override void OnDispose()
        {
            InnerDispose();
            if (Container != null)
            {
                DisposeControllers();
            }
        }

        // PORTED_RVA: 0x4fbd9fc
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4fbda90
        public MidSeasonDialog()
        {
        }
    }
}
