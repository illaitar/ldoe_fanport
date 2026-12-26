// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.PriceObserver.EntityPriceObserver
using Assets.Core.Factory;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Price.PriceObserver
{
    public class EntityPriceObserver : PriceObserver<EntityPrice>
    {
        private IPriceObserver _priceObserver;

        // PORTED_RVA: 0x45152ec
        public EntityPriceObserver(Player player, EntityPrice price)
            : base(player, price)
        {
        }

        // PORTED_RVA: 0x451534c
        public override void Attach()
        {
            _priceObserver = FactoryManager.Factory.Build<IPriceObserver>(_price.Price.Type, _player, _price.Price);
            _priceObserver.Attach();
            _priceObserver.Incompleted += OnIncompleted;
            _priceObserver.Completed += OnCompleted;
        }

        // PORTED_RVA: 0x45156dc
        private void OnCompleted(IPriceObserver observer)
        {
            CallCompleted();
        }

        // PORTED_RVA: 0x4515724
        private void OnIncompleted(IPriceObserver observer)
        {
            CallIncompleted();
        }

        // PORTED_RVA: 0x451576c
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
