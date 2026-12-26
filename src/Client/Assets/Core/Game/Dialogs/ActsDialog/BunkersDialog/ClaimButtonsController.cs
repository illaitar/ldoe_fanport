// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.ClaimButtonsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.Descriptions;
using Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.UnpackDialog;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Extensions;
using Assets.Core.Factory;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog
{
    public class ClaimButtonsController : ControllerBase
    {
        [SerializeField]
        private GameObject _skipButtonGO;
        [SerializeField]
        private Button _skipButton;
        [Space]
        [SerializeField]
        private GameObject _unpackRewardsButtonGO;
        [SerializeField]
        private Button _unpackRewardsButton;
        [Space]
        [SerializeField]
        private CustomText _priceAmount;
        [SerializeField]
        private Image _currencyIcon;

        private GameManager _manager;
        private BunkersDescription _description;
        private BunkersDialogModelView _modelView;
        private ISyncPriceAction _skipTimeAction;
        private IAmountObserver _availableToCollectTsObserver;
        private int _oldPrice;

        // PORTED_RVA: 0x52f5fe4
        public void Init(GameManager manager, BunkersDescription description, BunkersDialogModelView modelView)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _description = description;
            _modelView = modelView;
            _skipTimeAction = _manager.References.SyncActions[_description.SkipTimerActionId];
            _availableToCollectTsObserver = FactoryManager.Factory.Build<IAmountObserver>(_description.AvailableToCollectTs.Type, new object[]
            {
                _manager.Player,
                _description.AvailableToCollectTs
            });
            _currencyIcon.sprite = _manager.LoadManager.GetSprite(_skipTimeAction.GetResourceIcon(_manager.References));
            _oldPrice = (int)_skipTimeAction.SyncPrice.GetAmount(_manager.Player, _manager.EntityContext.Arguments);
            _priceAmount.text = _oldPrice.ToString();
            UpdateButtonsState();
            Attach();
        }

        // PORTED_RVA: 0x52f6d98
        private void OnRewardsUnlocked()
        {
            UpdateButtonsState();
        }

        // PORTED_RVA: 0x52f6d9c
        private void OnForceModelViewUpdate()
        {
            UpdateButtonsState();
            UpdatePrice();
        }

        // PORTED_RVA: 0x52f6f78
        private void OnLevelUp(IList<int> arg1, IList<int> arg2)
        {
            UpdateButtonsState();
        }

        // PORTED_RVA: 0x52f6f7c
        private void OnTsAmountChanged(IAmountObserver observer)
        {
            UpdateButtonsState();
        }

        // PORTED_RVA: 0x52f6f80
        private void OnSkipClick()
        {
            ConfirmDonateDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<ConfirmDonateDialog>("confirm_donate");
            int price = (int)_skipTimeAction.SyncPrice.GetAmount(_manager.Player, _manager.EntityContext.Arguments);
            dialog.SetText(_description.ConfirmSkipDialogContentId, price.ToString());
            dialog.SetResource(_skipTimeAction.SyncPrice.ResourceId);
            dialog.AddOnConfirm(OnSkipTimeDialogClose);
            dialog.Show();
        }

        // PORTED_RVA: 0x52f72d8
        private void OnSkipTimeDialogClose(bool isUserAgree)
        {
            if (!isUserAgree)
            {
                return;
            }

            if (_skipTimeAction.CheckRequirement(_manager.Player, _manager.EntityContext.Arguments)
                && _skipTimeAction.CheckPrice(_manager.Player, _manager.EntityContext.Arguments))
            {
                _skipTimeAction.Make(_description.SkipTimerPlaceAnalytics, _manager.Player);
                return;
            }

            Dictionary<string, object> param = new Dictionary<string, object>();
            param.Add("category", "money");
            param.Add("action", (Action)(() => OnShopHide(_manager)));
            _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", param);
        }

        // PORTED_RVA: 0x52f7670
        private void OnShopHide(GameManager manager)
        {
            Dictionary<string, object> param = new Dictionary<string, object>();
            param.Add("id", manager.Player.ActsAndBunkers.BunkersModel.Id);
            manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("acts_and_bunkers_dialog", param));
        }

        // PORTED_RVA: 0x52f7804
        private void OnUnpackClick()
        {
            UnpackBunkerRewardsDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<UnpackBunkerRewardsDialog>("bunker_unpack_rewards_dialog");
            Dictionary<string, object> param = new Dictionary<string, object>();
            param.Add("description", _description);
            dialog.SetupParams(param);
            dialog.DialogStartedHide += OnUnpackDialogHide;
            dialog.Show();
        }

        // PORTED_RVA: 0x52f7a1c
        private void OnUnpackDialogHide()
        {
            _modelView.CallUnpackDialogHidden();
        }

        // PORTED_RVA: 0x52f685c
        private void UpdateButtonsState()
        {
            bool hasRewards = _description.RewardsAmounts.Any(amount => amount.Generate(_manager.Player, _manager.EntityContext.Arguments) > 0.0);
            if (!_description.AvailableToCollectRequirement.Check(_manager.Player, _manager.EntityContext.Arguments))
            {
                _skipButtonGO.SetSafeActive(true);
                _skipButton.interactable = hasRewards;
                _unpackRewardsButtonGO.SetSafeActive(false);
            }
            else
            {
                _skipButtonGO.SetSafeActive(false);
                _unpackRewardsButtonGO.SetSafeActive(true);
                _unpackRewardsButton.interactable = hasRewards;
            }
        }

        // PORTED_RVA: 0x52f7a48
        private void OnSecondsRateTick()
        {
            UpdatePrice();
        }

        // PORTED_RVA: 0x52f6db4
        private void UpdatePrice()
        {
            int price = (int)_skipTimeAction.SyncPrice.GetAmount(_manager.Player, _manager.EntityContext.Arguments);
            if (price == _oldPrice)
            {
                return;
            }

            _oldPrice = price;
            _priceAmount.SetText(_oldPrice.ToString());
        }

        // PORTED_RVA: 0x52f6a3c
        private void Attach()
        {
            _modelView.RewardsUnlocked += OnRewardsUnlocked;
            _modelView.ForceViewUpdate += OnForceModelViewUpdate;
            _modelView.OnLevelUp += OnLevelUp;
            _manager.ModelView.SecondsRate.OnTick += OnSecondsRateTick;
            _availableToCollectTsObserver.Changed += OnTsAmountChanged;
            _skipButton.onClick.AddListener(OnSkipClick);
            _unpackRewardsButton.onClick.AddListener(OnUnpackClick);
            _availableToCollectTsObserver.Attach();
        }

        // PORTED_RVA: 0x52f7a4c
        private void Detach()
        {
            _modelView.RewardsUnlocked -= OnRewardsUnlocked;
            _modelView.ForceViewUpdate -= OnForceModelViewUpdate;
            _modelView.OnLevelUp -= OnLevelUp;
            _manager.ModelView.SecondsRate.OnTick -= OnSecondsRateTick;
            _availableToCollectTsObserver.Changed -= OnTsAmountChanged;
            _skipButton.onClick.RemoveListener(OnSkipClick);
            _unpackRewardsButton.onClick.RemoveListener(OnUnpackClick);
            _availableToCollectTsObserver.Detach();
        }

        // PORTED_RVA: 0x52f7dac
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            Detach();
        }

        // PORTED_RVA: 0x52f7dd4
        public ClaimButtonsController()
        {
        }
    }
}
