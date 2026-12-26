// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Atv.AtvRendererController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Atv
{
    public class AtvRendererController : global::Assets.Core.Game.Battle.Transport.TransportRendererController
    {
        private static readonly int MainTex;
        private static readonly int Skin;
        private static readonly int EmitValue;
        private static readonly int EmitTex;
        private static readonly int UvChannelEmission;
        private const string EmissionKeyword = "EMISSION";
        private const string EmissionUvKeyword = "EMISSION_UV2";
        private readonly global::System.Collections.Generic.List<global::UnityEngine.Material> _additionalMaterials;

        // PORTED_RVA: 0x4a673bc
        static AtvRendererController()
        {
            MainTex = global::UnityEngine.Shader.PropertyToID("_MainTex");
            Skin = global::UnityEngine.Shader.PropertyToID("_Skin");
            EmitValue = global::UnityEngine.Shader.PropertyToID("_EmitValue");
            EmitTex = global::UnityEngine.Shader.PropertyToID("_EmitTex");
            UvChannelEmission = global::UnityEngine.Shader.PropertyToID("_UVChannelEmission");
        }

        // PORTED_RVA: 0x4a669c4
        protected override void OnInit()
        {
            if (_additionalMaterials.Count >= 1)
            {
                return;
            }

            foreach (global::UnityEngine.Renderer renderer in AdditionalRenderers)
            {
                _additionalMaterials.AddRange(renderer.materials);
            }
        }

        // PORTED_RVA: 0x4a66b58
        private void OnDestroy()
        {
            foreach (global::UnityEngine.Material mat in _additionalMaterials)
            {
                global::UnityEngine.Object.Destroy(mat);
            }

            _additionalMaterials.Clear();
        }

        // PORTED_RVA: 0x4a66ce4
        public override void OnSetTransportView(string viewKey, string textureKey)
        {
            global::Assets.Core.Game.Battle.Transport.Motorcycle.TransportGenerationBikeAsset view = _viewContainer.GetTransportViewAsset(_manager.LoadManager, viewKey);
            global::UnityEngine.Texture2D paintTexture = _viewContainer.GetTexture(textureKey);
            _renderer.sharedMesh = view.Mesh;
            SetTextures(view, paintTexture);
            SetMaterialBlockDelayed(view);
            SetAdditionalRenderers(view);
        }

        // PORTED_RVA: 0x4a66d78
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
                _materialPropertyBlock.SetFloat(UvChannelEmission, (float)view.EmissionUvChannel);
            }
            else
            {
                _materialPropertyBlock.SetFloat(EmitValue, 0f);
            }
        }

        // PORTED_RVA: 0x4a66f74
        protected void SetMaterialBlockDelayed(global::Assets.Core.Game.Battle.Transport.Motorcycle.TransportGenerationBikeAsset view)
        {
            _manager.StartCoroutine(SetEmission(_renderer, view));
            _renderer.material.EnableKeyword("SKINSYSTEM");
            _renderer.SetPropertyBlock(_materialPropertyBlock);
        }

        // PORTED_RVA: 0x4a672a8
        private global::System.Collections.IEnumerator SetEmission(global::UnityEngine.Renderer transportRenderer, global::Assets.Core.Game.Battle.Transport.Motorcycle.TransportGenerationBikeAsset view)
        {
            yield return new global::UnityEngine.WaitForEndOfFrame();
            if (transportRenderer == null)
            {
                yield break;
            }

            global::UnityEngine.Material mat = transportRenderer.material;
            mat.DisableKeyword(EmissionKeyword);
            mat.DisableKeyword(EmissionUvKeyword);
            if (view.EmissionTexture != null)
            {
                mat.EnableKeyword(view.EmissionUvChannel == global::Assets.Core.Game.Battle.Transport.Motorcycle.TransportEmissionUvChannel.Default ? EmissionKeyword : EmissionUvKeyword);
            }
        }

        // PORTED_RVA: 0x4a67010
        protected void SetAdditionalRenderers(global::Assets.Core.Game.Battle.Transport.Motorcycle.TransportGenerationBikeAsset view)
        {
            foreach (string key in _additionalRenderersDictionary.Keys)
            {
                if (!view.AdditionalMeshesDictionary.TryGetValue(key, out global::Assets.Core.Game.Battle.Transport.Motorcycle.RendererSettings settings))
                {
                    continue;
                }

                global::UnityEngine.SkinnedMeshRenderer renderer = _additionalRenderersDictionary[key].Renderer;
                global::UnityEngine.MaterialPropertyBlock block = new global::UnityEngine.MaterialPropertyBlock();
                renderer.sharedMesh = settings.Mesh;
                renderer.GetPropertyBlock(block);
                settings.SetMaterialPropertyBlockValues(ref block);
                renderer.SetPropertyBlock(block);
            }
        }

        // PORTED_RVA: 0x4a67338
        public AtvRendererController()
        {
            _additionalMaterials = new global::System.Collections.Generic.List<global::UnityEngine.Material>();
        }
    }
}
