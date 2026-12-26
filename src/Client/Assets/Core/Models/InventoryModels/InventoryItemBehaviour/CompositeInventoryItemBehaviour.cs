using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryItemBehaviour
{
    public class CompositeInventoryItemBehaviour : InventoryItemBehaviour
    {
        protected readonly IList<IInventoryItemBehaviour> _behaviours;

        public CompositeInventoryItemBehaviour(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _behaviours = new List<IInventoryItemBehaviour>();
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("behaviours"))
            {
                IInventoryItemBehaviour item = FactoryManager.Factory.Build<IInventoryItemBehaviour>(
                    node.GetString("type", ""),
                    new object[] { node });
                _behaviours.Add(item);
            }
        }

        public override bool Check(IEntity entity, IArguments arguments = null)
        {
            foreach (IInventoryItemBehaviour behaviour in _behaviours)
            {
                if (!behaviour.Check(entity, arguments))
                {
                    return false;
                }
            }
            return base.Check(entity, arguments);
        }

        public override void Use(Player player, LocationModel location, CharacterModel character, IInventories inventories, References references, IInventoryStack stack)
        {
            foreach (IInventoryItemBehaviour behaviour in _behaviours)
            {
                behaviour.Use(player, location, character, inventories, references, stack);
            }
        }
    }
}
