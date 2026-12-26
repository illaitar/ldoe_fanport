// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.FeedbackDoorContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class FeedbackDoorContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SimpleDoorContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.IUseFeedbackContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public string DoorOpenSound;
        private int AnimatorFeedback;
        private int StopAnimatorFeedback;
        protected global::Assets.Core.Manager.Audio.ISoundUnit _soundFeedback;

        // PORTED_RVA: 0x4aeea44
        public void PlayFeedback()
        {
            if (Animator != null)
            {
                Animator.SetTrigger(AnimatorFeedback);
            }
            if (!string.IsNullOrEmpty(DoorOpenSound))
            {
                _soundFeedback = ViewContext.SoundManager.PlaySound(DoorOpenSound);
            }
        }

        // PORTED_RVA: 0x4aeebe4
        public void StopFeedback()
        {
            if (Animator != null)
            {
                Animator.SetTrigger(StopAnimatorFeedback);
            }
            _soundFeedback?.Stop();
            _soundFeedback = null;
        }

        // PORTED_RVA: 0x4aeece4
        public FeedbackDoorContainer()
        {
            DoorOpenSound = "sounds_cellars_hermetic_door_loop";
            AnimatorFeedback = global::UnityEngine.Animator.StringToHash("opening");
            StopAnimatorFeedback = global::UnityEngine.Animator.StringToHash("ActionStop");
        }
    }
}
