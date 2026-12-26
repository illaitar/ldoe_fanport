// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.PriceObserver.PriceObserver`1
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Price.PriceObserver
{
    public abstract class PriceObserver<T> : IPriceObserver where T : IPrice
    {
        protected Player _player;
        protected T _price;

        // PORTED_RVA: 0x771fa88
        public event PriceObserverHandler Completed;

        // PORTED_RVA: 0x771fbc0
        public event PriceObserverHandler Incompleted;

        // PORTED_RVA: 0x771fcf8
        protected PriceObserver(Player player, T price)
        {
            _player = player;
            _price = price;
        }

        // PORTED_RVA: 0x771fd3c
        public bool Check()
        {
            return _price.Check(_player);
        }

        public abstract void Attach();

        public abstract void Detach();

        // PORTED_RVA: 0x771fdf0
        protected void CallCompleted()
        {
            this.Completed?.Invoke(this);
        }

        // PORTED_RVA: 0x771fe10
        protected void CallIncompleted()
        {
            this.Incompleted?.Invoke(this);
        }
    }
}
