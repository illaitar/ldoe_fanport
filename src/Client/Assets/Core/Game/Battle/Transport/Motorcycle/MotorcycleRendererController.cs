// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Motorcycle.MotorcycleRendererController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Motorcycle
{
    public abstract class MotorcycleRendererController : global::Assets.Core.Game.Battle.Transport.TransportRendererController
    {
        protected float _currentDirtiness;
        private float _maxDirtiness;
        private static readonly int _dirtinessId;
        private static readonly int MainTex;
        private static readonly int Skin;
        private static readonly int EmitValue;
        private static readonly int EmitTex;

        // PORTED_RVA: 0x4a5d9b0
        protected override void OnInit()
        {
            _currentDirtiness = _model.GetDirt() / _model.DirtMaximum;
        }

        // PORTED_RVA: 0x4a5d9d4
        public override void OnSetTransportView(string viewKey, string textureKey)
        {
            global::Assets.Core.Game.Battle.Transport.Motorcycle.TransportGenerationBikeAsset transportViewAsset = _viewContainer.GetTransportViewAsset(_manager.LoadManager, viewKey);
            global::UnityEngine.Texture2D texture = _viewContainer.GetTexture(textureKey);
            _renderer.sharedMesh = transportViewAsset.Mesh;
            _maxDirtiness = transportViewAsset.MaxDirtiness;
            SetTextures(transportViewAsset, texture);
            SetDirty();
            SetMaterialBlockDelayed(transportViewAsset);
            SetAdditionalRenderers(transportViewAsset);
        }

        // PORTED_RVA: 0x4a5dd84
        protected void SetAdditionalRenderers(global::Assets.Core.Game.Battle.Transport.Motorcycle.TransportGenerationBikeAsset view)
        {
            foreach (string key in _additionalRenderersDictionary.Keys)
            {
                if (view.AdditionalMeshesDictionary.TryGetValue(key, out global::Assets.Core.Game.Battle.Transport.Motorcycle.RendererSettings settings))
                {
                    global::UnityEngine.SkinnedMeshRenderer renderer = _additionalRenderersDictionary[key].Renderer;
                    global::UnityEngine.MaterialPropertyBlock propertyBlock = new global::UnityEngine.MaterialPropertyBlock();
                    renderer.sharedMesh = settings.Mesh;
                    renderer.GetPropertyBlock(propertyBlock);
                    settings.SetMaterialPropertyBlockValues(ref propertyBlock);
                    renderer.SetPropertyBlock(propertyBlock);
                }
            }
        }

        // PORTED_RVA: 0x4a5da78
        protected void SetTextures(global::Assets.Core.Game.Battle.Transport.Motorcycle.TransportGenerationBikeAsset view, global::UnityEngine.Texture2D paintTexture)
        {
            _materialPropertyBlock.Clear();
            _materialPropertyBlock.SetTexture(MainTex, view.Texture);
            if (paintTexture == null)
            {
                paintTexture = view.TexturePaint;
            }

            if (paintTexture != null)
            {
                _materialPropertyBlock.SetTexture(Skin, paintTexture);
            }

            if (view.EmissionTexture != null)
            {
                _materialPropertyBlock.SetFloat(EmitValue, view.EmissionValue);
                _materialPropertyBlock.SetTexture(EmitTex, view.EmissionTexture);
            }
            else
            {
                _materialPropertyBlock.SetFloat(EmitValue, 0f);
            }
        }

        // PORTED_RVA: 0x4a5dc64
        protected void SetDirty()
        {
            _currentDirtiness = global::UnityEngine.Mathf.Min(_currentDirtiness, _maxDirtiness);
            _materialPropertyBlock.SetFloat(_dirtinessId, _currentDirtiness);
        }

        // PORTED_RVA: 0x4a5dce8
        protected void SetMaterialBlockDelayed(global::Assets.Core.Game.Battle.Transport.Motorcycle.TransportGenerationBikeAsset view)
        {
            _manager.StartCoroutine(SetEmission(_renderer, view));
            _renderer.material.EnableKeyword("SKINSYSTEM");
            _renderer.SetPropertyBlock(_materialPropertyBlock);
        }

        // PORTED_RVA: 0x4a5e194
        private global::System.Collections.IEnumerator SetEmission(global::UnityEngine.Renderer transportRenderer, global::Assets.Core.Game.Battle.Transport.Motorcycle.TransportGenerationBikeAsset view)
        {
            yield return new global::UnityEngine.WaitForEndOfFrame();
            if (transportRenderer != null)
            {
                if (view.EmissionTexture != null)
                {
                    transportRenderer.material.EnableKeyword("EMISSION");
                }
                else
                {
                    transportRenderer.material.DisableKeyword("EMISSION");
                }
            }
        }

        // PORTED_RVA: 0x4a5e244
        protected void UpdateDirty()
        {
            if (_model == null)
            {
                return;
            }

            _currentDirtiness = global::UnityEngine.Mathf.MoveTowards(_currentDirtiness, _model.GetDirt() / _model.DirtMaximum, global::UnityEngine.Time.deltaTime / 3f);
            _currentDirtiness = global::UnityEngine.Mathf.Min(_currentDirtiness, _maxDirtiness);
            _materialPropertyBlock.SetFloat(_dirtinessId, _currentDirtiness);
            _renderer.SetPropertyBlock(_materialPropertyBlock);
            UpdateAdditionalRenderersDirty(_currentDirtiness);
        }

        // PORTED_RVA: 0x4a5e354
        private void UpdateAdditionalRenderersDirty(float currentDirtiness)
        {
            foreach (global::Assets.Core.Game.Battle.Transport.IdentifiedRenderer value in _additionalRenderersDictionary.Values)
            {
                global::UnityEngine.MaterialPropertyBlock propertyBlock = new global::UnityEngine.MaterialPropertyBlock();
                value.Renderer.GetPropertyBlock(propertyBlock);
                propertyBlock.SetFloat(_dirtinessId, currentDirtiness);
                value.Renderer.SetPropertyBlock(propertyBlock);
            }
        }

        // PORTED_RVA: 0x4a5e57c
        protected MotorcycleRendererController()
        {
        }

        // PORTED_RVA: 0x4a5e580
        static MotorcycleRendererController()
        {
            _dirtinessId = global::UnityEngine.Shader.PropertyToID("_Dirtiness");
            MainTex = global::UnityEngine.Shader.PropertyToID("_MainTex");
            Skin = global::UnityEngine.Shader.PropertyToID("_Skin");
            EmitValue = global::UnityEngine.Shader.PropertyToID("_EmitValue");
            EmitTex = global::UnityEngine.Shader.PropertyToID("_EmitTex");
        }
    }
}
