using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryItemBehaviour
{
    public class AddResourceInventoryItemBehaviour : InventoryItemBehaviour
    {
        private readonly string _resource;
        private readonly int _amount;

        public AddResourceInventoryItemBehaviour(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _resource = descrNode.GetString("resource", "");
            _amount = descrNode.GetInt("amount");
        }

        public override void Use(Player player, LocationModel location, CharacterModel character, IInventories inventories, References references, IInventoryStack stack)
        {
            player.Resources[_resource].SetAmount(player.Resources[_resource].GetAmount() + _amount);
        }
    }
}
