// PORTED_CLASS: Assets.Core.Game.Dialogs.Midseasons.CellsControllers.ResourceCellRewardView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;

namespace Assets.Core.Game.Dialogs.Midseasons.CellsControllers
{
    public sealed class ResourceCellRewardView : ResourceCellView
    {
        private SingleRewardInfo _resourceRewardInfo;
        private ResourceViewDescription _resourceView;

        // PORTED_RVA: 0x4fc5ad4
        public ResourceCellRewardView(GameManager manager, CellRewardItemContainer container, SingleRewardInfo resourceRewardInfo) : base(manager, container)
        {
            _resourceRewardInfo = resourceRewardInfo;
            _resourceView = _manager.References.ResourceViewDescriptions[_resourceRewardInfo.Id];
        }

        // PORTED_RVA: 0x4fc5bec
        protected override ResourceViewDescription GetResourceViewDescription()
        {
            return _resourceView;
        }

        // PORTED_RVA: 0x4fc5bf4
        protected override double GetResourceAmount()
        {
            return _resourceRewardInfo.Amount;
        }
    }
}
