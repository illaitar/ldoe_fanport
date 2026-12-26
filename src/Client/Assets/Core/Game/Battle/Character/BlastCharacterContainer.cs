// PORTED_CLASS: Assets.Core.Game.Battle.Character.BlastCharacterContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    public class BlastCharacterContainer : global::Assets.Core.Game.Battle.Character.CharacterContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.AnimationCurve BlendShapeAnimationCurve;
        public global::Assets.Core.Any.SfxInstanceController BurnSfx;

        // PORTED_RVA: 0x4b93118
        public BlastCharacterContainer()
        {
        }
    }
}
