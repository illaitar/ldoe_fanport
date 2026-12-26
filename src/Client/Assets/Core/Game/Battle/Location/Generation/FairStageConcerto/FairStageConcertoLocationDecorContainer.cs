// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.FairStageConcertoLocationDecorContainer
namespace Assets.Core.Game.Battle.Location.Generation.FairStageConcerto
{
    public class FairStageConcertoLocationDecorContainer : global::Assets.Core.Game.Battle.Location.Generation.LocationDecorContainer
    {
        public global::UnityEngine.GameObject MusiciansContainer;
        public float UpdateDuration = 0.1f;
        public float StartCameraAnimationDistance = 7f;
        public float CameraAnimationTimeDuration = 2f;
        public float MinimumCameraDistance = 20f;
        public float CameraHeightAddition = 10f;
        public float CameraFollowSpeedModifier = 1.3f;
        public float CameraUnFollowSpeedModifier = 5f;
        public float CameraBlend = 0.5f;
        public float ResetCameraTime = 2f;
        public global::UnityEngine.AnimationCurve CameraAnimation;
        public global::UnityEngine.AnimationCurve CameraOutAnimation;
        public global::UnityEngine.Transform SoundSourcePlace;
        public global::UnityEngine.AnimationCurve PitchCurve;
        public global::MusiciansController Musicians;
        public global::UnityEngine.Transform GuitarPlayer;
        public global::UnityEngine.Transform BassGuitarPlayer;
        public global::UnityEngine.Transform DrumPlayer;

        // PORTED_RVA: 0x4b6b700
        public FairStageConcertoLocationDecorContainer()
        {
        }
    }
}
