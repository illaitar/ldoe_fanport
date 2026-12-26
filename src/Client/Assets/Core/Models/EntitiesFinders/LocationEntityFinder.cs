// PORTED_CLASS: Assets.Core.Models.EntitiesFinders.LocationEntityFinder
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.EntitiesFinders
{
    public class LocationEntityFinder : EntitiesFinder
    {
        // PORTED_RVA: 0x5dddbdc
        public static LocationEntityFinder Instance { get; } = new LocationEntityFinder(EmptyRaw.Default);

        // PORTED_RVA: 0x5dddc34
        public LocationEntityFinder(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5dddc38
        public override IEnumerable<IEntity> GetEntities(IEntity entity, IArguments arguments = null)
        {
            yield return entity.Context.Location;
        }
    }
}
