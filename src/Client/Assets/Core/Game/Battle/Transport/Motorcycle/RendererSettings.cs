// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Motorcycle.RendererSettings
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Motorcycle
{
    [global::System.Serializable]
    public class RendererSettings
    {
        public string Id;
        public global::UnityEngine.Texture2D Texture;
        public global::UnityEngine.Texture2D TexturePaint;
        public global::UnityEngine.Texture2D EmissionTexture;
        [global::UnityEngine.RangeAttribute(0f, 1f)]
        public float EmissionValue;
        public global::UnityEngine.Mesh Mesh;

        // PORTED_RVA: 0x4a5e01c
        public void SetMaterialPropertyBlockValues(ref global::UnityEngine.MaterialPropertyBlock propertyBlock)
        {
            propertyBlock.SetTexture("_MainTex", Texture);
            if (TexturePaint != null)
            {
                propertyBlock.SetTexture("_Skin", TexturePaint);
            }

            if (EmissionTexture != null)
            {
                propertyBlock.SetFloat("_EmitValue", EmissionValue);
                propertyBlock.SetTexture("_EmitTex", EmissionTexture);
            }
            else
            {
                propertyBlock.SetFloat("_EmitValue", 0f);
            }
        }

        // PORTED_RVA: 0x4a5eef0
        public RendererSettings()
        {
        }
    }
}
