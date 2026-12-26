// PORTED_CLASS: Assets.Core.Manager.Payments.Samsung.SamsungResponseCodeExtensions
using UnityEngine.Purchasing;

namespace Assets.Core.Manager.Payments.Samsung
{
    public static class SamsungResponseCodeExtensions
    {
        // PORTED_RVA: 0x580d984
        public static SamsungResponseCode ToSamsungResponseCode(this int errorCode)
        {
            return (SamsungResponseCode)errorCode;
        }

        // PORTED_RVA: 0x580d988
        public static PurchaseFailureReason ToPurchaseFailureReason(this SamsungResponseCode code)
        {
            switch (code)
            {
                case SamsungResponseCode.PaymentCanceled:
                    return PurchaseFailureReason.UserCancelled;
                case SamsungResponseCode.Initialization:
                case SamsungResponseCode.NeedAppUpgrade:
                case SamsungResponseCode.NotAvailableShop:
                case SamsungResponseCode.NeedSaLogin:
                case SamsungResponseCode.InvalidAccessToken:
                    return PurchaseFailureReason.PurchasingUnavailable;
                case SamsungResponseCode.AlreadyPurchased:
                case SamsungResponseCode.ConfirmInbox:
                    return PurchaseFailureReason.DuplicateTransaction;
                case SamsungResponseCode.ProductDoesNotExist:
                case SamsungResponseCode.ItemGroupDoesNotExist:
                case SamsungResponseCode.NotExistLocalPrice:
                    return PurchaseFailureReason.ProductUnavailable;
                default:
                    return PurchaseFailureReason.Unknown;
            }
        }

        // PORTED_RVA: 0x580da20
        public static ProductFetchFailureReason ToProductFetchFailureReason(this SamsungResponseCode code)
        {
            switch (code)
            {
                case SamsungResponseCode.Initialization:
                case SamsungResponseCode.NeedAppUpgrade:
                case SamsungResponseCode.NetworkNotAvailable:
                case SamsungResponseCode.NotAvailableShop:
                case SamsungResponseCode.NeedSaLogin:
                case SamsungResponseCode.InvalidAccessToken:
                    return ProductFetchFailureReason.ProviderUnavailable;
                default:
                    return ProductFetchFailureReason.ProductsUnavailable;
            }
        }

        // PORTED_RVA: 0x580da50
        public static PurchasesFetchFailureReason ToPurchasesFetchFailureReason(this SamsungResponseCode code)
        {
            switch (code)
            {
                case SamsungResponseCode.Initialization:
                case SamsungResponseCode.NeedAppUpgrade:
                case SamsungResponseCode.NotAvailableShop:
                    return PurchasesFetchFailureReason.PurchasingUnavailable;
                case SamsungResponseCode.NeedSaLogin:
                case SamsungResponseCode.InvalidAccessToken:
                    return PurchasesFetchFailureReason.StoreNotConnected;
                default:
                    return PurchasesFetchFailureReason.Unknown;
            }
        }

        // PORTED_RVA: 0x580da90
        public static bool IsFetchRetryable(this SamsungResponseCode code)
        {
            switch (code)
            {
                case SamsungResponseCode.Common:
                case SamsungResponseCode.WhileRunning:
                case SamsungResponseCode.NetworkNotAvailable:
                case SamsungResponseCode.IoException:
                case SamsungResponseCode.SocketTimeout:
                case SamsungResponseCode.ConnectTimeout:
                case SamsungResponseCode.NeedSaLogin:
                case SamsungResponseCode.InvalidAccessToken:
                    return true;
                default:
                    return false;
            }
        }

        // PORTED_RVA: 0x580daac
        public static Retryability ToRetryability(this SamsungResponseCode code)
        {
            switch (code)
            {
                case SamsungResponseCode.Common:
                case SamsungResponseCode.WhileRunning:
                case SamsungResponseCode.NetworkNotAvailable:
                case SamsungResponseCode.IoException:
                case SamsungResponseCode.SocketTimeout:
                case SamsungResponseCode.ConnectTimeout:
                    return Retryability.Transient;
                case SamsungResponseCode.AlreadyPurchased:
                case SamsungResponseCode.ConfirmInbox:
                    return Retryability.Reconcile;
                default:
                    return Retryability.Terminal;
            }
        }
    }
}
