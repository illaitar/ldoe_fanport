// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.PriceObserver.FreePriceObserver
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Price.PriceObserver
{
    public class FreePriceObserver : PriceObserver<IPrice>
    {
        // PORTED_RVA: 0x4516090
        public FreePriceObserver(Player player, IPrice price)
            : base(player, price)
        {
        }

        // PORTED_RVA: 0x45160f0
        public override void Attach()
        {
        }

        // PORTED_RVA: 0x45160f4
        public override void Detach()
        {
        }
    }
}
