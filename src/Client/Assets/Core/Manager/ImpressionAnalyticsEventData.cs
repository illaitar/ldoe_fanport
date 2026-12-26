// PORTED_CLASS: Assets.Core.Manager.ImpressionAnalyticsEventData
using AppsFlyerSDK;

namespace Assets.Core.Manager
{
    // PORTED_RVA: 0x578401c
    // PORTED_RVA: 0x57840dc
    // PORTED_RVA: 0x57841c4
    // PORTED_RVA: 0x57843ac
    // PORTED_RVA: 0x57843e8
    // PORTED_RVA: 0x5784408
    // PORTED_RVA: 0x57845c4
    // PORTED_RVA: 0x578464c
    // PORTED_RVA: 0x5784814
    // PORTED_RVA: 0x578486c
    public record ImpressionAnalyticsEventData
    {
        // PORTED_RVA: 0x578407c
        // PORTED_RVA: 0x5784084
        public string AdUnit { get; set; }

        // PORTED_RVA: 0x578408c
        // PORTED_RVA: 0x5784094
        public string AdNetwork { get; set; }

        // PORTED_RVA: 0x578409c
        // PORTED_RVA: 0x57840a4
        public MediationNetwork NetworkType { get; set; }

        // PORTED_RVA: 0x57840ac
        // PORTED_RVA: 0x57840b4
        public string Placement { get; set; }

        // PORTED_RVA: 0x57840bc
        // PORTED_RVA: 0x57840c4
        public double Revenue { get; set; }

        // PORTED_RVA: 0x57840cc
        // PORTED_RVA: 0x57840d4
        public string RevenueCurrency { get; set; }

        // PORTED_RVA: 0x5783f98
        public ImpressionAnalyticsEventData(
            string AdUnit,
            string AdNetwork,
            MediationNetwork NetworkType,
            string Placement,
            double Revenue,
            string RevenueCurrency)
        {
            this.AdUnit = AdUnit;
            this.AdNetwork = AdNetwork;
            this.NetworkType = NetworkType;
            this.Placement = Placement;
            this.Revenue = Revenue;
            this.RevenueCurrency = RevenueCurrency;
        }

        // PORTED_RVA: 0x57848e0
        public void Deconstruct(
            out string AdUnit,
            out string AdNetwork,
            out MediationNetwork NetworkType,
            out string Placement,
            out double Revenue,
            out string RevenueCurrency)
        {
            AdUnit = this.AdUnit;
            AdNetwork = this.AdNetwork;
            NetworkType = this.NetworkType;
            Placement = this.Placement;
            Revenue = this.Revenue;
            RevenueCurrency = this.RevenueCurrency;
        }
    }
}
