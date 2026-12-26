// PORTED_CLASS: Assets.Core.Game.Battle.Character.Dissolvers.Dissolver
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.Dissolvers
{
    public class Dissolver : global::Assets.Core.Any.BaseCoreController, global::Client.Models.Common.IUpdated
    {
        private global::Assets.Core.Game.Battle.Character.Dissolvers.DissolverStateMachine _stateMachine;
        private readonly global::UnityEngine.Material _hidingObjectStandingMaterial;
        private readonly global::Assets.Core.Ecs.System.CommonRateSystem<global::Client.Models.Common.IUpdated> _system;
        private global::Assets.Core.Game.Battle.Character.Dissolvers.Data.DissolverProcessData _dissolverProcessData;

        // PORTED_RVA: 0x4bd2e50
        public Dissolver(global::Assets.Core.Any.Addressable.BundleLoader bundleLoader, global::Assets.Core.Ecs.System.CommonRateSystem<global::Client.Models.Common.IUpdated> system)
        {
            _hidingObjectStandingMaterial = bundleLoader.Get<global::UnityEngine.Material>(global::Assets.Core.Game.Battle.Character.Dissolvers.DissolverConfig.MaterialAddressable);
            _system = system;
        }

        // PORTED_RVA: 0x4bdc7c4
        protected override void OnActivate()
        {
            _dissolverProcessData = new global::Assets.Core.Game.Battle.Character.Dissolvers.Data.DissolverProcessData();
            _stateMachine = new global::Assets.Core.Game.Battle.Character.Dissolvers.DissolverStateMachine(_dissolverProcessData, _hidingObjectStandingMaterial);
            _system.Add(this);
        }

        // PORTED_RVA: 0x4bd2ef4
        public void RegisterRenderers(global::System.Collections.Generic.List<global::UnityEngine.Renderer> meshRenderers)
        {
            _stateMachine.ClearAndEnqueue(new global::Assets.Core.Game.Battle.Character.Dissolvers.Intent(
                global::Assets.Core.Game.Battle.Character.Dissolvers.IntentEnum.RegisterRenderer,
                new global::Assets.Core.Game.Battle.Character.Dissolvers.Data.InitRendererDissolverStateData(meshRenderers)));
        }

        // PORTED_RVA: 0x4bd30c0
        public void RegisterDissolveRequest(float time, float transparencyFinishValue, bool resultIsTransparent = true)
        {
            _stateMachine.Enqueue(new global::Assets.Core.Game.Battle.Character.Dissolvers.Intent(
                global::Assets.Core.Game.Battle.Character.Dissolvers.IntentEnum.RunDissolve,
                new global::Assets.Core.Game.Battle.Character.Dissolvers.Data.RunDissolverStateData(time, transparencyFinishValue, resultIsTransparent)));
        }

        // PORTED_RVA: 0x4bdcb10
        public void Update(double deltaTime)
        {
            _stateMachine.Update();
        }

        // PORTED_RVA: 0x4bdcb70
        protected override void OnDeactivate()
        {
            _system.Remove(this);
            _stateMachine?.Dispose();
            _dissolverProcessData.DestroyRenderersData();
        }
    }
}
