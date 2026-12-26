// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.WatchtowerPoliceComputersContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class WatchtowerPoliceComputersContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILyingObjectTriggerContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::Assets.Core.Any.Tween.ScaleAnimation> TerminalProgress;

        // PORTED_RVA: 0x4af228c
        public void InitTrigger(bool state)
        {
            if (state)
            {
                PlayFx(true);
            }
        }

        // PORTED_RVA: 0x4af23e4
        public void UpdateTrigger(bool state)
        {
            if (state)
            {
                PlayFx(false);
            }
        }

        // PORTED_RVA: 0x4af229c
        private void PlayFx(bool immediately)
        {
            foreach (global::Assets.Core.Any.Tween.ScaleAnimation item in TerminalProgress)
            {
                item.Play(immediately);
            }
        }

        // PORTED_RVA: 0x4af23f4
        public WatchtowerPoliceComputersContainer()
        {
        }
    }
}
