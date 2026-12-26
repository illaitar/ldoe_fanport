// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.InstantGetOffTransportLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Transport;
using Assets.Core.Game.Battle.Transport.Motorcycle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Client.Game.Battle.Transport.DynamicParams;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class InstantGetOffTransportLocationActionView : LocationActionView<InstantGetOffTransportLocationAction, SimpleLocationActionViewDescription>
    {
        private static readonly int _groundMask;
        private readonly CharacterController _character;

        // PORTED_RVA: 0x4612a58
        static InstantGetOffTransportLocationActionView()
        {
            _groundMask = LayerMask.GetMask("Ground");
        }

        // PORTED_RVA: 0x4611dc0
        public InstantGetOffTransportLocationActionView(GameManager manager, BattleController battleController, InstantGetOffTransportLocationAction action)
            : base(manager, battleController, action)
        {
            _character = battleController.Characters[Action.Character];
            if (Action.Transport != null && BattleController.LocationController.ObjectsCollection.LocationTransports.TryGetValue(Action.Transport, out GeneralTransportController transportController))
            {
                if (transportController.DynamicTransportContainer != null)
                {
                    ReleaseTransport(transportController);
                }
            }
            ReleaseCharacter();
        }

        // PORTED_RVA: 0x4611fa0
        private void ReleaseTransport(GeneralTransportController transportController)
        {
            DynamicTransportContainer container = transportController.DynamicTransportContainer;
            float yaw = container.Transform.eulerAngles.y;
            if (!Action.IsAtv)
            {
                _character.CharacterContainer.AnimatorController.SetRightHandTransformIK(null, null, true);
                _character.CharacterContainer.AnimatorController.SetLeftHandTransformIK(null, null);
            }

            StopTransport(container, yaw);
            SetStationaryTransportPosition(container, yaw);
            _character.CharacterContainer.Transfrom.SetParent(container.Transform.parent);
            if (Action.Transport.HasFuel())
            {
                container.SoundController.StopEngine();
            }

            if (!Action.IsPushing)
            {
                transportController.DynamicTransport.AnimationController.StopVisualEffects();
            }
            else
            {
                transportController.DynamicTransport.AnimationController.BackfireEnable(true);
            }

            transportController.MakeStaticTransport();
            PlaceCharacterOnGround(transportController.StaticTransportContainer.RootTransform.position);
            ResetTransportMotion();
            _character.Model.SetRotation(new Vector3(0f, yaw, 0f), true);
            _character.InstantSetRotation(Quaternion.Euler(0f, yaw, 0f));
        }

        // PORTED_RVA: 0x46124b0
        private void StopTransport(DynamicTransportContainer container, float yaw)
        {
            Rigidbody rb = container.Rigidbody;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
            rb.linearDamping = 0f;
            rb.angularDamping = 0f;
            container.Transform.eulerAngles = new Vector3(0f, yaw, 0f);
            if (Action.IsAtv)
            {
                ((AtvDynamicParameters)Action.Transport.DynamicParameters).SetColliders(null);
            }
        }

        // PORTED_RVA: 0x4612630
        private void SetStationaryTransportPosition(DynamicTransportContainer container, float yaw)
        {
            Vector3 pos = container.Transform.position;
            pos.y -= 0.5f;
            Action.Transport.SetPosition(pos);
            Action.Transport.SetRotation(new Vector3(0f, yaw, 0f));
        }

        // PORTED_RVA: 0x46128a8
        private void ResetTransportMotion()
        {
            Action.Transport.SetVelocity(Vector3.zero, 0f);
            Action.Transport.SetAngularVelocity(0f);
            Action.Transport.SetControls(0f, 0f);
            if (Action.IsAtv)
            {
                ((AtvDynamicParameters)Action.Transport.DynamicParameters).SetControls(0f, 0f);
            }
        }

        // PORTED_RVA: 0x46126a4
        private void PlaceCharacterOnGround(Vector3 position)
        {
            if (Physics.Raycast(position + Vector3.up, Vector3.down, out RaycastHit hit, 5f, _groundMask))
            {
                position = hit.point;
            }
            Action.Character.SetPosition(position, false, true);
            _character.CharacterContainer.Transfrom.position = position;
        }

        // PORTED_RVA: 0x46129cc
        private void SetCharacterRotation(float yaw)
        {
            _character.Model.SetRotation(new Vector3(0f, yaw, 0f), true);
            _character.InstantSetRotation(Quaternion.Euler(0f, yaw, 0f));
        }

        // PORTED_RVA: 0x4612170
        private void ReleaseCharacter()
        {
            _character.UseTargetChecker.SetActiveVisual(true);
            _character.UseTargetChecker.SetEnabled(true);
            foreach (Rigidbody rb in _character.CharacterContainer.AnimatorController.Ragdoll)
            {
                rb.isKinematic = true;
            }
            _character.CharacterContainer.SetCharacterMoveActive(true);
            if (_character.CharacterContainer.DecorPhysicsCollider)
            {
                _character.CharacterContainer.DecorPhysicsCollider.enabled = true;
            }
            _character.CharacterContainer.UseCollider.enabled = true;
            _character.IsCinematic = false;
            _character.UseTargetChecker.Update();
            Action.Context.ManagerModelView.CameraModelView.ResetFollowing(0f, null, false);
            _character.CharacterContainer.AnimatorController.InstantGetOffBike();
            _character.UpdateCurrentWeapon(false, true, true);
            _character.CharacterContainer.AnimatorController.ActivateWeapon(true);
        }

        // PORTED_RVA: 0x4612a54
        protected override void OnActionComplete(ILocationAction action)
        {
        }
    }
}
