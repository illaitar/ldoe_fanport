using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryItemBehaviour.FuelBehaviors
{
    public class ChangeFuelStorageBehaviour : FuelBehaviour
    {
        public float FuelPerStack { get; }

        public ChangeFuelStorageBehaviour(IDictionary<string, object> descrNode, IInventoryStack stack)
            : base(descrNode, stack)
        {
            FuelPerStack = descrNode.GetFloat("fuel_per_stack");
        }

        protected override void OnUse(IEntity entity, int count, IArguments arguments = null)
        {
            string id = arguments.Get<string>("storage_resource_id");
            IResource resource = entity.Get<IResourceCollection>("resources").Get<IResource>(id);
            resource.AddAmount(FuelPerStack * (float)count);
        }
    }
}
