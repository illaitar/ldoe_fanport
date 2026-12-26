// PORTED_CLASS: Client.Manager.Payments.PaymentsFailureProvider.CheatConditionsProvider
namespace Client.Manager.Payments.PaymentsFailureProvider
{
    // PORTED_RVA: 0x4d8f370
    // PORTED_RVA: 0x4d8f4f0
    // PORTED_RVA: 0x4d8f5d8
    // PORTED_RVA: 0x4d8fbcc
    // PORTED_RVA: 0x4d8fc08
    // PORTED_RVA: 0x4d8fc28
    // PORTED_RVA: 0x4d90038
    // PORTED_RVA: 0x4d900c0
    // PORTED_RVA: 0x4d90460
    // PORTED_RVA: 0x4d904b8
    // PORTED_RVA: 0x4d9052c
    public record CheatConditionsProvider
    {
        // PORTED_RVA: 0x4d8f3d0
        // PORTED_RVA: 0x4d8f3d8
        public bool ShouldFailAtAddPurchaseIntent { get; set; }

        // PORTED_RVA: 0x4d8f3e0
        // PORTED_RVA: 0x4d8f3e8
        public bool ShouldFailAtInitiatePurchase { get; set; }

        // PORTED_RVA: 0x4d8f3f0
        // PORTED_RVA: 0x4d8f3f8
        public bool ShouldFailAtProcessPurchase { get; set; }

        // PORTED_RVA: 0x4d8f400
        // PORTED_RVA: 0x4d8f408
        public bool ShouldFailAtTransactionRequest { get; set; }

        // PORTED_RVA: 0x4d8f410
        // PORTED_RVA: 0x4d8f418
        public bool ShouldFailAtUseAll { get; set; }

        // PORTED_RVA: 0x4d8f420
        // PORTED_RVA: 0x4d8f428
        public bool ShouldBreakConnection { get; set; }

        // PORTED_RVA: 0x4d8f430
        // PORTED_RVA: 0x4d8f438
        public bool ShouldConsiderPurchasesPending { get; set; }

        // PORTED_RVA: 0x4d8f440
        // PORTED_RVA: 0x4d8f448
        public bool ShouldFailAtConsume { get; set; }

        // PORTED_RVA: 0x4d8f450
        // PORTED_RVA: 0x4d8f458
        public bool ShouldReconcileAtConsume { get; set; }

        // PORTED_RVA: 0x4d8f460
        // PORTED_RVA: 0x4d8f468
        public int TransientFailuresCount { get; set; }

        // PORTED_RVA: 0x4d8f470
        // PORTED_RVA: 0x4d8f478
        public bool ForceXiaomiDisconnectOnce { get; set; }

        // PORTED_RVA: 0x4d8f480
        // PORTED_RVA: 0x4d8f488
        public HuaweiCheatStep HuaweiCheatStep { get; set; }

        // PORTED_RVA: 0x4d8f490
        // PORTED_RVA: 0x4d8f498
        public int HuaweiForcedCode { get; set; }

        // PORTED_RVA: 0x4d8f4a0
        // PORTED_RVA: 0x4d8f4a8
        public bool HuaweiCheatOnce { get; set; }

        // PORTED_RVA: 0x4d8f4b0
        // PORTED_RVA: 0x4d8f4b8
        public SamsungOperationMode SamsungOperationMode { get; set; }

        // PORTED_RVA: 0x4d8f4c0
        // PORTED_RVA: 0x4d8f4c8
        public SamsungCheatStep SamsungCheatStep { get; set; }

        // PORTED_RVA: 0x4d8f4d0
        // PORTED_RVA: 0x4d8f4d8
        public bool SamsungCheatOnce { get; set; }

        // PORTED_RVA: 0x4d8f4e0
        // PORTED_RVA: 0x4d8f4e8
        public int SamsungForcedStartPaymentCode { get; set; }
    }
}
