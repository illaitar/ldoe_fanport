// PORTED_CLASS: Assets.Core.Game.Battle.Location.MovingObjects.ArrowContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Location.MovingObjects
{
    public class ArrowContainer : global::UnityEngine.MonoBehaviour
    {
        public global::UnityEngine.Transform Transform;
        public global::UnityEngine.Transform CollisionDetector;
        public global::UnityEngine.GameObject Object;
        public global::Assets.Core.Any.FollowObject FollowObject;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Quaternion BasePalmRotation;
        public global::UnityEngine.Vector3 TakeRotation;
        public global::UnityEngine.Vector3 TakeOffset;

        // PORTED_RVA: 0x4ac5fa8
        public ArrowContainer()
        {
        }
    }
}
