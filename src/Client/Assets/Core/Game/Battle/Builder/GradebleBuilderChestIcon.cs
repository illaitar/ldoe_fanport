// PORTED_CLASS: Assets.Core.Game.Battle.Builder.GradebleBuilderChestIcon
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    [global::System.Serializable]
    public class GradebleBuilderChestIcon
    {
        public string IconName;
        public global::UnityEngine.Texture2D Icon;
        public global::UnityEngine.Color IconMainColor;
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Builder.GradebleBuilderChestColors> ChestColors;
        private global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Battle.Builder.GradebleBuilderChestColors> _dictChestCol;

        // PORTED_RVA: 0x4c38924
        public global::Assets.Core.Game.Battle.Builder.GradebleBuilderChestColors GetChestCol(string chestCol)
        {
            return _dictChestCol[chestCol];
        }

        // PORTED_RVA: 0x4c38b44
        public void OnAfterDeserialize()
        {
            _dictChestCol = new global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Battle.Builder.GradebleBuilderChestColors>();
            foreach (global::Assets.Core.Game.Battle.Builder.GradebleBuilderChestColors chestColor in ChestColors)
            {
                _dictChestCol[chestColor.ColorName] = chestColor;
            }
        }

        // PORTED_RVA: 0x4c38cf8
        public GradebleBuilderChestIcon()
        {
        }
    }
}
