// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationDragBoxChestContainer
namespace Assets.Core.Game.Battle.Location.Generation
{
    public class LocationDragBoxChestContainer : global::Assets.Core.Game.Battle.Location.Generation.LocationChestContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Animation OpenAnimation;
        public global::Assets.Core.Any.Tween.TweenAnimation OpenTweenAnimation;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Transform BoxSlot;

        // PORTED_RVA: 0x4ad1fa8
        public LocationDragBoxChestContainer()
        {
        }
    }
}
