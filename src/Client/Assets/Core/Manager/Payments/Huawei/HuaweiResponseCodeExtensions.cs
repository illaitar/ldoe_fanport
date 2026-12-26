// PORTED_CLASS: Assets.Core.Manager.Payments.Huawei.HuaweiResponseCodeExtensions
using UnityEngine.Purchasing;

namespace Assets.Core.Manager.Payments.Huawei
{
    public static class HuaweiResponseCodeExtensions
    {
        // PORTED_RVA: 0x5818fb0
        public static HuaweiResponseCode ToHuaweiResponseCode(this int returnCode)
        {
            return (HuaweiResponseCode)returnCode;
        }

        // PORTED_RVA: 0x5818fb4
        public static PurchaseFailureReason ToPurchaseFailureReason(this HuaweiResponseCode code)
        {
            switch (code)
            {
                case HuaweiResponseCode.Cancelled:
                    return PurchaseFailureReason.UserCancelled;
                case HuaweiResponseCode.ParamError:
                case HuaweiResponseCode.IapNotActivated:
                case HuaweiResponseCode.HwIdNotLogin:
                case HuaweiResponseCode.AccountAreaNotSupported:
                    return PurchaseFailureReason.PurchasingUnavailable;
                case HuaweiResponseCode.ProductInvalid:
                case HuaweiResponseCode.PmsTypeNotMatch:
                case HuaweiResponseCode.ProductCountryNotSupported:
                    return PurchaseFailureReason.ProductUnavailable;
                case HuaweiResponseCode.ProductOwned:
                case HuaweiResponseCode.Pending:
                    return PurchaseFailureReason.ExistingPurchasePending;
                default:
                    return PurchaseFailureReason.Unknown;
            }
        }

        // PORTED_RVA: 0x5819070
        public static ProductFetchFailureReason ToProductFetchFailureReason(this HuaweiResponseCode code)
        {
            switch (code)
            {
                case HuaweiResponseCode.IapNotActivated:
                case HuaweiResponseCode.HwIdNotLogin:
                case HuaweiResponseCode.AccountAreaNotSupported:
                    return ProductFetchFailureReason.ProviderUnavailable;
                default:
                    return ProductFetchFailureReason.ProductsUnavailable;
            }
        }

        // PORTED_RVA: 0x5819098
        public static bool IsFetchRetryable(this HuaweiResponseCode code)
        {
            switch (code)
            {
                case HuaweiResponseCode.CallsFrequent:
                case HuaweiResponseCode.NetError:
                case HuaweiResponseCode.HwIdNotLogin:
                case HuaweiResponseCode.AccountAreaNotSupported:
                    return true;
                default:
                    return false;
            }
        }

        // PORTED_RVA: 0x58190c4
        public static PurchasesFetchFailureReason ToPurchasesFetchFailureReason(this HuaweiResponseCode code)
        {
            switch (code)
            {
                case HuaweiResponseCode.IapNotActivated:
                case HuaweiResponseCode.AccountAreaNotSupported:
                    return PurchasesFetchFailureReason.PurchasingUnavailable;
                case HuaweiResponseCode.HwIdNotLogin:
                    return PurchasesFetchFailureReason.StoreNotConnected;
                default:
                    return PurchasesFetchFailureReason.Unknown;
            }
        }

        // PORTED_RVA: 0x5819100
        public static bool IsConnectRetryable(this HuaweiResponseCode code)
        {
            return code != HuaweiResponseCode.ParamError && code != HuaweiResponseCode.IapNotActivated;
        }

        // PORTED_RVA: 0x5819114
        public static Retryability ToRetryability(this HuaweiResponseCode code)
        {
            switch (code)
            {
                case HuaweiResponseCode.Failed:
                case HuaweiResponseCode.DefaultCode:
                case HuaweiResponseCode.ProductOwned:
                case HuaweiResponseCode.ProductNotOwned:
                case HuaweiResponseCode.ProductConsumed:
                    return Retryability.Reconcile;
                case HuaweiResponseCode.CallsFrequent:
                case HuaweiResponseCode.NetError:
                case HuaweiResponseCode.AccountAreaNotSupported:
                    return Retryability.Transient;
                default:
                    return Retryability.Terminal;
            }
        }
    }
}
