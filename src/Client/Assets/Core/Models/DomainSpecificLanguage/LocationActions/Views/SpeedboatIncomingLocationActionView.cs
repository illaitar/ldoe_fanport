// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.SpeedboatIncomingLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public sealed class SpeedboatIncomingLocationActionView : StaticTransportIncomingLocationActionView
    {
        // PORTED_RVA: 0x464f588
        public SpeedboatIncomingLocationActionView(GameManager manager, BattleController battleController, StaticTransportIncomingLocationAction action) : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x464f7cc
        protected override void OnInit()
        {
            base.OnInit();
            TransportContainer.UseCollider.enabled = false;
            TransportContainer.BoxSlot.Collider.enabled = false;
            CharacterAnimatorController.AnimatorPlay("Boat_Out");
            CharacterAnimatorController.Animator.speed = 0f;
        }

        // PORTED_RVA: 0x464faf8
        protected override void OnSceneLoaded()
        {
            CharacterAnimatorController.Animator.speed = 1f;
            CharacterController.CharacterContainer.CharacterMove.enabled = false;
            BattleController.BattleUiController.FollowStats.SetVisible(false);
            CharacterAnimatorController.ActivateTool(false);
            CharacterAnimatorController.ActivateWeapon(false);
            Manager.SoundManager.PlaySound(ViewDescription.TransportStopSound);
        }
    }
}
