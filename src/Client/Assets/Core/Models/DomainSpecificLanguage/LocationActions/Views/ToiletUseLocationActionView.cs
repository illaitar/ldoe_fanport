// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ToiletUseLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Game.Battle.LootObjects;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class ToiletUseLocationActionView : LocationActionView<ToiletUseLocationAction, ToiletUseLocationActionViewDescription>
    {
        private string _doorSound;
        private Vector3 _direction;
        private Vector3 _enterPosition;
        private AnimationCurve _enterAnimation;
        private AnimationCurve _exitAnimation;
        private AnimationCurve _currentAnimation;
        private CharacterController _character;
        private ToiletStructureController _toilet;
        private LootChestProgressBarController _progressBar;

        // PORTED_RVA: 0x46580d8
        public ToiletUseLocationActionView(GameManager manager, BattleController battleController, ToiletUseLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x4658148
        protected override void OnInit()
        {
            Attach();
            _enterPosition = Action.OwnerCharacter.Position;
            _character = BattleController.Characters[Action.OwnerCharacter];
            _toilet = (ToiletStructureController)BattleController.BuilderController.GetBuildingController(Action.Building);
            _doorSound = ViewDescription.DoorSound;
            Vector3 direction = _toilet.Container.RotatorController.Transform.rotation * Vector3.back;
            _direction = direction.normalized * ViewDescription.Distance;
            _character.Model.SetRotation(Quaternion.LookRotation(_direction, Vector3.up).eulerAngles, true);
            _enterAnimation = Manager.References.CurveReferences.GetByKey("ToiletMoveEnter");
            _exitAnimation = Manager.References.CurveReferences.GetByKey("ToiletMoveExit");
        }

        // PORTED_RVA: 0x465878c
        private void OnEnter()
        {
            _character.CharacterContainer.AnimatorController.ActivateWeapon(false);
            _character.CharacterContainer.AnimatorController.EnterToilet();
            _currentAnimation = _enterAnimation;
            _toilet.DoorController.OnUse();
            Manager.SoundManager.PlaySound(_doorSound);
        }

        // PORTED_RVA: 0x4658830
        private void OnWait()
        {
            _currentAnimation = null;
            _progressBar = Manager.CacheManager.Take<LootChestProgressBarController>(CacheType.Object, "loot_progress_bar");
            _progressBar.Init(Manager.CacheManager, Manager.Player.TsNow, BattleController.BattleUiController.MainCanvas, BattleController.BattleUiController.Container.MainCamera);
            _progressBar.Show(new FollowTransformTarget(_character.CharacterContainer.Transfrom, true), Action.Description.EndTime - Action.Description.WaitTime, 1f, Vector3.up * 160f);
        }

        // PORTED_RVA: 0x4658a24
        private void OnExit()
        {
            _character.CharacterContainer.AnimatorController.StopActionStance(true);
            _character.CharacterContainer.AnimatorController.ActivateWeapon(false);
            ProgressBarDetach();
            _currentAnimation = _exitAnimation;
            _character.InstantSetRotation(_character.CharacterContainer.Transfrom.rotation * Quaternion.Euler(0f, 180f, 0f));
            _toilet.DoorController.OnUse();
            Manager.SoundManager.PlaySound(_doorSound);
        }

        // PORTED_RVA: 0x4658bc0
        protected void ProgressBarDetach()
        {
            if (_progressBar != null && _progressBar.IsPlaing)
            {
                _progressBar.Dispose();
                _progressBar = null;
            }
        }

        // PORTED_RVA: 0x4658c60
        private void OnUpdate(double obj)
        {
            if (_currentAnimation == null)
            {
                return;
            }

            float t = Mathf.Clamp01(_currentAnimation.Evaluate(Action.CurrentTime));
            Vector3 position = Vector3.Lerp(_enterPosition, _enterPosition + _direction, t);
            if (Physics.Raycast(position + Vector3.up, Vector3.down, out RaycastHit hitInfo, 2f, LayerMask.GetMask("Ground")))
            {
                position = hitInfo.point;
            }

            _character.CharacterContainer.Transfrom.position = position;
        }

        // PORTED_RVA: 0x4658eb0
        protected override void OnActionComplete(ILocationAction action)
        {
            _character.CharacterContainer.AnimatorController.ActivateWeapon(true);
            ProgressBarDetach();
            _currentAnimation = null;
        }

        // PORTED_RVA: 0x46585fc
        private void Attach()
        {
            Action.OnEnter += OnEnter;
            Action.OnWait += OnWait;
            Action.OnExit += OnExit;
            Action.OnUpdate += OnUpdate;
        }

        // PORTED_RVA: 0x4658efc
        private void Detach()
        {
            Action.OnEnter -= OnEnter;
            Action.OnWait -= OnWait;
            Action.OnExit -= OnExit;
            Action.OnUpdate -= OnUpdate;
        }

        // PORTED_RVA: 0x465908c
        protected override void OnDispose()
        {
            Detach();
            ProgressBarDetach();
            base.OnDispose();
        }
    }
}
