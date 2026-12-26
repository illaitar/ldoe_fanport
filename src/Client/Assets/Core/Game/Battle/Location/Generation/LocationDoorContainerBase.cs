// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationDoorContainerBase
namespace Assets.Core.Game.Battle.Location.Generation
{
    public abstract class LocationDoorContainerBase : global::Assets.Core.Game.Battle.Location.Generation.LocationDecorContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::UnityEngine.GameObject> DoorOpenedObjects;
        public global::System.Collections.Generic.List<global::UnityEngine.GameObject> DoorClosedObjects;

        // PORTED_RVA: 0x4ad11e8
        protected LocationDoorContainerBase()
        {
        }
    }
}
