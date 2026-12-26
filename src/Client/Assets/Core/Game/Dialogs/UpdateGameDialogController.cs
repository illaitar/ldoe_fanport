// PORTED_CLASS: Assets.Core.Game.Dialogs.UpdateGameDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Manager.ConnectionInitializers;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;

namespace Assets.Core.Game.Dialogs
{
    public class UpdateGameDialogController : ModalDialogController
    {
        private string _appUrl;

        // PORTED_RVA: 0x4daaa58
        protected override void OnShow()
        {
            ConnectionInfo connectionInfo = _manager.ConnectionInfo ?? GetParam<ConnectionInfo>("connection_info");
            _appUrl = StoreAppLauncher.GetAppUrl(StoreAppLauncher.UrlType.Regular, connectionInfo);
        }

        // PORTED_RVA: 0x4daab04
        protected override async void OnConfirmButtonClick()
        {
            await StoreAppLauncher.LaunchAppUpdateAsync(_appUrl);
            if (Platform.CurrentAndroid != Platform.Android.Samsung &&
                Platform.CurrentAndroid != Platform.Android.Catappult &&
                Platform.CurrentAndroid != Platform.Android.Xiaomi &&
                Platform.CurrentAndroid != Platform.Android.Kefir)
            {
                Application.Quit();
            }
        }

        // PORTED_RVA: 0x4daabac
        protected override void OnBackgroundButtonClick()
        {
        }

        // PORTED_RVA: 0x4daabb0
        protected override void OnNativeReturn()
        {
        }

        // PORTED_RVA: 0x4daabb4
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4daac48
        public UpdateGameDialogController()
        {
        }
    }
}
