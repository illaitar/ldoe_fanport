// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season18.SetAnimatorSpeedContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season18
{
    public class SetAnimatorSpeedContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILyingObjectTriggerContainer
    {
        public global::UnityEngine.Animator[] Animators;
        public float MinValue;
        public float MaxValue;

        // PORTED_RVA: 0x4afa940
        public void InitTrigger(bool state)
        {
            ChangeAnimatorsSpeed(state);
        }

        // PORTED_RVA: 0x4afa9c4
        public void UpdateTrigger(bool state)
        {
            ChangeAnimatorsSpeed(state);
        }

        // PORTED_RVA: 0x4afa944
        private void ChangeAnimatorsSpeed(bool state)
        {
            float speed = state ? MaxValue : MinValue;
            for (int i = 0; i < Animators.Length; i++)
            {
                Animators[i].speed = speed;
            }
        }

        // PORTED_RVA: 0x4afa9c8
        public SetAnimatorSpeedContainer()
        {
        }
    }
}
