// PORTED_CLASS: Assets.Core.Game.Dialogs.DeliveryContracts.DeliveryContractProgress
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.DeliveryContracts
{
    public class DeliveryContractProgress : global::Assets.Core.Game.ControllerBase
    {
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Any.Tween.CounterAnimation ProgressAnimation;
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::Assets.Core.Game.UI.State.StateGraphicColor> Progress;

        // PORTED_RVA: 0x51fcce8
        public void SetProgress(int progress, bool immediately)
        {
            for (int i = 0; i < Progress.Count; i++)
            {
                Progress[i].State = i < progress ? 1 : 0;
            }
            ProgressAnimation.From = ProgressAnimation.CurrentValue;
            ProgressAnimation.To = (float)progress * 100f / (float)Progress.Count;
            ProgressAnimation.Play(immediately);
        }

        // PORTED_RVA: 0x51fcdc8
        public override void Dispose()
        {
            ProgressAnimation.Stop();
        }

        // PORTED_RVA: 0x51fcde0
        public DeliveryContractProgress() { }
    }
}
