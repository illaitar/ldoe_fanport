// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Motorcycle.TransportGenerationBikeAsset
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Motorcycle
{
    [global::UnityEngine.CreateAssetMenuAttribute(fileName = "TransportGenerationBikeAsset", menuName = "TransportGenerationBikeAsset/Create New", order = 9998)]
    public class TransportGenerationBikeAsset : global::UnityEngine.ScriptableObject, global::UnityEngine.ISerializationCallbackReceiver
    {
        public global::UnityEngine.GameObject BikeModel;
        public global::UnityEngine.Mesh Mesh;
        public global::UnityEngine.Texture2D Texture;
        public global::UnityEngine.Texture2D TexturePaint;
        public global::UnityEngine.Texture2D EmissionTexture;
        public global::Assets.Core.Game.Battle.Transport.Motorcycle.TransportEmissionUvChannel EmissionUvChannel;
        public global::UnityEngine.GameObject SfxPrefab;
        [global::UnityEngine.RangeAttribute(0f, 1f)]
        public float EmissionValue;
        [global::UnityEngine.RangeAttribute(0f, 1f)]
        public float MaxDirtiness;
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Transport.Motorcycle.RendererSettings> AdditionalMeshes;
        public global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Battle.Transport.Motorcycle.RendererSettings> AdditionalMeshesDictionary;

        // PORTED_RVA: 0x4a5f30c
        public void OnBeforeSerialize()
        {
        }

        // PORTED_RVA: 0x4a5f310
        public void OnAfterDeserialize()
        {
            AdditionalMeshesDictionary = new global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Battle.Transport.Motorcycle.RendererSettings>();
            foreach (global::Assets.Core.Game.Battle.Transport.Motorcycle.RendererSettings additionalMesh in AdditionalMeshes)
            {
                AdditionalMeshesDictionary.Add(additionalMesh.Id, additionalMesh);
            }
        }

        // PORTED_RVA: 0x4a5f4bc
        public TransportGenerationBikeAsset()
        {
            EmissionUvChannel = global::Assets.Core.Game.Battle.Transport.Motorcycle.TransportEmissionUvChannel.Default;
            MaxDirtiness = 1f;
        }
    }
}
