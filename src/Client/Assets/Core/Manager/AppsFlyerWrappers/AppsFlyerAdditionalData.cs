// PORTED_CLASS: Assets.Core.Manager.AppsFlyerWrappers.AppsFlyerAdditionalData
namespace Assets.Core.Manager.AppsFlyerWrappers
{
    public class AppsFlyerAdditionalData
    {
        // PORTED_RVA: 0x58bf3d4
        // PORTED_RVA: 0x58bf3dc
        public string DevToDevId { get; set; }

        // PORTED_RVA: 0x58bf3e4
        // PORTED_RVA: 0x58bf3ec
        public string UserLevel { get; set; }

        // PORTED_RVA: 0x58bf3f4
        // PORTED_RVA: 0x58bf3fc
        public string AppInstanceId { get; set; }

        // PORTED_RVA: 0x58bf404
        // PORTED_RVA: 0x58bf40c
        public string KefirId { get; set; }

        // PORTED_RVA: 0x58bf414
        // PORTED_RVA: 0x58bf41c
        public string DeepLink { get; set; }

        // PORTED_RVA: 0x58bf424
        public override string ToString()
        {
            return $"DevToDevId: '{DevToDevId}', UserLevel: '{UserLevel}', AppInstanceId: '{AppInstanceId}', KefirId: '{KefirId}', DeepLink: '{DeepLink}'";
        }

        // PORTED_RVA: 0x58bf658
        public AppsFlyerAdditionalData()
        {
        }
    }
}
