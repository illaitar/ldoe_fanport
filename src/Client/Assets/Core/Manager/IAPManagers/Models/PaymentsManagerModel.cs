// PORTED_CLASS: Assets.Core.Manager.IAPManagers.Models.PaymentsManagerModel
namespace Assets.Core.Manager.IAPManagers.Models
{
    public class PaymentsManagerModel : global::Assets.Core.Models.Users.TempModels.ITempModel
    {
        public const string Id = "PaymentsManagerModel";

        // PORTED_RVA: 0x58644cc
        public global::Assets.Core.Manager.IAPManagers.Models.PaymentSessionModel PaymentSession { get; } = new global::Assets.Core.Manager.IAPManagers.Models.PaymentSessionModel();

        // PORTED_RVA: 0x58644d4
        public void Dispose()
        {
        }

        // PORTED_RVA: 0x58644d8
        public PaymentsManagerModel()
        {
        }
    }
}
