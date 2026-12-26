// PORTED_CLASS: Client.Manager.Payments.Test.PaymentsContentView
using Assets.Core.Manager.Payments;
using Extensions;

namespace Client.Manager.Payments.Test
{
    public class PaymentsContentView
    {
        private readonly IContext _context;

        // PORTED_RVA: 0x4d8f150
        // PORTED_RVA: 0x4d8f158
        public int FetchProductsQuantity { get; set; }

        // PORTED_RVA: 0x4d8f160
        public PaymentsContentView(IContext context)
        {
            _context = context;
            InitData();
        }

        // PORTED_RVA: 0x4d8f198
        private void InitData()
        {
            if (!_context.GameManager.References.ContentViews.ContainsKey("iap5"))
            {
                FetchProductsQuantity = 400;
                return;
            }

            FetchProductsQuantity = _context.GameManager.References.ContentViews["iap5"].ParamsNode.GetInt("FetchProductsQuantity", 400);
        }
    }
}
