// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.PlacerLocationObjectContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class PlacerLocationObjectContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.IPlacerLocationObjectContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Transform ObjectPlacer;

        // PORTED_RVA: 0x4aefacc
        public global::UnityEngine.Transform Placer => ObjectPlacer;

        // PORTED_RVA: 0x4aefad4
        public PlacerLocationObjectContainer()
        {
        }
    }
}
