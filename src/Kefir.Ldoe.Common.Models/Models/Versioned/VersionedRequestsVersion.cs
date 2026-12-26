// PORTED_CLASS: Models.Versioned.VersionedRequestsVersion
using Framework.Legacy.Ecs.Entity;
using Models.Model.Long;

namespace Models.Versioned
{
    public class VersionedRequestsVersion : Long
    {
        // PORTED_RVA: 0x8a876f4
        public VersionedRequestsVersion(string id, IEntity entity)
            : base(id, entity)
        {
        }
    }
}
