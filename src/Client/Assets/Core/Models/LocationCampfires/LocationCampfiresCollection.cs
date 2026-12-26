// PORTED_CLASS: Assets.Core.Models.LocationCampfires.LocationCampfiresCollection
using System.Collections.Generic;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.TsNow;
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Either;
using Models.Unit;

namespace Assets.Core.Models.LocationCampfires
{
    public class LocationCampfiresCollection : IndexedCollection<LocationCampfire, LocationCampfireContext>
    {
        // PORTED_RVA: 0x5cec898
        public LocationCampfiresCollection(LocationModel locationModel, ITsNow tsNow, LocationCampfireContext context, IDictionary<string, object> initNode)
            : base(locationModel, tsNow, context, initNode)
        {
        }

        // PORTED_RVA: 0x5cec910
        protected override IEither<Unit, LocationCampfire> BuildItem(string uid, string descriptionId, IDictionary<string, object> rawData)
        {
            if (!_context.Descriptions.TryGetValue(descriptionId, out LocationCampfireDescription description))
            {
                return new Left<Unit, LocationCampfire>(Unit.unit);
            }
            return new Right<Unit, LocationCampfire>(new LocationCampfire(descriptionId, _context.Context, description, rawData, _tsNow));
        }

        // PORTED_RVA: 0x5ceca78
        protected override string GetItemId(LocationCampfire item)
        {
            return item.Id;
        }

        // PORTED_RVA: 0x5ceca8c
        protected override void OnItemAdded(LocationCampfire item)
        {
        }

        // PORTED_RVA: 0x5ceca90
        protected override void OnItemRemoved(LocationCampfire item)
        {
        }

        // PORTED_RVA: 0x5ceca94
        protected override string GetDescriptionId(LocationCampfire item)
        {
            return item.Description.Id;
        }
    }
}
