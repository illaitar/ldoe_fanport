// PORTED_CLASS: Assets.Core.Game.Battle.Character.CharacterDeathAnimatorController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    public class CharacterDeathAnimatorController : global::Assets.Core.Game.Battle.Character.CharacterAnimatorController
    {
        [global::UnityEngine.SerializeField]
        private string _deathTrigger;
        [global::UnityEngine.SerializeField]
        private string _alreadyDeadTrigger;

        // PORTED_RVA: 0x4bb3054
        protected override bool NeedClearLastAction => !CharacterModel.IsDead;

        // PORTED_RVA: 0x4bb2fdc
        public override void PlayDeath(global::Assets.Core.Models.Avatar.View.DeathAnimationView deathAnimationView, bool isFirst)
        {
            string trigger = isFirst && !string.IsNullOrEmpty(_alreadyDeadTrigger) ? _alreadyDeadTrigger : _deathTrigger;
            AnimatorSetTrigger(global::UnityEngine.Animator.StringToHash(trigger));
        }

        // PORTED_RVA: 0x4bb3084
        public CharacterDeathAnimatorController()
        {
        }
    }
}
