// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.InventoryRequirementObserver
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.CommonInventoryRequirement;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class InventoryRequirementObserver : RequirementObserver<InventoryRequirement>
    {
        private readonly IInventories[] _inventories;
        private readonly InventoriesChangedHandler _changedHandler;
        private bool _needToUpdateState;

        // PORTED_RVA: 0x47b276c
        public InventoryRequirementObserver(IEntity entity, InventoryRequirement requirement)
            : base(entity, requirement)
        {
            _inventories = requirement.GetInventories(entity).Select(context => context.Inventories).Where(inventories => inventories != null).ToArray();
            _changedHandler = OnChanged;
        }

        // PORTED_RVA: 0x47b2a04
        protected override void OnAttach()
        {
            foreach (IInventories inventories in _inventories)
            {
                inventories.InventoryChanged += _changedHandler;
            }
        }

        // PORTED_RVA: 0x47b2afc
        private async void OnChanged(IInventories inventories)
        {
            if (_needToUpdateState)
            {
                return;
            }
            _needToUpdateState = true;
            await AsyncExtensions.WaitForFrames(2);
            if (Attached)
            {
                UpdateCompletedState();
            }
            _needToUpdateState = false;
        }

        // PORTED_RVA: 0x47b2ba4
        protected override void OnDetach()
        {
            foreach (IInventories inventories in _inventories)
            {
                inventories.InventoryChanged -= _changedHandler;
            }
        }
    }
}
