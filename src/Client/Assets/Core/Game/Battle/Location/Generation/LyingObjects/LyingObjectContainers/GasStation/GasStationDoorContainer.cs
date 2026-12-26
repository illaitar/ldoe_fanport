// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.GasStation.GasStationDoorContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.GasStation
{
    public class GasStationDoorContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILyingObjectTriggerContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::Assets.Core.Any.Tween.TweenVector3Animation> TweenAnimations;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.ParticleSystem AwakeOnUse;
        [global::UnityEngine.SpaceAttribute]
        public string OpenSound;

        // PORTED_RVA: 0x4b01d68
        public void InitTrigger(bool state)
        {
            if (state)
            {
                OpenAnimation(true);
            }
        }

        // PORTED_RVA: 0x4b01ec0
        public void UpdateTrigger(bool state)
        {
            if (state)
            {
                AwakeOnUse.Play();
                OpenAnimation(false);
                ViewContext.SoundManager.PlaySound(OpenSound);
            }
        }

        // PORTED_RVA: 0x4b01d78
        private void OpenAnimation(bool immediately)
        {
            foreach (global::Assets.Core.Any.Tween.TweenVector3Animation tweenAnimation in TweenAnimations)
            {
                tweenAnimation.Play(immediately);
            }
        }

        // PORTED_RVA: 0x4b02014
        public GasStationDoorContainer()
        {
            OpenSound = "sounds_builder_door_open";
        }
    }
}
