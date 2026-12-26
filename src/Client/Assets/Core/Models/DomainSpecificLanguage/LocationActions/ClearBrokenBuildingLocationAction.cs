// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ClearBrokenBuildingLocationAction
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public sealed class ClearBrokenBuildingLocationAction : LocationActionBase<ClearBrokenBuildingLocationActionDescription>
    {
        private readonly BattleContext _context;

        // PORTED_RVA: 0x453fb0c
        public ClearBrokenBuildingLocationAction(ClearBrokenBuildingLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
        }

        // PORTED_RVA: 0x453fb94
        protected override void OnInit()
        {
            IBuilderModel builder = _context.LocationModel.BuilderModel;
            RemoveCollection(
                Description.IsRemoveFurniture,
                builder.Furnitures,
                furniture => furniture.IsBroken || builder.CheckRemoveFurniture(_context.Player, _context.LocationModel, furniture.X, furniture.Y) == ECheckBuilding.ERROR_BROKEN,
                furniture => builder.RemoveFurniture(_context.Player, _context.LocationModel, furniture.X, furniture.Y, true));
            RemoveCollection(
                Description.IsRemoveWalls,
                builder.Walls,
                wall => wall.IsBroken && builder.CheckRemoveWall(_context.Player, wall.X, wall.Y) == ECheckBuilding.OK,
                wall => builder.RemoveWall(wall, true));
            RemoveCollection(
                Description.IsRemoveFoundaments,
                builder.Foundations,
                foundament => foundament.IsBroken && builder.CheckRemoveFoundation(_context.Player, foundament.X, foundament.Y) == ECheckBuilding.OK,
                foundament => builder.RemoveFoundation(foundament, true));
        }

        // PORTED_RVA: 0x65cea10
        private void RemoveCollection<T>(bool isRemove, IEnumerable<T> collection, Predicate<T> checkRemove, Action<T> removeAction)
        {
            if (!isRemove)
            {
                return;
            }

            foreach (T item in collection.Where(item => checkRemove(item)).ToList())
            {
                removeAction(item);
            }
        }

        // PORTED_RVA: 0x453ffd4
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x453ffd8
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x453ffdc
        protected override void Disposed()
        {
        }
    }
}
