// PORTED_CLASS: Assets.Core.Game.Battle.Builder.GradebleBuilderChestAssistent
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class GradebleBuilderChestAssistent : global::UnityEngine.MonoBehaviour
    {
        public global::System.Collections.Generic.List<global::UnityEngine.MeshRenderer> Renderers;
        public global::Assets.Core.Game.Battle.Builder.GradebleBuilderChestIconContainer Cont;
        private global::UnityEngine.MaterialPropertyBlock _block;

        // PORTED_RVA: 0x4c385d0
        private void Awake()
        {
            _block = new global::UnityEngine.MaterialPropertyBlock();
        }

        // PORTED_RVA: 0x4c38630
        public void ChangeState(string iconName, string colorName)
        {
            _block.Clear();
            bool isEmpty = string.IsNullOrEmpty(iconName);
            global::Assets.Core.Game.Battle.Builder.GradebleBuilderChestIcon icon = Cont.GetIcon(isEmpty ? "empty" : iconName);
            global::Assets.Core.Game.Battle.Builder.GradebleBuilderChestColors chestCol = icon.GetChestCol(colorName);
            _block.SetColor("_Color", chestCol.Color);
            if (!isEmpty)
            {
                _block.SetTexture("_IconTex", icon.Icon);
                _block.SetColor("_ColorG", icon.IconMainColor);
                _block.SetColor("_ColorR", chestCol.IconBackgroundColor);
                _block.SetColor("_ColorB", chestCol.IconExtColor);
            }

            foreach (global::UnityEngine.MeshRenderer renderer in Renderers)
            {
                renderer.SetPropertyBlock(_block);
            }
        }

        // PORTED_RVA: 0x4c3897c
        public GradebleBuilderChestAssistent()
        {
        }
    }
}
