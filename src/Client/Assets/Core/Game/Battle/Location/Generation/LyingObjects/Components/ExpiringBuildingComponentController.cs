// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.ExpiringBuildingComponentController
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public sealed class ExpiringBuildingComponentController : ObjectComponentControllerBase<ExpiringBuildingComponentDescription, ILocationObject>
    {
        private IFurnitureBuilding _furniture;

        // PORTED_RVA: 0x4b0abd0
        public ExpiringBuildingComponentController(BattleContext context, ILocationObjectContainer container, ILocationObject locationObject, ExpiringBuildingComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
        }

        // PORTED_RVA: 0x4b0abd8
        protected override void OnInit()
        {
            if (_locationObject is IFurnitureBuilding furniture)
            {
                if (_context.LocationModel.BuilderModel.Furnitures.ContainsBuilding(furniture))
                {
                    _furniture = furniture;
                    _context.ManagerModelView.SecondsRate.OnTick += OnTick;
                }
            }
        }

        // PORTED_RVA: 0x4b0adbc
        protected override void OnDispose()
        {
            if (_furniture != null)
            {
                _context.ManagerModelView.SecondsRate.OnTick -= OnTick;
                _furniture = null;
            }
        }

        // PORTED_RVA: 0x4b0ae88
        private void OnTick()
        {
            double expiring = ComponentDescription.ExpiringTs.Generate(_context.Player, _context.StandardArguments);
            if (_context.TsNow.Now < expiring)
            {
                return;
            }
            IFurnitureBuilding furniture = _furniture;
            _context.ManagerModelView.SecondsRate.OnTick -= OnTick;
            _furniture = null;
            Arguments args = Arguments.GetFromPool();
            args.AddEntity("building", furniture);
            args.AddEntity("location", _context.LocationModel);
            _context.LocationModel.BuilderModel.UnsetFurniture(_context.LocationModel, furniture, true, true);
            furniture.FurnitureDescription.RemoveReward.Award(_context.Player, args);
            args.Release();
        }
    }
}
