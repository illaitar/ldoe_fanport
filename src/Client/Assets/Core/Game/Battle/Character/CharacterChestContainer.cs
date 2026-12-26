// PORTED_CLASS: Assets.Core.Game.Battle.Character.CharacterChestContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    public class CharacterChestContainer : global::Assets.Core.Game.Battle.Character.CharacterContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Transform ChestLidTransform;
        public global::UnityEngine.Vector3 ChestLidOpenRotation;
        public global::UnityEngine.GameObject OpenedGo;
        public global::UnityEngine.GameObject ClosedGo;

        // PORTED_RVA: 0x4ba36b4
        public CharacterChestContainer()
        {
        }
    }
}
