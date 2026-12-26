// PORTED_CLASS: Assets.Core.Game.Battle.Character.CharacterGenerationBodypartResourcesAsset
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    [global::UnityEngine.CreateAssetMenuAttribute(fileName = "CharacterPart", menuName = "CharacterGeneratorContainer/Create New part", order = 9999)]
    public class CharacterGenerationBodypartResourcesAsset : global::UnityEngine.ScriptableObject
    {
        public global::UnityEngine.Mesh MeshSingle;
        public global::UnityEngine.Mesh MeshAdditive;
        public global::UnityEngine.Vector3 ScalePivot;
        public float Scale = 1f;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Texture2D Texture;
        public global::UnityEngine.Texture2D TextureEmission;
        public global::UnityEngine.Texture2D TextureMask;
        [global::UnityEngine.SerializeField]
        public global::UnityEngine.Texture2D TextureDetail;
        [global::UnityEngine.SerializeField]
        public global::UnityEngine.Vector2 TextureDetailScale;
        [global::UnityEngine.SerializeField]
        public float BlendPower;
        [global::UnityEngine.SerializeField]
        public global::UnityEngine.Vector4 TextureDetailUV;
        [global::UnityEngine.SpaceAttribute]
        public bool UseManualCalculation = true;
        [global::UnityEngine.SerializeField]
        public global::UnityEngine.Vector2 UVAutoScaleOffset;
        [global::UnityEngine.SerializeField]
        public global::UnityEngine.Vector2 UVAutoPoistionOffset;
        [global::UnityEngine.SerializeField]
        public global::UnityEngine.Vector2 UVManualScale;
        [global::UnityEngine.SerializeField]
        public global::UnityEngine.Vector2 UVSize;
        [global::UnityEngine.SerializeField]
        public global::UnityEngine.Vector2 UVManualPositionOffset;
        [global::UnityEngine.SerializeField]
        public bool DependsForAspectsX;
        [global::UnityEngine.SerializeField]
        public bool DependsForAspectsY;
        [global::UnityEngine.SerializeField]
        public global::UnityEngine.Vector2 UVManualAddaptivePositionOffset;
        [global::UnityEngine.SerializeField]
        public bool UseAddaptiveOffsets;
        [global::UnityEngine.SerializeField]
        public global::UnityEngine.Vector2 SingleScaleOffset = global::UnityEngine.Vector2.one;
        [global::UnityEngine.SerializeField]
        public global::UnityEngine.Vector2 SinglePositionOffset;
        private bool _obsolete = true;

        // PORTED_RVA: 0x4bb357c
        private bool _detail => TextureDetail != null;

        // PORTED_RVA: 0x4bb35dc
        public CharacterGenerationBodypartResourcesAsset()
        {
        }
    }
}
