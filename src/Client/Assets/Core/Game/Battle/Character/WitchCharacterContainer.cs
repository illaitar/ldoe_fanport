// PORTED_CLASS: Assets.Core.Game.Battle.Character.WitchCharacterContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    public class WitchCharacterContainer : global::Assets.Core.Game.Battle.Character.CharacterContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Game.Battle.Character.CharacterAnimatorControllerWitch WitchAnimatorController;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.AnimationCurve Curve;
        public global::SunLightSystemData SunLightSystemDataToLerp;

        // PORTED_RVA: 0x4bcb0f4
        public WitchCharacterContainer()
        {
        }
    }
}
