// PORTED_CLASS: Assets.Core.Game.Battle.Builder.ToiletDoorController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class ToiletDoorController : global::UnityEngine.MonoBehaviour
    {
        public global::Assets.Core.Any.Tween.TweenVector3Animation TweenAnimation;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.AnimationCurve OpenCurve = new global::UnityEngine.AnimationCurve(new global::UnityEngine.Keyframe[] { new global::UnityEngine.Keyframe(0f, 0f), new global::UnityEngine.Keyframe(1f, 1f) });
        public float OpenDuration = 1f;
        public global::UnityEngine.Vector3 OpenRotation;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.AnimationCurve CloseCurve = new global::UnityEngine.AnimationCurve(new global::UnityEngine.Keyframe[] { new global::UnityEngine.Keyframe(0f, 0f), new global::UnityEngine.Keyframe(1f, 1f) });
        public float CloseDuration = 1f;
        public global::UnityEngine.Vector3 CloseRotation;

        // PORTED_RVA: 0x4c4857c
        public void OnUse()
        {
            TweenAnimation.Curve = Equals(TweenAnimation.Curve, OpenCurve) ? CloseCurve : OpenCurve;
            TweenAnimation.Duration = Equals(TweenAnimation.Duration, OpenDuration) ? CloseDuration : OpenDuration;
            TweenAnimation.To = Equals(TweenAnimation.To, OpenRotation) ? CloseRotation : OpenRotation;
            TweenAnimation.Play(false, null);
        }

        // PORTED_RVA: 0x4c48708
        public ToiletDoorController()
        {
        }
    }
}
