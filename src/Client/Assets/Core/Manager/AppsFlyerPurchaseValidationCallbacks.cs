// PORTED_CLASS: Assets.Core.Manager.AppsFlyerPurchaseValidationCallbacks
using AppsFlyerSDK;
using JetBrains.Annotations;
using UnityEngine;

namespace Assets.Core.Manager
{
    public sealed class AppsFlyerPurchaseValidationCallbacks : MonoBehaviour, IAppsFlyerPurchaseValidation
    {
        // PORTED_RVA: 0x578c164
        [UsedImplicitly]
        public void didReceivePurchaseRevenueValidationInfo(string validationInfo)
        {
            AppsFlyer.AFLog("didReceivePurchaseRevenueValidationInfo", validationInfo);
            AppsFlyer.CallbackStringToDictionary(validationInfo);
        }

        // PORTED_RVA: 0x578c1e0
        [UsedImplicitly]
        public void didReceivePurchaseRevenueError(string error)
        {
            AppsFlyer.AFLog("didReceivePurchaseRevenueError", error);
        }

        // PORTED_RVA: 0x578c250
        public AppsFlyerPurchaseValidationCallbacks()
        {
        }
    }
}
