// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ArrowLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.Location.MovingObjects;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Extensions;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public abstract class ArrowLocationActionView : LocationActionView<ArrowLocationAction, ArrowLocationActionViewDescription>
    {
        private readonly Transform _transform;
        protected readonly CharacterController _owner;
        protected readonly ArrowController _arrowController;

        // PORTED_RVA: 0x45eaefc
        protected ArrowLocationActionView(GameManager manager, BattleController battleController, ArrowLocationAction action)
            : base(manager, battleController, action)
        {
            _arrowController = Manager.CacheManager.Take<ArrowController>(CacheType.Object, ViewDescription.FlyObjectKey);
            _owner = BattleController.Characters[Action.OwnerCharacterModel];
            _transform = _arrowController.Container.Transform;
            _arrowController.Container.FollowObject.ResetFollow(true);
            OnArrowPositionChanged(Action.Position);
            Action.OnTargetReached += OnTargetReached;
            Action.OnArrowPositionChanged += OnArrowPositionChanged;
        }

        // PORTED_RVA: 0x45eb1e8
        protected virtual void OnTargetReached()
        {
            _arrowController.ClearPosition();
            Manager.CacheManager.Release(_arrowController);
        }

        // PORTED_RVA: 0x45eb188
        private void OnArrowPositionChanged(Vector3 position)
        {
            _transform.position = position;
            _transform.eulerAngles = (Action.TargetPosition - Action.Position).RotationVector();
        }

        // PORTED_RVA: 0x45eb224
        protected override void OnDispose()
        {
            Action.OnTargetReached -= OnTargetReached;
            Action.OnArrowPositionChanged -= OnArrowPositionChanged;
        }
    }
}
