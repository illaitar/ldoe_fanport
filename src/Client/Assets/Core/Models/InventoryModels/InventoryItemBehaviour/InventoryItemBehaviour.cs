using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryItemBehaviour
{
    public abstract class InventoryItemBehaviour : IInventoryItemBehaviour
    {
        protected readonly IRequirement _requirement;

        protected InventoryItemBehaviour(IDictionary<string, object> descrNode)
        {
            if (descrNode == null)
            {
                return;
            }
            IDictionary<string, object> reqNode = descrNode.TryGetNode("requirement");
            if (reqNode != null && reqNode.Count > 0)
            {
                _requirement = FactoryManager.Factory.Build<IRequirement>(
                    reqNode.GetString("type", ""),
                    new object[] { reqNode });
            }
        }

        public virtual bool Check(IEntity entity, IArguments arguments = null)
        {
            return _requirement == null || _requirement.Check(entity, arguments);
        }

        public abstract void Use(Player player, LocationModel location, CharacterModel character, IInventories inventories, References references, IInventoryStack stack);
    }
}
