// PORTED_CLASS: Assets.Core.Game.Start.SingleSyncSwitchScreen.SingleSyncSwithScreenContainer
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.Equipment;
using UnityEngine;

namespace Assets.Core.Game.Start.SingleSyncSwitchScreen
{
    public class SingleSyncSwithScreenContainer : MonoBehaviour
    {
        public Transform SingleCharacterRoot;
        public Transform SyncCharacterRoot;
        public CharacterGenerationController CharacterGenerationController;
        public WeaponGenerationController WeaponGenerationController;
        public Camera CharactersCamera;

        // PORTED_RVA: 0x481fdb4
        public SingleSyncSwithScreenContainer()
        {
        }
    }
}
