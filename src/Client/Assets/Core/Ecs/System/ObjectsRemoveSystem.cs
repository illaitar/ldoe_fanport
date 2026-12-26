// PORTED_CLASS: Assets.Core.Ecs.System.ObjectsRemoveSystem
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Ecs.System
{
    public class ObjectsRemoveSystem : RateSystem<LocationObjectModel>
    {
        private readonly LocationModel _location;

        // PORTED_RVA: 0x5b653c8
        public ObjectsRemoveSystem(LocationModel location)
            : base("objects_remove", 1f)
        {
            _location = location;
        }

        // PORTED_RVA: 0x5b6544c
        protected override void Update(LocationObjectModel item, double deltaTime)
        {
            Remove(item);
            if (_location.LocationObjects.TryGetIndex(item, out string index))
            {
                _location.LocationObjects.RemoveItem(index);
            }
        }
    }
}
