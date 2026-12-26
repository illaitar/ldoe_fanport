// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationConveyorContainer
using Extensions;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public class LocationConveyorContainer : global::Assets.Core.Game.Battle.Location.Generation.LocationChestContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Animator GateAnimator;
        public global::UnityEngine.Transform ChestParent;
        public global::UnityEngine.Renderer BeltRenderer;
        public global::UnityEngine.Transform ChestStartPosition;
        public global::UnityEngine.Transform ChestEndPosition;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.AnimationCurve WorkTimerCurve = new global::UnityEngine.AnimationCurve();
        public float WorkTime;
        public float OpenTime;
        public float CloseTime;
        public float BeltScrollDistance;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.ConveyorChest> _chests = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.ConveyorChest>(3);

        // PORTED_RVA: 0x4acf74c
        public global::Assets.Core.Game.Battle.Location.Generation.ConveyorChest SetChest(global::Assets.Core.Game.Battle.Location.Generation.ConveyorType conveyorType)
        {
            global::Assets.Core.Game.Battle.Location.Generation.ConveyorChest result = null;
            foreach (global::Assets.Core.Game.Battle.Location.Generation.ConveyorChest chest in _chests)
            {
                chest.Root.SetSafeActive(chest.Type == conveyorType);
                if (chest.Type == conveyorType)
                {
                    result = chest;
                }
            }
            return result;
        }

        // PORTED_RVA: 0x4acf8b0
        public LocationConveyorContainer()
        {
        }
    }
}
