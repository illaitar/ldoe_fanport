// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.ConfirmResetDialog
using System;
using Assets.Core.Game.Dialogs;
using Assets.Core.Manager.ServerCommands;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Ecs.Resource;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class ConfirmResetDialog : ModalDialogController
    {
        private Action<bool> _onClose;
        [SpaceAttribute]
        public CustomText QuestionLabel;
        public CustomText DonateAmountLabel;
        public Image DonateIcon;
        public Image ResourceIcon;
        public CustomText AmountLabel;
        [SpaceAttribute]
        public Button CancelButton;
        private IResource _donate;
        private IServerCommandModel _commandModel;

        // PORTED_RVA: 0x502db20
        protected override void OnInit()
        {
            CancelButton.onClick.AddListener(CallCancel);
            _donate = _manager.Player.Context.SyncModels.UserModel.Resources["coins"];
            UpdateDonate();
            _commandModel = _manager.Player.ServerCommandModel;
            Attach();
        }

        // PORTED_RVA: 0x502e00c
        public void SetResource(string resource, bool updateResourceIcon = false)
        {
            _donate = _manager.Player.Context.SyncModels.UserModel.Resources[resource];
            Sprite sprite = _manager.LoadManager.GetSprite(_manager.References.ServerResourceViewDescriptions[resource].IconSmall);
            DonateIcon.sprite = sprite;
            if (updateResourceIcon)
            {
                ResourceIcon.sprite = sprite;
            }
        }

        // PORTED_RVA: 0x502de68
        private void Attach()
        {
            _commandModel.OnActionAdded += OnActionAdded;
            _commandModel.OnActionClear += OnActionClear;
        }

        // PORTED_RVA: 0x502e284
        private void Detach()
        {
            _commandModel.OnActionAdded -= OnActionAdded;
            _commandModel.OnActionClear -= OnActionClear;
        }

        // PORTED_RVA: 0x502e42c
        private void OnActionClear()
        {
            UpdateButton();
        }

        // PORTED_RVA: 0x502e4ec
        private void OnActionAdded(IClientCommand command)
        {
            UpdateButton();
        }

        // PORTED_RVA: 0x502e430
        public void UpdateButton()
        {
            CancelButton.interactable = _commandModel.IsEmpty;
        }

        // PORTED_RVA: 0x502e4f0
        private void DonateOnChanged(IResource resource, long oldValue, long newValue)
        {
            UpdateDonate();
        }

        // PORTED_RVA: 0x502dd94
        private void UpdateDonate()
        {
            DonateAmountLabel.text = _donate.Amount.ToString();
        }

        // PORTED_RVA: 0x502e4f4
        public void SetText(string text, string amount)
        {
            QuestionLabel.text = text;
            AmountLabel.text = amount;
        }

        // PORTED_RVA: 0x502e5b0
        public void AddOnConfirm(Action<bool> action)
        {
            _onClose += action;
        }

        // PORTED_RVA: 0x502e658
        protected override void OnConfirmButtonClick()
        {
            CallOnClose(true);
            base.OnConfirmButtonClick();
        }

        // PORTED_RVA: 0x502e6b0
        protected override void OnBackgroundButtonClick()
        {
            CallOnClose(false);
            base.OnBackgroundButtonClick();
        }

        // PORTED_RVA: 0x502e678
        protected void CallOnClose(bool result)
        {
            _onClose?.Invoke(result);
            _onClose = null;
        }

        // PORTED_RVA: 0x502e6d0
        protected void CallCancel()
        {
            _manager.SoundManager.PlaySound("sounds/interface/main_click");
            if (IsShow)
            {
                OnBackgroundButtonClick();
            }
        }

        // PORTED_RVA: 0x502e738
        protected override void OnShow()
        {
            base.OnShow();
            UpdateDonate();
            _donate.AmountChanged += DonateOnChanged;
        }

        // PORTED_RVA: 0x502e83c
        protected override void OnHide()
        {
            base.OnHide();
            _donate.AmountChanged -= DonateOnChanged;
        }

        // PORTED_RVA: 0x502e93c
        protected override void OnNativeReturn()
        {
            OnBackgroundButtonClick();
        }

        // PORTED_RVA: 0x502e94c
        public override void Dispose()
        {
            Detach();
            _donate.AmountChanged -= DonateOnChanged;
            _onClose = null;
            CancelButton.onClick.RemoveListener(CallCancel);
            base.Dispose();
        }

        // PORTED_RVA: 0x502eacc
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x502eb60
        public ConfirmResetDialog()
        {
        }
    }
}
