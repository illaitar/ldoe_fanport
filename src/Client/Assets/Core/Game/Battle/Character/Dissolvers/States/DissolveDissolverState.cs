// PORTED_CLASS: Assets.Core.Game.Battle.Character.Dissolvers.States.DissolveDissolverState
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.Dissolvers.States
{
    public sealed class DissolveDissolverState : global::Assets.Core.Game.Battle.Character.Dissolvers.States.DissolverState
    {
        private readonly global::Assets.Core.Game.Battle.Character.Dissolvers.Data.RunDissolverStateData _data;
        private float _processTime;
        private float _processTimeTemp;
        private bool _instant;
        private float _transparencyStartValue;
        private bool _isCompleted;

        // PORTED_RVA: 0x4bdd998
        public DissolveDissolverState(global::Assets.Core.Game.Battle.Character.Dissolvers.DissolverStateMachine stateMachine, global::Assets.Core.Game.Battle.Character.Dissolvers.Data.IDissolverStateData data)
            : base(stateMachine)
        {
            _data = (global::Assets.Core.Game.Battle.Character.Dissolvers.Data.RunDissolverStateData)data;
        }

        // PORTED_RVA: 0x4bddb00
        public override void Start()
        {
            foreach (global::Assets.Core.Game.Battle.Character.Dissolvers.Data.DissolverProcessData.RendererData data in StateMachine.DissolverProcessData.Renderers)
            {
                global::UnityEngine.Renderer renderer = data.Renderer;
                if (renderer == null)
                {
                    continue;
                }

                renderer.enabled = true;
                if (data.DissolveMaterialInstance == null)
                {
                    data.DissolveMaterialInstance = new global::UnityEngine.Material(StateMachine.HidingObjectStandingMaterial);
                }

                renderer.sharedMaterial = data.DissolveMaterialInstance;
                UpdateSharedKeywords(data);
            }

            _processTime = _data.Time;
            _processTimeTemp = _data.Time;
            _instant = _data.Time < global::UnityEngine.Mathf.Epsilon;
            _transparencyStartValue = StateMachine.DissolverProcessData.CurrentTransparencyValue;
            _isCompleted = false;
        }

        // PORTED_RVA: 0x4bddefc
        public override void Stop()
        {
        }

        // PORTED_RVA: 0x4bddf00
        public override void Update()
        {
            ManageVisibility();
        }

        // PORTED_RVA: 0x4bde460
        public override bool IsCompleted()
        {
            return _isCompleted;
        }

        // PORTED_RVA: 0x4bde468
        public override bool IsBreakable()
        {
            return true;
        }

        // PORTED_RVA: 0x4bddf04
        private void ManageVisibility()
        {
            if (_isCompleted)
            {
                return;
            }

            if (_processTimeTemp >= 0f)
            {
                _processTimeTemp -= global::UnityEngine.Time.deltaTime;
                float t = _instant ? 1f : 1f - _processTimeTemp / _processTime;
                float alpha = global::UnityEngine.Mathf.Clamp01(global::UnityEngine.Mathf.Lerp(_transparencyStartValue, _data.TransparencyFinishValue, t));
                foreach (global::Assets.Core.Game.Battle.Character.Dissolvers.Data.DissolverProcessData.RendererData data in StateMachine.DissolverProcessData.Renderers)
                {
                    global::UnityEngine.Renderer renderer = data.Renderer;
                    if (renderer == null)
                    {
                        continue;
                    }

                    global::UnityEngine.MaterialPropertyBlock block = data.MaterialPropertyBlock;
                    renderer.GetPropertyBlock(block);
                    block.SetColor(global::Assets.Core.Game.Battle.Character.Dissolvers.DissolverConfig.ColorTintPropertyName, new global::UnityEngine.Color(1f, 1f, 1f, alpha));
                    block.SetTexture(global::Assets.Core.Game.Battle.Character.Dissolvers.DissolverConfig.MainTexPropertyName, data.Texture);
                    if (data.MaskTexture != null)
                    {
                        block.SetTexture(global::Assets.Core.Game.Battle.Character.Dissolvers.DissolverConfig.MaskTexPropertyName, data.MaskTexture);
                    }

                    block.SetColor(global::Assets.Core.Game.Battle.Character.Dissolvers.DissolverConfig.MaskColorRName, data.ColorR);
                    block.SetColor(global::Assets.Core.Game.Battle.Character.Dissolvers.DissolverConfig.MaskColorGName, data.ColorG);
                    renderer.SetPropertyBlock(block);
                }

                StateMachine.DissolverProcessData.SetCurrentTransparencyValue(alpha);
                if (!_instant)
                {
                    return;
                }
            }

            if (_processTimeTemp <= 0f)
            {
                foreach (global::Assets.Core.Game.Battle.Character.Dissolvers.Data.DissolverProcessData.RendererData data in StateMachine.DissolverProcessData.Renderers)
                {
                    global::UnityEngine.Renderer renderer = data.Renderer;
                    if (renderer == null)
                    {
                        continue;
                    }

                    if (!_data.ResultIsTransparent)
                    {
                        renderer.sharedMaterial = data.Material;
                    }

                    renderer.enabled = !_data.ResultIsTransparent;
                }

                _isCompleted = true;
            }
        }

        // PORTED_RVA: 0x4bdddc8
        private void UpdateSharedKeywords(global::Assets.Core.Game.Battle.Character.Dissolvers.Data.DissolverProcessData.RendererData data)
        {
            global::UnityEngine.Material dissolveMaterial = data.DissolveMaterialInstance;
            if (dissolveMaterial == null)
            {
                return;
            }

            string[] keywords = data.ShaderKeywords;
            for (int i = 0; i < keywords.Length; i++)
            {
                string keyword = keywords[i];
                if (!global::Assets.Core.Game.Battle.Character.Dissolvers.DissolverConfig.IsSharedKeyword(keyword))
                {
                    continue;
                }

                if (data.Material.IsKeywordEnabled(keyword))
                {
                    dissolveMaterial.EnableKeyword(keyword);
                }
                else
                {
                    dissolveMaterial.DisableKeyword(keyword);
                }
            }
        }

        // PORTED_RVA: 0x4bde478
        public override void Dispose()
        {
        }
    }
}
