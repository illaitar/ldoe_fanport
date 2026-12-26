// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.Behaviours.UpdateServerResourceVersionStackBehaviour
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack.Behaviours
{
    public class UpdateServerResourceVersionStackBehaviour : InventoryStackBehaviourDescription<IInventoryStack>
    {
        private readonly string _resource;
        private HybridServerVersionedResource _hybridServerVersionedResource;

        // PORTED_RVA: 0x5dae904
        public UpdateServerResourceVersionStackBehaviour(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _resource = descrNode.GetString("resource", "");
        }

        // PORTED_RVA: 0x5dae9b8
        protected override void OnInit(IEntity entity, IInventoryStack stack)
        {
            if (entity.Context.Player.Resources.TryGetValue(_resource, out IResource resource) && resource is HybridServerVersionedResource hybridResource)
            {
                _hybridServerVersionedResource = hybridResource;
                stack.Changed += OnStackChanged;
            }
        }

        // PORTED_RVA: 0x5daec10
        protected override void OnUpdate(EntityContext context, IInventoryCell inventoryCell, IInventoryStack stack, double deltaTime)
        {
        }

        // PORTED_RVA: 0x5daec14
        private void OnStackChanged(IInventoryStack stack)
        {
            _hybridServerVersionedResource.UpdateVersion();
        }

        // PORTED_RVA: 0x5daec2c
        protected override void OnDispose(IEntity entity, IInventoryStack stack)
        {
            stack.Changed -= OnStackChanged;
        }
    }
}
