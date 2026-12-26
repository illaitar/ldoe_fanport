// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ChainsawAttackLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Equipment;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class ChainsawAttackLocationActionView : WeaponAttackLocationActionView
    {
        private static readonly int ParamStartSaw;
        private static readonly int ParamActionStop;
        private ChainsawEquipmentController _equip;

        // PORTED_RVA: 0x45f347c
        static ChainsawAttackLocationActionView()
        {
            ParamStartSaw = Animator.StringToHash("StartSaw");
            ParamActionStop = Animator.StringToHash("ActionStop");
        }

        // PORTED_RVA: 0x45f3198
        public ChainsawAttackLocationActionView(GameManager manager, BattleController battleController, IWeaponAttackLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x45f31a0
        protected override void OnInit()
        {
            _equip = Character.CharacterContainer.AnimatorController.CurrentWeapon as ChainsawEquipmentController;
            base.OnInit();
        }

        // PORTED_RVA: 0x45f3288
        protected override void OnStart()
        {
            base.OnStart();
            SetSawTrigger(ParamStartSaw, ParamActionStop);
            _equip.Attack();
        }

        // PORTED_RVA: 0x45f33ec
        protected override void OnActionComplete(ILocationAction action)
        {
            base.OnActionComplete(action);
            SetSawTrigger(ParamActionStop, ParamStartSaw);
            _equip.Done();
        }

        // PORTED_RVA: 0x45f3308
        private void SetSawTrigger(int trigger, int resetTrigger)
        {
            if (Character.CharacterContainer.AnimatorController.IsWeaponControllerActivated &&
                Character.CharacterContainer.AnimatorController.WeaponContainer.WeaponAnimator != null)
            {
                Character.CharacterContainer.AnimatorController.WeaponContainer.WeaponAnimator.ResetTrigger(resetTrigger);
                Character.CharacterContainer.AnimatorController.WeaponContainer.WeaponAnimator.SetTrigger(trigger);
            }
        }
    }
}
