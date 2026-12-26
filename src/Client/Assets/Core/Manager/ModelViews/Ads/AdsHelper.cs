// PORTED_CLASS: Assets.Core.Manager.ModelViews.Ads.AdsHelper
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Entity;
using Models.Resources;
using UnityEngine;

namespace Assets.Core.Manager.ModelViews.Ads
{
    public static class AdsHelper
    {
        private static AdsSettingsDescription _description;

        // PORTED_RVA: 0x5857cec
        public static string GetPlacementFromAdUnit(EntityContext context, string adUnit)
        {
            return GetAdUnit(context, adUnit).Placement;
        }

        // PORTED_RVA: 0x5857e24
        public static IResourceWithMaximum GetImpressionsCountResource(EntityContext context, string adUnit)
        {
            var adUnitDescription = GetAdUnit(context, adUnit);
            return (IResourceWithMaximum)context.SyncModels.UserModel.Resources[adUnitDescription.ImpressionsCountResource];
        }

        // PORTED_RVA: 0x5858014
        public static IRequirement GetSkipAdsRequirement(EntityContext context, string adUnit)
        {
            return GetAdUnit(context, adUnit).SkipAdsRequirement;
        }

        // PORTED_RVA: 0x5858030
        public static bool CheckSkipAdsAvailable(EntityContext context, string adUnit)
        {
            return GetAdUnit(context, adUnit).SkipAdsRequirement.Check(context.Player, context.Arguments);
        }

        // PORTED_RVA: 0x5857d08
        private static AdUnitDescription GetAdUnit(EntityContext context, string adUnit)
        {
            if (_description == null)
            {
                _description = new AdsSettingsDescription(context.References.ContentViews["ads_settings"].ParamsNode);
            }

            return _description.AdUnits.Get<AdUnitDescription>(adUnit);
        }

        // PORTED_RVA: 0x58581b8
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _description = null;
        }
    }
}
