// PORTED_CLASS: Assets.Core.Game.Battle.Character.Dissolvers.Data.RunDissolverStateData
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.Dissolvers.Data
{
    public class RunDissolverStateData : global::Assets.Core.Game.Battle.Character.Dissolvers.Data.IDissolverStateData
    {
        // PORTED_RVA: 0x4bded94
        public global::Assets.Core.Game.Battle.Character.Dissolvers.DissolverStateMachine.DissolverStateEnum StateId =>
            global::Assets.Core.Game.Battle.Character.Dissolvers.DissolverStateMachine.DissolverStateEnum.Dissolve;

        // PORTED_RVA: 0x4bded9c
        public float Time { get; }

        // PORTED_RVA: 0x4bdeda4
        public float TransparencyFinishValue { get; }

        // PORTED_RVA: 0x4bdedac
        public bool ResultIsTransparent { get; }

        // PORTED_RVA: 0x4bdcac0
        public RunDissolverStateData(float time, float transparencyFinishValue, bool resultIsTransparent)
        {
            Time = time;
            TransparencyFinishValue = transparencyFinishValue;
            ResultIsTransparent = resultIsTransparent;
        }
    }
}
