// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.PaymentResult
namespace Assets.Core.Models.DomainSpecificLanguage.Price
{
    public readonly struct PaymentResult
    {
        // PORTED_RVA: 0x450ba60
        public static PaymentResult EmptyResultInstance { get; }

        // PORTED_RVA: 0x450bab8
        public bool Success { get; }

        // PORTED_RVA: 0x450bac0
        public PaymentSource Source { get; }

        // PORTED_RVA: 0x450bac8
        static PaymentResult()
        {
            EmptyResultInstance = new PaymentResult(true);
        }

        // PORTED_RVA: 0x45057a4
        public PaymentResult(bool success, PaymentSource source = PaymentSource.None)
        {
            Success = success;
            Source = source;
        }
    }
}
