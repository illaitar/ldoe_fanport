using Assets.Core.Manager.BtlConnectManager;
using Utils;

namespace Assets.Core.Manager.ConnectionInitializers
{
    public class MobileConnectionInitializer : LocalConnectionInitializer
    {
        public MobileConnectionInitializer(GameManager manager, ConnectionParams connectionParams, IConfigUrlParametrizer urlParametrizer)
            : base(manager, connectionParams, urlParametrizer)
        {
        }

        protected override void OnActivate()
        {
            if (!SystemRequirementHelper.Validate() && LdoePlayerPrefs.GetInt("system_requirements_dialog", 0) < 1)
            {
                _manager.ModalDialogsManager.SystemRequirementsDialogController.OnConfirm += dontShowAgain =>
                {
                    if (dontShowAgain)
                    {
                        LdoePlayerPrefs.SetInt("system_requirements_dialog", 1);
                    }
                    TryShowLicenseDialog();
                };
                _manager.ModalDialogsManager.SystemRequirementsDialogController.Show();
                WasSystemRequirementDialogOpened = true;
                return;
            }

            TryShowLicenseDialog();
        }

        private void TryShowLicenseDialog()
        {
            if (LdoePlayerPrefs.GetInt("license", 0) > 0)
            {
                StartLoad();
                return;
            }

            _manager.ModalDialogsManager.LicenseDialogController.OnConfirm += () =>
            {
                _manager.ModalDialogsManager.LicenseDialogController.OnConfirm = null;
                StartLoad();
            };
            _manager.ModalDialogsManager.LicenseDialogController.Show();
        }

        private void StartLoad()
        {
            LdoePlayerPrefs.SetInt("license", 1);
            _manager.RequestManager.Init(_manager, null);
            StartLoadConfig();
        }
    }
}
