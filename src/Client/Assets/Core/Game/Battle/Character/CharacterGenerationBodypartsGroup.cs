// PORTED_CLASS: Assets.Core.Game.Battle.Character.CharacterGenerationBodypartsGroup
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    [global::System.Serializable]
    public class CharacterGenerationBodypartsGroup
    {
        public string GroupId;
        public global::Assets.Core.Game.Battle.Character.UVClipPosition UVClipRect;
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Character.CharacterGenerationBodypart> Bodyparts = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Character.CharacterGenerationBodypart>();

        // PORTED_RVA: 0x4bb3644
        [global::System.Diagnostics.Conditional("UNITY_EDITOR")]
        public void DebugAddressables()
        {
            foreach (global::Assets.Core.Game.Battle.Character.CharacterGenerationBodypart bodypart in Bodyparts)
            {
                bodypart.DebugAddressables();
            }
        }

        // PORTED_RVA: 0x4bb3754
        public CharacterGenerationBodypartsGroup()
        {
        }
    }
}
