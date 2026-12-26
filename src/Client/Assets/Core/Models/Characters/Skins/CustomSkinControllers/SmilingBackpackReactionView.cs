// PORTED_CLASS: Assets.Core.Models.Characters.Skins.CustomSkinControllers.SmilingBackpackReactionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using UnityEngine;

namespace Assets.Core.Models.Characters.Skins.CustomSkinControllers
{
    public class SmilingBackpackReactionView
    {
        private string _shaderTextureKey;
        private Texture _shaderTexture;
        private int _shaderPropertyId;
        private MaterialPropertyBlock _block = new MaterialPropertyBlock();
        private int _rendererSmilingMaterialIndex = 1;

        // PORTED_RVA: 0x5e5b29c
        public string Id { get; }

        // PORTED_RVA: 0x5e5ad00
        public SmilingBackpackReactionView(string reactionId, string shaderTextureTextureKey, Texture texture)
        {
            Id = reactionId;
            _shaderTextureKey = shaderTextureTextureKey;
            _shaderTexture = texture;
            _shaderPropertyId = Shader.PropertyToID(_shaderTextureKey);
        }

        // PORTED_RVA: 0x5e5af08
        public void Play(Renderer renderer)
        {
            renderer.GetPropertyBlock(_block, _rendererSmilingMaterialIndex);
            _block.SetTexture(_shaderPropertyId, _shaderTexture);
            renderer.SetPropertyBlock(_block, _rendererSmilingMaterialIndex);
        }

        // PORTED_RVA: 0x5e5af04
        public void Stop()
        {
        }
    }
}
