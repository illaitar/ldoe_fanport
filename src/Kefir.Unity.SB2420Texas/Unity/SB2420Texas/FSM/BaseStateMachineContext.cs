// PORTED_CLASS: Unity.SB2420Texas.FSM.BaseStateMachineContext
namespace Unity.SB2420Texas.FSM
{
    public abstract class BaseStateMachineContext
    {
        // PORTED_RVA: 0x8c5d1f8
        public IErrorsManager ErrorsManager { get; }

        // PORTED_RVA: 0x8c5d200
        protected BaseStateMachineContext(IErrorsManager errorsManager)
        {
            ErrorsManager = errorsManager;
        }

        public abstract SB2420PlatformEnum GetPlatform();
        public abstract ISB2420Settings GetSettings();
        public abstract bool CheckIfEnabled(ISB2420Settings settings);
        public abstract void Log(string text);

        // PORTED_RVA: 0x8c5d230
        public IErrorData GetErrorData(IConsentData data, ISB2420Settings settings)
        {
            return ErrorsManager.GetErrorData(data, settings);
        }
    }
}
