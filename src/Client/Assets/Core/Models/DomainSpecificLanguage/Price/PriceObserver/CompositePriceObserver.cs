// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.PriceObserver.CompositePriceObserver
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Price.PriceObserver
{
    public class CompositePriceObserver : PriceObserver<CompositePrice>
    {
        private readonly IList<IPriceObserver> _priceObservers = new List<IPriceObserver>();

        // PORTED_RVA: 0x45145a8
        public CompositePriceObserver(Player player, CompositePrice price)
            : base(player, price)
        {
        }

        // PORTED_RVA: 0x451465c
        public override void Attach()
        {
            foreach (IPrice price in _price.Prices)
            {
                IPriceObserver priceObserver = FactoryManager.Factory.Build<IPriceObserver>(price.Type, _player, price);
                priceObserver.Attach();
                priceObserver.Incompleted += OnIncompleted;
                priceObserver.Completed += OnCompleted;
                _priceObservers.Add(priceObserver);
            }
        }

        // PORTED_RVA: 0x4514e00
        private void OnCompleted(IPriceObserver observer)
        {
            CallCompleted();
        }

        // PORTED_RVA: 0x4514e48
        private void OnIncompleted(IPriceObserver observer)
        {
            CallIncompleted();
        }

        // PORTED_RVA: 0x4514e90
        public override void Detach()
        {
            foreach (IPriceObserver priceObserver in _priceObservers)
            {
                priceObserver.Incompleted -= OnIncompleted;
                priceObserver.Completed -= OnCompleted;
                priceObserver.Detach();
            }
        }
    }
}
