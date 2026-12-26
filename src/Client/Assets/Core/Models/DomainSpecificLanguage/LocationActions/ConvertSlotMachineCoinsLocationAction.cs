// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ConvertSlotMachineCoinsLocationAction
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Resources;
using Assets.Core.Models.StackToResourceConverters;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ConvertSlotMachineCoinsLocationAction : LocationActionBase<ConvertSlotMachineCoinsLocationActionDescription>
    {
        private readonly CharacterModel _character;
        private readonly BattleContext _context;

        public int CoinsDifference
        {
            // PORTED_RVA: 0x4542a3c
            get;
            // PORTED_RVA: 0x4542a44
            private set;
        }

        // PORTED_RVA: 0x4542a4c
        public ConvertSlotMachineCoinsLocationAction(ConvertSlotMachineCoinsLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _character = (CharacterModel)owner;
        }

        // PORTED_RVA: 0x4542b24
        protected override void OnInit()
        {
            IResource resource = _context.Player.Resources.Get<IResource>(Description.CoinsResource);
            double startAmount = resource.GetAmount();
            foreach (IInventory inventory in _character.Inventories.InventoryParts)
            {
                foreach (IInventoryCell cell in inventory.Cells)
                {
                    if (cell.Stack != null && cell.Stack.Id == "slot_machine_coin")
                    {
                        IStackToResourceExchange exchange = _context.References.StackToResourceExchanges["slot_coins_exchagne"][cell.Stack.Id];
                        exchange.Make(_context.Player, cell);
                    }
                }
            }
            CoinsDifference = (int)(resource.GetAmount() - startAmount);
        }

        // PORTED_RVA: 0x4543400
        protected override void OnStart()
        {
            Complete();
        }

        // PORTED_RVA: 0x4543448
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x454344c
        protected override void Disposed()
        {
        }
    }
}
