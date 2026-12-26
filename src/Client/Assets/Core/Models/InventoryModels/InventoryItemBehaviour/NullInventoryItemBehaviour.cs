using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Client.Models.References;

namespace Assets.Core.Models.InventoryModels.InventoryItemBehaviour
{
    public class NullInventoryItemBehaviour : InventoryItemBehaviour
    {
        public NullInventoryItemBehaviour(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        public override void Use(Player player, LocationModel location, CharacterModel character, IInventories inventories, References references, IInventoryStack stack)
        {
        }
    }
}
