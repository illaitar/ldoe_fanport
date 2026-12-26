// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.StaticTransportDriveLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class StaticTransportDriveLocationActionView : LocationActionView<StaticTransportDriveLocationAction, StaticTransportLocationActionViewDescription>
    {
        protected readonly CharacterController _characterController;
        private readonly int _actionIn;

        // PORTED_RVA: 0x464f07c
        public StaticTransportDriveLocationActionView(GameManager manager, BattleController battleController, StaticTransportDriveLocationAction action) : base(manager, battleController, action)
        {
            _characterController = battleController.Characters[action.Character];
            _actionIn = Animator.StringToHash(ViewDescription.CharacterInAnimatorKey);
        }

        // PORTED_RVA: 0x464f2dc
        protected override void OnInit()
        {
            base.OnInit();
            _characterController.UpdateSpeed();
            CharacterAnimatorController animatorController = _characterController.CharacterContainer.AnimatorController;
            animatorController.StopActionStance();
            animatorController.ActivateWeapon(false);
            animatorController.StartAction(_actionIn, 0, 1f);
        }

        // PORTED_RVA: 0x4652594
        protected override void OnActionComplete(ILocationAction action)
        {
            Manager.SoundManager.PlayMusic(ViewDescription.TransportStartSound);
        }
    }
}
