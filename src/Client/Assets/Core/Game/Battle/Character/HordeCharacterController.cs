// PORTED_CLASS: Assets.Core.Game.Battle.Character.HordeCharacterController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    public class HordeCharacterController : global::Assets.Core.Game.Battle.Character.CharacterController
    {
        // PORTED_RVA: 0x4bc0318
        protected override void AdjustPosition(global::UnityEngine.Vector3 oldPosition, global::UnityEngine.Vector3 newPosition, bool strictConfirm, bool adjustYPosition, bool lightweightPhysics)
        {
            if (CharacterContainer != null)
            {
                CharacterContainer.Transfrom.position = newPosition;
            }
        }

        // PORTED_RVA: 0x4bc03d4
        public HordeCharacterController()
        {
        }
    }
}
