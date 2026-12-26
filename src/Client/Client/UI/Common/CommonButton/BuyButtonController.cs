using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Game;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Game.Shop.Payment;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.Shop.Views.Payment;
using Assets.Core.Manager;
using Assets.Core.Manager.IAPManagers.Models;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using UnityEngine;
using Extensions;

namespace Client.UI.Common.CommonButton
{
    public class BuyButtonController : ControllerBase
    {
        [SerializeField]
        private BuyButtonContainer _container;

        private IPayment _payment;
        private GameManager _manager;
        private IRequirement _activeRequirement;
        private IRequirementObserver _requirementObserver;

        public void Init(GameManager manager, PaymentDescription paymentDescription, IRequirement activeRequirement = null)
        {
            if (InitedController)
            {
                return;
            }
            _manager = manager;
            _payment = FactoryManager.Factory.Build<IPayment>(paymentDescription.Type, _manager, paymentDescription);
            _payment.Init();
            _activeRequirement = activeRequirement;
            if (_activeRequirement != null)
            {
                _requirementObserver = FactoryManager.Factory.Build<IRequirementObserver>(_activeRequirement.Type, _manager.Player, _activeRequirement);
            }
            UpdatePrice();
            Attach();
            CallInited();
        }

        private void Attach()
        {
            _payment.Changed += OnPaymentChanged;
            if (_requirementObserver != null)
            {
                _requirementObserver.Changed += OnRequirementChanged;
                _requirementObserver.Attach();
            }
            _container.BuyButton.onClick.AddListener(OnBuyButtonClicked);
        }

        private void Detach()
        {
            _payment.Changed -= OnPaymentChanged;
            if (_requirementObserver != null)
            {
                _requirementObserver.Changed -= OnRequirementChanged;
                _requirementObserver.Detach();
            }
            _container.BuyButton.onClick.RemoveListener(OnBuyButtonClicked);
        }

        private void UpdatePrice()
        {
            if (_payment.PriceReady)
            {
                _container.PriceText.text = _payment.FormatPrice();
                bool hasIcon = !string.IsNullOrEmpty(_payment.PriceIcon);
                _container.PriceIcon.gameObject.SetSafeActive(hasIcon);
                if (hasIcon)
                {
                    _container.PriceIcon.sprite = _manager.LoadManager.GetSprite(_payment.PriceIcon);
                }
            }
            else
            {
                _container.PriceText.text = string.Empty;
                _container.PriceIcon.gameObject.SetSafeActive(false);
            }

            _container.BuyButton.interactable = _activeRequirement == null || _activeRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
        }

        private void OnPaymentChanged()
        {
            UpdatePrice();
        }

        private void OnRequirementChanged(IRequirementObserver observer)
        {
            UpdatePrice();
        }

        private void OnBuyButtonClicked()
        {
            if (_payment.Check() && _payment.CheckPrice(_manager.Player))
            {
                _manager.SoundManager.PlaySound("sounds_interface_main_click");
                YesNoDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<YesNoDialog>("general_yes_no");
                Dictionary<string, object> dictionary = new Dictionary<string, object>
                {
                    { "name", "calendar_contract_new_contract_window_name" },
                    { "description", "calendar_contract_new_contract_window_description" },
                    { "confirm_price", _payment.FormatPrice() },
                    { "confirm_icon", _payment.PriceIcon },
                    { "confirm_button_state", 3 },
                    { "buttons_state", 0 },
                };
                dialog.SetupParams(dictionary);
                dialog.AddOnConfirm(OnConfirm);
                dialog.Show();
                return;
            }

            Dictionary<string, object> shopParams = new Dictionary<string, object>
            {
                { "category", "money" },
            };
            _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", shopParams);
        }

        private async void OnConfirm(bool dialogResult)
        {
            if (!dialogResult)
            {
                return;
            }
            Arguments arguments = new Arguments();
            SingleRewardInfo rewardInfo = RewardInfoCalculator.GetInfo(_payment.GetRewardInfo()).FirstOrDefault();
            if (rewardInfo != null)
            {
                arguments.AddString("sublabel", rewardInfo.Id);
                arguments.AddString("reward_count", ((long)rewardInfo.Amount).ToString());
            }
            await _payment.PayAsync(arguments, EmptyPaymentSessionData.Instance, _manager.Player);
        }

        public override void Dispose()
        {
            if (InitedController)
            {
                Detach();
                CallDisposed();
            }
        }
    }
}
