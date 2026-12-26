// PORTED_CLASS: Assets.Core.Game.Start.SingleSyncSwitchScreen.CharacterSwitchScreenContainer
using UnityEngine;

namespace Assets.Core.Game.Start.SingleSyncSwitchScreen
{
    public class CharacterSwitchScreenContainer : MonoBehaviour
    {
        public SkinnedMeshRenderer SkinnedMeshRenderer;
        public Animator Animator;
        public Transform RightHandWeaponRootTransform;
        public Transform LeftHandWeaponRootTransform;
        public Transform LeftLegTransform;
        public Transform BackTransform;
        public MeshFilter WeaponMeshFilter;
        public SwitchSreenCharacterAnimatorListner AnimatorListner;
        public Material WeaponUiMaterial;

        // PORTED_RVA: 0x481a4a0
        public CharacterSwitchScreenContainer()
        {
        }
    }
}
