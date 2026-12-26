// PORTED_CLASS: Assets.Core.Game.Battle.Character.CustomCharacterAnimatorListener
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    public class CustomCharacterAnimatorListener : global::Assets.Core.Game.Battle.Character.CharacterAnimatorListener
    {
        // PORTED_RVA: 0x4bbeca0
        public override void OnAnimatorIK(int layerIndex)
        {
            if (layerIndex == 2)
            {
                CharacterAnimatorController.UpdateDualWeapon();
                return;
            }

            base.OnAnimatorIK(layerIndex);
        }

        // PORTED_RVA: 0x4bbecc8
        public CustomCharacterAnimatorListener()
        {
        }
    }
}
