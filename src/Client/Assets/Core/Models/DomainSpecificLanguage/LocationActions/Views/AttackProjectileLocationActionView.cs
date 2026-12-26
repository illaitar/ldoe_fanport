// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.AttackProjectileLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.Location.MovingObjects;
using Assets.Core.GameCache;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class AttackProjectileLocationActionView : LocationActionView<AttackProjectileLocationAction, AttackProjectileLocationActionViewDescription>
    {
        private CharacterController _targetController;
        private ObjectPoolController _controller;
        private Vector3 _position;
        private Quaternion _rotation;
        private AttackProjectileController _projectileObject;

        // PORTED_RVA: 0x45eb300
        public AttackProjectileLocationActionView(GameManager manager, BattleController battleController, AttackProjectileLocationAction action)
            : base(manager, battleController, action)
        {
            _targetController = BattleController.Characters[Action.TargetCharacter];
            Attach();
            Start();
        }

        // PORTED_RVA: 0x45eb4d0
        private void Start()
        {
            _projectileObject = Manager.CacheManager.Take<AttackProjectileController>(CacheType.Object, ViewDescription.ProjectilePoolKey);
            _projectileObject.Init(Manager);
        }

        // PORTED_RVA: 0x45eb42c
        private void Attach()
        {
            Action.OnUpdate += OnUpdate;
        }

        // PORTED_RVA: 0x45eb56c
        private void Detach()
        {
            Action.OnUpdate -= OnUpdate;
        }

        // PORTED_RVA: 0x45eb610
        private void OnUpdate(double delta)
        {
            _projectileObject.SetTransform(Action.CurrentPosition + Vector3.up, Quaternion.LookRotation(Action.TargetPosition - Action.CurrentPosition, Vector3.up));
        }

        // PORTED_RVA: 0x45eb718
        private void ReleaseObject()
        {
            _projectileObject.Dispose();
        }

        // PORTED_RVA: 0x45eb734
        protected override void OnActionComplete(ILocationAction action)
        {
            ReleaseObject();
        }

        // PORTED_RVA: 0x45eb750
        protected override void OnDispose()
        {
            base.OnDispose();
            ReleaseObject();
            Detach();
        }
    }
}
