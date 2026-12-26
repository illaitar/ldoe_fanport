// PORTED_CLASS: Assets.Core.Game.Battle.Character.CharacterAnimatorListener
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Assets.Core.Game.Battle.Character
{
    public class CharacterAnimatorListener : MonoBehaviour
    {
        public CharacterController CharacterController;
        public CharacterAnimatorController CharacterAnimatorController;

        // PORTED_RVA: 0x4ba3358
        public void ShakeCamera(float shakePower)
        {
            CharacterController.ShakeCamera(shakePower);
        }

        // PORTED_RVA: 0x4ba34e4
        public void PlaySoundStep(int moveMode)
        {
            CharacterController.PlaySoundStep(moveMode);
        }

        // PORTED_RVA: 0x4ba3670
        public void WeaponTrailsOn()
        {
            CharacterAnimatorController.WeaponTrailsOn();
        }

        // PORTED_RVA: 0x4ba3684
        public void WeaponTrailsOff(float fadeTime = 0f)
        {
            CharacterAnimatorController.WeaponTrailsOff(fadeTime);
        }

        // PORTED_RVA: 0x4ba3698
        public virtual void OnAnimatorIK(int layerIndex)
        {
            CharacterAnimatorController.OnAnimatorIK(layerIndex);
        }

        // PORTED_RVA: 0x4ba36ac
        public CharacterAnimatorListener()
        {
        }
    }
}
