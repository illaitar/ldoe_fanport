// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.LidIconSetterDragBoxExtension
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    public sealed class LidIconSetterDragBoxExtension : global::Assets.Core.Game.Battle.Equipment.DragBoxExtensionComponent
    {
        private static readonly int MainTexSt;
        private static readonly int MainTex;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.MeshRenderer _lidIconRenderer;

        // PORTED_RVA: 0x4aa6e60
        static LidIconSetterDragBoxExtension()
        {
            MainTexSt = global::UnityEngine.Shader.PropertyToID("_MainTex_ST");
            MainTex = global::UnityEngine.Shader.PropertyToID("_MainTex");
        }

        // PORTED_RVA: 0x4aa6acc
        protected override void OnInit()
        {
            if (_lidIconRenderer == null || string.IsNullOrEmpty(Description.LidIcon))
            {
                return;
            }

            global::UnityEngine.MaterialPropertyBlock propertyBlock = new global::UnityEngine.MaterialPropertyBlock();
            SetLidIcon(Description, _lidIconRenderer, ref propertyBlock, GameManager.LoadManager);
        }

        // PORTED_RVA: 0x4aa6e54
        protected override void OnDispose()
        {
        }

        // PORTED_RVA: 0x4aa6bd4
        public static void SetLidIcon(global::Assets.Core.Models.DragBoxObjects.Views.DragBoxObjectView dragBoxObjectView, global::UnityEngine.Renderer lidRenderer, ref global::UnityEngine.MaterialPropertyBlock propertyBlock, global::Assets.Core.Manager.LoadManager loadManager)
        {
            if (string.IsNullOrEmpty(dragBoxObjectView.LidIcon))
            {
                lidRenderer.enabled = false;
                return;
            }

            lidRenderer.enabled = true;
            if (propertyBlock == null)
            {
                propertyBlock = new global::UnityEngine.MaterialPropertyBlock();
            }

            lidRenderer.GetPropertyBlock(propertyBlock);
            global::UnityEngine.Sprite sprite = loadManager.GetSprite(dragBoxObjectView.LidIcon);
            propertyBlock.SetTexture(MainTex, sprite.texture);
            global::UnityEngine.Rect textureRect = sprite.textureRect;
            global::UnityEngine.Vector4 st = new global::UnityEngine.Vector4(
                textureRect.width / sprite.texture.width,
                textureRect.height / sprite.texture.height,
                textureRect.x / sprite.texture.width,
                textureRect.y / sprite.texture.height);
            propertyBlock.SetVector(MainTexSt, st);
            lidRenderer.SetPropertyBlock(propertyBlock);
        }

        // PORTED_RVA: 0x4aa6e58
        public LidIconSetterDragBoxExtension()
        {
        }
    }
}
