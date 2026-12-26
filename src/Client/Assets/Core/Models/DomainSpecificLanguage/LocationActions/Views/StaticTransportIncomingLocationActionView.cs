// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.StaticTransportIncomingLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.Transport;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Transport;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class StaticTransportIncomingLocationActionView : LocationActionView<StaticTransportIncomingLocationAction, StaticTransportLocationActionViewDescription>
    {
        protected readonly CharacterController CharacterController;
        protected readonly CharacterAnimatorController CharacterAnimatorController;
        protected readonly StaticTransportContainer TransportContainer;
        protected readonly int CharacterOutAction;
        private readonly int _transportDriveAction;
        private readonly int _transportTrackAction;

        // PORTED_RVA: 0x464f58c
        public StaticTransportIncomingLocationActionView(GameManager manager, BattleController battleController, StaticTransportIncomingLocationAction action) : base(manager, battleController, action)
        {
            CharacterController = battleController.Characters[action.Character];
            CharacterAnimatorController = CharacterController.CharacterContainer.AnimatorController;
            TransportContainer = battleController.BattleTransportsController.GetTransportController((TransportModel)action.Target).StaticTransportContainer;
            CharacterOutAction = Animator.StringToHash(ViewDescription.CharacterOutAnimatorKey);
            _transportDriveAction = Animator.StringToHash(ViewDescription.TransportDriveAnimatorKey);
            _transportTrackAction = Animator.StringToHash(ViewDescription.TransportTrackAnimatorKey);
        }

        // PORTED_RVA: 0x464f88c
        protected override void OnInit()
        {
            base.OnInit();
            TransportModel transport = (TransportModel)Action.Target;
            Vector3 position = transport.GetProperty<ActualProperty<Vector3>>("use_point").Value;
            Action.Character.SetPosition(position, true, false, true);
            Action.Character.SetRotation(transport.RotationProperty.Value, true);
            if (ViewDescription.LocationsToAdjustYPosition.Contains(BattleController.LocationController.LocationModel.Description.Id))
            {
                // PORTED_RVA: 0x4652600
                AdjustYPosition(position);
            }
            TransportContainer.UseCollider.enabled = false;
            TransportContainer.BoxSlot.Collider.enabled = false;
            Action.SceneLoaded += OnSceneLoaded;

            void AdjustYPosition(Vector3 pos)
            {
                CharacterController.Model.SetPosition(new Vector3(pos.x, 5f, pos.z), true, false, true);
            }
        }

        // PORTED_RVA: 0x4652634
        protected virtual void OnSceneLoaded()
        {
            CharacterController.CharacterContainer.CharacterMove.enabled = false;
            BattleController.BattleUiController.FollowStats.SetVisible(false);
            CharacterAnimatorController.ActivateTool(false);
            CharacterAnimatorController.ActivateWeapon(false);
            TransportContainer.Animator.SetTrigger(_transportDriveAction);
            TransportContainer.Animator.SetTrigger(_transportTrackAction);
            CharacterAnimatorController.StartAction(CharacterOutAction, 0, 1f);
            TransportContainer.PlayRideSfx(Action.Description.Delay - 1f);
            Manager.SoundManager.PlaySound(ViewDescription.TransportStopSound);
        }

        // PORTED_RVA: 0x4652790
        protected override void OnActionComplete(ILocationAction action)
        {
            TransportContainer.UseCollider.enabled = true;
            TransportContainer.BoxSlot.Collider.enabled = true;
            BattleController.BattleUiController.FollowStats.SetVisible(true);
            CharacterController.CharacterContainer.UseCollider.enabled = true;
            CharacterAnimatorController.StopActionStance(true);
        }

        // PORTED_RVA: 0x4652840
        protected override void OnDispose()
        {
            Action.SceneLoaded -= OnSceneLoaded;
            base.OnDispose();
        }
    }
}
