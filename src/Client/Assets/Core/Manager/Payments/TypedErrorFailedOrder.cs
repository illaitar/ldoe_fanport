// PORTED_CLASS: Assets.Core.Manager.Payments.TypedErrorFailedOrder
using UnityEngine.Purchasing;

namespace Assets.Core.Manager.Payments
{
    public class TypedErrorFailedOrder : FailedOrder
    {
        // PORTED_RVA: 0x5808b90
        public string ErrorSource { get; }

        // PORTED_RVA: 0x5808b98
        public string ErrorCode { get; }

        // PORTED_RVA: 0x5808ba0
        public Retryability Retryability { get; }

        // PORTED_RVA: 0x5808ba8
        public TypedErrorFailedOrder(ICart cart, PurchaseFailureReason reason, string details, string errorSource, string errorCode, Retryability retryability)
            : base(cart, reason, details)
        {
            ErrorSource = errorSource;
            ErrorCode = errorCode;
            Retryability = retryability;
        }

        // PORTED_RVA: 0x5808c00
        public TypedErrorFailedOrder(Order order, PurchaseFailureReason reason, string details, string errorSource, string errorCode, Retryability retryability)
            : base(order, reason, details)
        {
            ErrorSource = errorSource;
            ErrorCode = errorCode;
            Retryability = retryability;
        }
    }
}
