// PORTED_CLASS: Assets.Core.Manager.IAPManagers.Models.PaymentSessionModel
namespace Assets.Core.Manager.IAPManagers.Models
{
    public class PaymentSessionModel
    {
        private enum SessionStageEnum
        {
            None = 0,
            InProcess = 1,
            Finished = 2,
        }

        private global::Assets.Core.Manager.IAPManagers.Models.PaymentSessionModel.SessionStageEnum _sessionStage;
        public global::Assets.Core.Manager.IAPManagers.Models.IPaymentSessionData Data;

        // PORTED_RVA: 0x5863870
        public void RegisterSession(global::Assets.Core.Manager.IAPManagers.Models.IPaymentSessionData data)
        {
            Data = data;
            _sessionStage = global::Assets.Core.Manager.IAPManagers.Models.PaymentSessionModel.SessionStageEnum.InProcess;
        }

        // PORTED_RVA: 0x5861420
        public global::System.ValueTuple<string, string> GetDescriptionIdAndName()
        {
            return Data.GetDescriptionIdAndName();
        }

        // PORTED_RVA: 0x5863894
        public void Finish()
        {
            _sessionStage = global::Assets.Core.Manager.IAPManagers.Models.PaymentSessionModel.SessionStageEnum.Finished;
        }

        // PORTED_RVA: 0x58638a0
        public void Dispose()
        {
            Data = null;
            _sessionStage = global::Assets.Core.Manager.IAPManagers.Models.PaymentSessionModel.SessionStageEnum.None;
        }

        // PORTED_RVA: 0x58638b0
        public PaymentSessionModel()
        {
        }
    }
}
