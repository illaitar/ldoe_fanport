// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.PriceObserver.StaticResourcePriceObserver
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Price.PriceObserver
{
    public class StaticResourcePriceObserver : PriceObserver<ResourcePrice>
    {
        // PORTED_RVA: 0x4516470
        public StaticResourcePriceObserver(Player player, ResourcePrice price)
            : base(player, price)
        {
        }

        // PORTED_RVA: 0x45164d0
        public override void Attach()
        {
            _price.GetResource(_player).AmountChanged += OnResourceChanged;
        }

        // PORTED_RVA: 0x45165d0
        private void OnResourceChanged(IResource resource, double oldValue, double newValue)
        {
            double num = _price.GetAmountValue(_player);
            if (oldValue < num && newValue >= num)
            {
                CallCompleted();
            }
            else if (newValue < num && oldValue >= num)
            {
                CallIncompleted();
            }
        }

        // PORTED_RVA: 0x45166a4
        public override void Detach()
        {
            _price.GetResource(_player).AmountChanged -= OnResourceChanged;
        }
    }
}
