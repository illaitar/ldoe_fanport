namespace Assets.Core.Manager.GameLoader.GameLoadSteps
{
    public class SB2420TexasStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        private readonly global::Unity.SB2420Texas.Sb2420Texas _sb2420Texas;
        private readonly global::Unity.SB2420Texas.ImplementersFactory _factory;
        private readonly global::Unity.SB2420Texas.FSM.SB2420StateMachine _stateMachine;
        private global::UnityEngine.Coroutine _updateCoroutineInstance;

        public override string StepId => "SB2420TexasStep";
        public override string StepDescription => "Проверка возрастных ограничений. SB2420 Texas.";

        public SB2420TexasStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
            global::Assets.Core.Manager.GameLoader.GameLoadSteps.SB2420.ErrorsManager errorsManager =
                new global::Assets.Core.Manager.GameLoader.GameLoadSteps.SB2420.ErrorsManager();
            global::Assets.Core.Manager.GameLoader.GameLoadSteps.SB2420.StateMachineContext stateMachineContext =
                new global::Assets.Core.Manager.GameLoader.GameLoadSteps.SB2420.StateMachineContext(errorsManager, _manager);
            _stateMachine = new global::Unity.SB2420Texas.FSM.SB2420StateMachine(stateMachineContext);
        }

        protected override void OnLoad()
        {
            if (_updateCoroutineInstance != null)
            {
                _manager.StopCoroutine(_updateCoroutineInstance);
            }

            _updateCoroutineInstance = _manager.StartCoroutine(UpdateCoroutine());
        }

        private global::System.Collections.IEnumerator UpdateCoroutine()
        {
            _stateMachine.Start();
            while (!_stateMachine.IsFinished())
            {
                _stateMachine.Update();
                yield return null;
            }

            _stateMachine.Stop();
            global::Unity.SB2420Texas.IConsentData consentData = _stateMachine.Model.SB2420Texas.GetConsentData();
            global::Unity.SB2420Texas.FSM.Sb2420TexasResultEnum success = _stateMachine.Model.Success;
            if (success == global::Unity.SB2420Texas.FSM.Sb2420TexasResultEnum.Success ||
                (success == global::Unity.SB2420Texas.FSM.Sb2420TexasResultEnum.Warning && !CheckIfShowWarningDialog()))
            {
                CallCompleted();
            }
            else
            {
                ShowDialog(GetCustomErrorMessage(consentData));
            }

            SendAnalytics(_stateMachine.Model.Success, consentData);
        }

        private string GetCustomErrorMessage(global::Unity.SB2420Texas.IConsentData data)
        {
            string errorMessage = GetErrorMessage(data);
            if (string.IsNullOrEmpty(errorMessage))
            {
                return string.Format("{0}.{1}", (int)_stateMachine.Model.Platform, (int)_stateMachine.Model.Success);
            }

            return string.Format("{0}.{1}.{2}", (int)_stateMachine.Model.Platform, (int)_stateMachine.Model.Success, errorMessage);
        }

        private void SendAnalytics(global::Unity.SB2420Texas.FSM.Sb2420TexasResultEnum status, global::Unity.SB2420Texas.IConsentData data)
        {
            _manager.AnalyticsManager.CustomTrack(true, true, "[sb2420texas]", "status", string.Format("{0}", status), 1, "", null);
            if (status == global::Unity.SB2420Texas.FSM.Sb2420TexasResultEnum.Fail)
            {
                global::Assets.Core.Manager.CrashlyticsManager.LogException(
                    new global::Assets.Core.Exceptions.FirstCustomException("Consent check status: fail", new global::System.Diagnostics.StackTrace().ToString()));
            }

            if (data == null)
            {
                return;
            }

            string logMessage;
            if (data is global::Unity.SB2420Texas.Google.GoogleConsentData googleData)
            {
                if (googleData.ErrorCode == global::Unity.SB2420Texas.GoogleErrorCodeEnum.NO_ERROR &&
                    googleData.CustomRequestError == global::Unity.SB2420Texas.GoogleCustomRequestErrorEnum.None)
                {
                    return;
                }

                logMessage = string.Format(
                    "[{0}] Google consent data error code: {1}, request error code: {2}",
                    StepId,
                    googleData.ErrorCode,
                    googleData.CustomRequestError);
            }
            else if (data is global::Unity.SB2420Texas.iOS.IosConsentData iosData)
            {
                if (iosData.CustomRequestError == global::Unity.SB2420Texas.IosCustomRequestErrorEnum.None &&
                    iosData.IosAgeRangeDeclaration == global::Unity.SB2420Texas.IosAgeRangeDeclarationEnum.None)
                {
                    return;
                }

                logMessage = string.Format(
                    "[{0}] iOS consent data error code: {1}, age range declaration: {2}",
                    StepId,
                    iosData.CustomRequestError,
                    iosData.IosAgeRangeDeclaration);
            }
            else if (data is global::Unity.SB2420Texas.Samsung.SamsungConsentData samsungData)
            {
                if (samsungData.CustomRequestError == global::Unity.SB2420Texas.SamsungCustomRequestErrorEnum.None)
                {
                    return;
                }

                logMessage = string.Format(
                    "[{0}] Samsung consent data error code: {1}",
                    StepId,
                    samsungData.CustomRequestError);
            }
            else
            {
                return;
            }

            global::Assets.Core.Manager.CrashlyticsManager.LogException(
                new global::Assets.Core.Exceptions.FirstCustomException(logMessage, new global::System.Diagnostics.StackTrace().ToString()));
        }

        private string GetErrorMessage(global::Unity.SB2420Texas.IConsentData data)
        {
            if (data is global::Unity.SB2420Texas.Google.GoogleConsentData googleData)
            {
                return string.Format("{0}.{1}", (int)googleData.ErrorCode, (int)googleData.CustomRequestError);
            }

            if (data is global::Unity.SB2420Texas.iOS.IosConsentData iosData)
            {
                return string.Format("{0}.{1}", (int)iosData.CustomRequestError, (int)iosData.IosAgeRangeDeclaration);
            }

            if (data is global::Unity.SB2420Texas.Samsung.SamsungConsentData samsungData)
            {
                return string.Format("{0}", (int)samsungData.CustomRequestError);
            }

            return string.Empty;
        }

        private bool CheckIfShowWarningDialog()
        {
            if (_stateMachine.Model.Success == global::Unity.SB2420Texas.FSM.Sb2420TexasResultEnum.Warning)
            {
                return ((global::Assets.Core.Manager.GameLoader.GameLoadSteps.SB2420.StateMachineContext)_stateMachine.Model.Context).CheckIfShowWarningDialog();
            }

            return false;
        }

        private void ShowDialog(string error)
        {
            global::Assets.Core.Manager.GameLoader.GameLoadSteps.SB2420.ErrorData errorData =
                (global::Assets.Core.Manager.GameLoader.GameLoadSteps.SB2420.ErrorData)_stateMachine.Model.GetErrorData();
            _manager.ModalDialogsManager.ConfirmLawProhibitionDialog.Setup(errorData.Header, errorData.Description, errorData.Button, error);
            _manager.ModalDialogsManager.ConfirmLawProhibitionDialog.Show();
            _manager.ModalDialogsManager.ConfirmLawProhibitionDialog.DialogHidden += OnDialogClose;
        }

        private void OnDialogClose()
        {
            _manager.ModalDialogsManager.ConfirmLawProhibitionDialog.DialogHidden -= OnDialogClose;
            if (_stateMachine.Model.Success == global::Unity.SB2420Texas.FSM.Sb2420TexasResultEnum.Warning)
            {
                CallCompleted();
                return;
            }

            global::Assets.Core.Any.ApplicationQuitCaller.HardQuit();
            CallFailed();
        }
    }
}
