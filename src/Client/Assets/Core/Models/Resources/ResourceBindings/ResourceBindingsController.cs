// PORTED_CLASS: Assets.Core.Models.Resources.ResourceBindings.ResourceBindingsController
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.Resources.ResourceBindings
{
    public class ResourceBindingsController : UpdatedBaseCoreController
    {
        private readonly EntityContext _context;
        private readonly List<ResourceBindingItemController> _bindings = new List<ResourceBindingItemController>();

        // PORTED_RVA: 0x5c36cd4
        public ResourceBindingsController(EntityContext context)
        {
            _context = context;
        }

        // PORTED_RVA: 0x5c36d70
        protected override void OnActivate()
        {
            foreach (BindingDescription description in _context.References.ResourceBindings.Bindings.Values)
            {
                ResourceBindingItemController controller = new ResourceBindingItemController(_context, description);
                controller.Activate();
                _bindings.Add(controller);
            }
        }

        // PORTED_RVA: 0x5c36fbc
        protected override void OnDeactivate()
        {
            foreach (ResourceBindingItemController controller in _bindings)
            {
                controller.Deactivate();
            }
            _bindings.Clear();
        }

        // PORTED_RVA: 0x5c3712c
        protected override void OnUpdate(double deltaTime)
        {
            for (int i = 0; i < _bindings.Count; i++)
            {
                _bindings[i].Update(deltaTime);
            }
        }
    }
}
