// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.LocationFurnitureAmountObserver
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver
{
    public class LocationFurnitureAmountObserver : AmountObserver<LocationFurnitureAmount>
    {
        private LocationModel _location;

        // PORTED_RVA: 0x47f37a8
        public LocationFurnitureAmountObserver(IEntity entity, LocationFurnitureAmount amount)
            : base(entity, amount)
        {
        }

        // PORTED_RVA: 0x47f3808
        public override void Attach()
        {
            if (_entity.Context.GlobalMap.TryGetLocation(_amount.LocationId, out _location))
            {
                _location.BuilderModel.OnAddFurnitureBuilding += BuilderModelOnOnAddFurniture;
                _location.BuilderModel.OnRemoveFurnitureBuilding += BuilderModelOnOnRemoveFurniture;
            }
        }

        // PORTED_RVA: 0x47f3a54
        private void BuilderModelOnOnRemoveFurniture(IFurnitureBuilding obj)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x47f3a9c
        private void BuilderModelOnOnAddFurniture(IFurnitureBuilding obj)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x47f3ae4
        public override void Detach()
        {
            if (_location != null)
            {
                _location.BuilderModel.OnAddFurnitureBuilding -= BuilderModelOnOnAddFurniture;
                _location.BuilderModel.OnRemoveFurnitureBuilding -= BuilderModelOnOnRemoveFurniture;
            }
        }
    }
}
