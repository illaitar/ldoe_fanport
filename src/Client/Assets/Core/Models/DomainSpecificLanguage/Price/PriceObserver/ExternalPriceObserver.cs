// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.PriceObserver.ExternalPriceObserver
using Assets.Core.Factory;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Price.PriceObserver
{
    public class ExternalPriceObserver : PriceObserver<ExternalPrice>
    {
        private IPriceObserver _priceObserver;

        // PORTED_RVA: 0x4515970
        public ExternalPriceObserver(Player player, ExternalPrice price)
            : base(player, price)
        {
        }

        // PORTED_RVA: 0x45159d0
        public override void Attach()
        {
            IPrice price = _player.References.Prices[_price.PriceId].Price;
            _priceObserver = FactoryManager.Factory.Build<IPriceObserver>(price.Type, _player, price);
            _priceObserver.Attach();
            _priceObserver.Incompleted += OnIncompleted;
            _priceObserver.Completed += OnCompleted;
        }

        // PORTED_RVA: 0x4515dfc
        private void OnCompleted(IPriceObserver observer)
        {
            CallCompleted();
        }

        // PORTED_RVA: 0x4515e44
        private void OnIncompleted(IPriceObserver observer)
        {
            CallIncompleted();
        }

        // PORTED_RVA: 0x4515e8c
        public override void Detach()
        {
            if (_priceObserver != null)
            {
                _priceObserver.Incompleted -= OnIncompleted;
                _priceObserver.Completed -= OnCompleted;
                _priceObserver.Detach();
            }
        }
    }
}
