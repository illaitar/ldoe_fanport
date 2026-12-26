using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Client.Models.References;

namespace Assets.Core.Models.InventoryModels.InventoryItemBehaviour
{
    public class NotStrictCompositeInventoryItemBehaviour : CompositeInventoryItemBehaviour
    {
        public NotStrictCompositeInventoryItemBehaviour(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        public override bool Check(IEntity entity, IArguments arguments = null)
        {
            if (!InternalRequirementCheck(entity, arguments))
            {
                return false;
            }
            foreach (IInventoryItemBehaviour behaviour in _behaviours)
            {
                if (behaviour.Check(entity, arguments))
                {
                    return true;
                }
            }
            return false;
        }

        private bool InternalRequirementCheck(IEntity entity, IArguments arguments)
        {
            return _requirement == null || _requirement.Check(entity, arguments);
        }

        public override void Use(Player player, LocationModel location, CharacterModel character, IInventories inventories, References references, IInventoryStack stack)
        {
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddEntity("player", player);
            arguments.AddEntity("location", location);
            arguments.AddEntity("character", character);
            foreach (IInventoryItemBehaviour behaviour in _behaviours)
            {
                if (behaviour.Check(player, arguments))
                {
                    behaviour.Use(player, location, character, inventories, references, stack);
                }
            }
        }
    }
}
