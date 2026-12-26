// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.ExtPaymentInfo.ExtPaymentInfoDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Dialogs;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.ExtPaymentInfo
{
    public class ExtPaymentInfoDialog : ModalDialogController
    {
        [SerializeField]
        private ExtPaymentInfoDialogContainer _container;

        private IViewController _viewController;
        private OverlayDialogDescription _dialogViewDescription;

        // PORTED_RVA: 0x4f8cb64
        protected override void OnInit()
        {
            _dialogViewDescription = _manager.References.OverlayDialogs["ext_payment_dialog"];
            _viewController = CreateViewController(_manager, _container, _dialogViewDescription);
        }

        // PORTED_RVA: 0x4f8cc14
        private IViewController CreateViewController(GameManager manager, ExtPaymentInfoDialogContainer container, OverlayDialogDescription dialogViewDescription)
        {
            if (manager.PaymentsManagerSupervisor.Context.StoreSettings.ExternalStoreType == Platform.Store.Yookassa)
            {
                return new YookassaViewController(manager, container, dialogViewDescription);
            }

            return new YandexViewController(container, dialogViewDescription);
        }

        // PORTED_RVA: 0x4f8cf60
        protected override void OnShow()
        {
            _viewController.OnShow();
        }

        // PORTED_RVA: 0x4f8d000
        protected override void OnHide()
        {
            _viewController.OnHide();
        }

        // PORTED_RVA: 0x4f8d0a4
        protected override void OnNativeReturn()
        {
            Hide();
        }

        // PORTED_RVA: 0x4f8d0b4
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4f8d148
        protected override void OnDispose()
        {
            _viewController.Dispose();
        }

        // PORTED_RVA: 0x4f8d1ec
        public ExtPaymentInfoDialog()
        {
        }
    }
}
