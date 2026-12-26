// PORTED_CLASS: Assets.Core.Game.Battle.Character.Dissolvers.States.InitRenderersDissolverState
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.Dissolvers.States
{
    public sealed class InitRenderersDissolverState : global::Assets.Core.Game.Battle.Character.Dissolvers.States.DissolverState
    {
        private const float StuckReportSeconds = 5f;
        private global::Assets.Core.Game.Battle.Character.Dissolvers.Data.InitRendererDissolverStateData _data;
        private bool _isCompleted;
        private int _firstNotInitedRendererIndex;
        private float _stateStartTime;
        private bool _stuckReported;

        // PORTED_RVA: 0x4bdd8b0
        public InitRenderersDissolverState(global::Assets.Core.Game.Battle.Character.Dissolvers.DissolverStateMachine stateMachine, global::Assets.Core.Game.Battle.Character.Dissolvers.Data.IDissolverStateData data)
            : base(stateMachine)
        {
            _data = (global::Assets.Core.Game.Battle.Character.Dissolvers.Data.InitRendererDissolverStateData)data;
            _isCompleted = false;
            _firstNotInitedRendererIndex = 0;
        }

        // PORTED_RVA: 0x4bde49c
        public override void Start()
        {
            _isCompleted = false;
            _firstNotInitedRendererIndex = 0;
            _stateStartTime = global::UnityEngine.Time.time;
            _stuckReported = false;
        }

        // PORTED_RVA: 0x4bde4c4
        public override void Stop()
        {
            _isCompleted = true;
        }

        // PORTED_RVA: 0x4bde4d0
        private bool RendererIsInited(global::UnityEngine.Renderer renderer)
        {
            if (renderer == null)
            {
                return true;
            }

            global::UnityEngine.Material sharedMaterial = renderer.sharedMaterial;
            if (!global::Assets.Core.Game.Battle.Character.Dissolvers.DissolverConfig.ShaderIsAppropriate(sharedMaterial))
            {
                return true;
            }

            if (sharedMaterial.GetTexture(global::Assets.Core.Game.Battle.Character.Dissolvers.DissolverConfig.MainTexPropertyName) == null)
            {
                return false;
            }

            if (global::Assets.Core.Game.Battle.Character.Dissolvers.DissolverConfig.MaskIsUsed(sharedMaterial))
            {
                return sharedMaterial.GetTexture(global::Assets.Core.Game.Battle.Character.Dissolvers.DissolverConfig.MaskTexPropertyName) != null;
            }

            return true;
        }

        // PORTED_RVA: 0x4bde664
        public override void Update()
        {
            if (_isCompleted)
            {
                return;
            }

            for (int i = _firstNotInitedRendererIndex; i < _data.Renderers.Count; i++)
            {
                if (!RendererIsInited(_data.Renderers[i]))
                {
                    _firstNotInitedRendererIndex = i;
                    ReportStuck();
                    return;
                }
            }

            StateMachine.DissolverProcessData.SetRenderers(_data.Renderers);
            _isCompleted = true;
        }

        // PORTED_RVA: 0x4bde734
        private void ReportStuck()
        {
            if (_stuckReported || global::UnityEngine.Time.time - _stateStartTime < StuckReportSeconds)
            {
                return;
            }

            _stuckReported = true;
            global::UnityEngine.Renderer renderer = _data.Renderers[_firstNotInitedRendererIndex];
            global::UnityEngine.Material sharedMaterial = renderer.sharedMaterial;
            _ = sharedMaterial.GetTexture(global::Assets.Core.Game.Battle.Character.Dissolvers.DissolverConfig.MainTexPropertyName) == null;
        }

        // PORTED_RVA: 0x4bdeba0
        public override bool IsCompleted()
        {
            return _isCompleted;
        }

        // PORTED_RVA: 0x4bdeba8
        public override bool IsBreakable()
        {
            return false;
        }

        // PORTED_RVA: 0x4bdebb0
        public override void Dispose()
        {
            _data = null;
        }
    }
}
