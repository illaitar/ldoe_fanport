// PORTED_CLASS: Assets.Core.Game.Dialogs.Midseasons.CellsControllers.SimpleResourceCellView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Manager;
using Assets.Core.Models.Resources;

namespace Assets.Core.Game.Dialogs.Midseasons.CellsControllers
{
    public sealed class SimpleResourceCellView : ResourceCellView
    {
        private IResource _resource;
        private ResourceViewDescription _resourceView;

        // PORTED_RVA: 0x4fc5fe0
        public SimpleResourceCellView(GameManager manager, CellRewardItemContainer container, IResource resource) : base(manager, container)
        {
            _resource = resource;
            _resourceView = _manager.References.ResourceViewDescriptions[_resource.Id];
        }

        // PORTED_RVA: 0x4fc6108
        protected override ResourceViewDescription GetResourceViewDescription()
        {
            return _resourceView;
        }

        // PORTED_RVA: 0x4fc6110
        protected override double GetResourceAmount()
        {
            return _resource.GetAmount();
        }
    }
}
