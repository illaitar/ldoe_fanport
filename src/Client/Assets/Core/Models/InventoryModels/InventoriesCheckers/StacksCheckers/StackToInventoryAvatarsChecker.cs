using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.Inventory;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoriesCheckers.StacksCheckers
{
    public class StackToInventoryAvatarsChecker : TypedDescription, IInventoryStacksChecker, IDescription, IIdentified
    {
        private readonly HashSet<string> _avatars;

        public StackToInventoryAvatarsChecker(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _avatars = descrNode.GetHashSetString("avatars");
        }

        public bool Check(IInventory inventory)
        {
            if (inventory.Entity is CharacterModel characterModel)
            {
                return _avatars.Contains(characterModel.AvatarDescription.Id);
            }
            return false;
        }
    }
}
