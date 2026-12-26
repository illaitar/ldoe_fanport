// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.PriceObserver.InventoryStacksPriceObserver
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Price.PriceObserver
{
    public class InventoryStacksPriceObserver : PriceObserver<InventoryStacksPrice>
    {
        private bool _state;

        // PORTED_RVA: 0x4516138
        public InventoryStacksPriceObserver(Player player, InventoryStacksPrice price)
            : base(player, price)
        {
        }

        // PORTED_RVA: 0x4516198
        public override void Attach()
        {
            _state = _price.Check(_player);
            _player.Character.Inventories.InventoryChanged += OnInventoriesChanged;
        }

        // PORTED_RVA: 0x45162bc
        private void OnInventoriesChanged(IInventories inventories)
        {
            bool flag = _price.Check(_player);
            if (_state != flag)
            {
                _state = flag;
                if (flag)
                {
                    CallCompleted();
                }
                else
                {
                    CallIncompleted();
                }
            }
        }

        // PORTED_RVA: 0x4516374
        public override void Detach()
        {
            _player.Character.Inventories.InventoryChanged -= OnInventoriesChanged;
        }
    }
}
