using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryItemBehaviour
{
    public class DecreaseDurabilityInventoryItemBehaviour : InventoryItemBehaviour
    {
        private readonly int _durability;

        public DecreaseDurabilityInventoryItemBehaviour(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _durability = descrNode.GetInt("durability");
        }

        public override void Use(Player player, LocationModel location, CharacterModel character, IInventories inventories, References references, IInventoryStack stack)
        {
            if (!stack.IsEmpty() && stack is IDurabilityInventoryStack durabilityStack)
            {
                durabilityStack.ChangeDurability(-_durability);
                if (durabilityStack.Durability == 0 && durabilityStack.DurabilityStackDescription.Brokeable)
                {
                    inventories.RemoveStack(durabilityStack);
                }
            }
        }
    }
}
