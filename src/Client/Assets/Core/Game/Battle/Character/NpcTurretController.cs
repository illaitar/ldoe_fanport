// PORTED_CLASS: Assets.Core.Game.Battle.Character.NpcTurretController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Assets.Core.Game.Battle.Character
{
    public class NpcTurretController : CharacterController
    {
        private bool _activated;
        private const string ActivateTrigger = "repair_turret";
        private readonly int _deathTrigger;

        // PORTED_RVA: 0x4bc7ff0
        protected override void OnInit()
        {
            base.OnInit();
            CharacterContainer.Animator.SetTrigger(_deathTrigger);
            _battleController.Location.TriggerChanged += LocationOnTriggerChanged;
        }

        // PORTED_RVA: 0x4bc80a8
        private void LocationOnTriggerChanged(string triggerId, bool value)
        {
            if (_activated || triggerId != ActivateTrigger || !value)
            {
                return;
            }
            _activated = true;
            CharacterContainer.Animator.SetTrigger("ActionAttackMeleeFists");
        }

        // PORTED_RVA: 0x4bc8160
        protected override void CallOnDead()
        {
            if (_battleController != null)
            {
                _battleController.Location.TriggerChanged -= LocationOnTriggerChanged;
            }
            base.CallOnDead();
        }

        // PORTED_RVA: 0x4bc8238
        public override void Dispose()
        {
            if (_battleController != null)
            {
                _battleController.Location.TriggerChanged -= LocationOnTriggerChanged;
            }
            base.Dispose();
        }

        // PORTED_RVA: 0x4bc8310
        public NpcTurretController()
        {
            _deathTrigger = Animator.StringToHash("Death");
        }
    }
}
