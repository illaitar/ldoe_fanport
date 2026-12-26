// PORTED_CLASS: Assets.Core.Manager.Payments.PurchaseFlowData
using System;
using Assets.Core.Game.Shop.Views.Payment;

namespace Assets.Core.Manager.Payments
{
    public class PurchaseFlowData
    {
        // PORTED_RVA: 0x58087b0
        public string OfferPaymentId { get; }

        // PORTED_RVA: 0x58087b8
        public OfferPaymentDescription OfferPaymentDescription { get; }

        // PORTED_RVA: 0x58087c0
        public Action Complete { get; }

        // PORTED_RVA: 0x58087c8
        public Action<string> Fail { get; }

        // PORTED_RVA: 0x58087d0
        // PORTED_RVA: 0x58087d8
        public PurchaseFlowStateEnum PurchaseFlowState { get; private set; }

        // PORTED_RVA: 0x58087e0
        public PurchaseFlowData(string offerPaymentId, OfferPaymentDescription offerPaymentDescription, Action complete, Action<string> fail)
        {
            OfferPaymentId = offerPaymentId;
            OfferPaymentDescription = offerPaymentDescription;
            Complete = complete;
            Fail = fail;
            PurchaseFlowState = PurchaseFlowStateEnum.Ready;
        }

        // PORTED_RVA: 0x580885c
        public bool IsReadyToStart()
        {
            return PurchaseFlowState == PurchaseFlowStateEnum.Ready;
        }

        // PORTED_RVA: 0x580886c
        public void Start()
        {
            PurchaseFlowState = PurchaseFlowStateEnum.InProcess;
        }

        // PORTED_RVA: 0x5808878
        public override string ToString()
        {
            return string.Format("OfferPaymentId: '{0}', Complete is null: {1}, Fail is null: {2}", OfferPaymentId, Complete == null, Fail == null);
        }
    }
}
