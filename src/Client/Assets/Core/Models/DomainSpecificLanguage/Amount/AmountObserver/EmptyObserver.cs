// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.EmptyObserver
namespace Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver
{
    public class EmptyObserver : AmountObserver<IAmount>
    {
        // PORTED_RVA: 0x47f0ad0
        public EmptyObserver()
            : base(null, null)
        {
        }

        // PORTED_RVA: 0x47f0b20
        public override void Attach()
        {
        }

        // PORTED_RVA: 0x47f0b24
        public override void Detach()
        {
        }
    }
}
