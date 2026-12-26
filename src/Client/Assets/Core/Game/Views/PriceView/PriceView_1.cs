// PORTED_CLASS: Assets.Core.Game.Views.PriceView.PriceView`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Dialogs.Craft.Containers;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.Users;

namespace Assets.Core.Game.Views.PriceView
{
    public abstract class PriceView<T> : IPriceView where T : IPrice
    {
        protected Player _player;
        protected T _price;
        protected DescriptionResourceCostsContainer _container;

        public abstract int MaxCount { get; }

        // PORTED_RVA: 0x7720450
        protected PriceView(Player player, T price, DescriptionResourceCostsContainer container)
        {
            _player = player;
            _price = price;
            _container = container;
        }

        public abstract void Init();
        public abstract void UpdateWithCount(int count);
        public abstract void Destroy();
    }
}
