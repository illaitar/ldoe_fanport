// PORTED_CLASS: Assets.Core.Game.Battle.Character.Dissolvers.Data.InitRendererDissolverStateData
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.Dissolvers.Data
{
    public class InitRendererDissolverStateData : global::Assets.Core.Game.Battle.Character.Dissolvers.Data.IDissolverStateData
    {
        // PORTED_RVA: 0x4bded84
        public global::Assets.Core.Game.Battle.Character.Dissolvers.DissolverStateMachine.DissolverStateEnum StateId =>
            global::Assets.Core.Game.Battle.Character.Dissolvers.DissolverStateMachine.DissolverStateEnum.InitRenderers;

        // PORTED_RVA: 0x4bded8c
        public global::System.Collections.Generic.List<global::UnityEngine.Renderer> Renderers { get; }

        // PORTED_RVA: 0x4bdc9d8
        public InitRendererDissolverStateData(global::System.Collections.Generic.List<global::UnityEngine.Renderer> renderers)
        {
            Renderers = renderers;
        }
    }
}
