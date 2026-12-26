// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.UseHideoutLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.LootObjects;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class UseHideoutLocationActionView : LocationActionView<UseHideoutLocationAction, UseHideoutLocationActionViewDescription>
    {
        private Vector3 _stayPosition;
        private Vector3 _enterPosition;
        private readonly int _layerMask;
        private ITriggerComponentDescription _useTrigger;
        private LootChestProgressBarController _progressBar;
        private readonly LocationObjectModel _target;
        private readonly CharacterController _character;
        private AnimationCurve _currentAnimation;
        private readonly AnimationCurve _exitAnimation;
        private readonly AnimationCurve _enterAnimation;

        // PORTED_RVA: 0x465f768
        public UseHideoutLocationActionView(GameManager manager, BattleController battleController, UseHideoutLocationAction action)
            : base(manager, battleController, action)
        {
            _layerMask = LayerMask.GetMask("Ground");
            _character = BattleController.Characters[Action.OwnerCharacter];
            _target = (LocationObjectModel)Action.Target;
            _enterAnimation = Manager.References.CurveReferences.GetByKey(ViewDescription.EnterAnimation);
            _exitAnimation = Manager.References.CurveReferences.GetByKey(ViewDescription.ExitAnimation);
        }

        // PORTED_RVA: 0x465fa30
        protected override void OnInit()
        {
            Attach();
            _useTrigger = _target.Description.Components.Get<ITriggerComponentDescription>("use_trigger");
            _enterPosition = Action.OwnerCharacter.Position;
            Transform targetTransform = BattleController.LocationController.ObjectsCollection.GetLyingLocationObjectPair(_target).Key.transform;
            _stayPosition = targetTransform.TransformPoint(_target.Description.Components.Get<Vector3ObjectComponentDescription>("stay_position").GetVector3());
        }

        // PORTED_RVA: 0x465fd3c
        private void OnEnter()
        {
            _character.CharacterContainer.AnimatorController.ActivateWeapon(false);
            _character.CharacterContainer.AnimatorController.EnterToilet();
            _currentAnimation = _enterAnimation;
            _useTrigger.SetTrigger(BattleController.Location, _target, true);
            Manager.SoundManager.PlaySound(ViewDescription.Sound);
        }

        // PORTED_RVA: 0x465fe88
        private void OnWait()
        {
            _currentAnimation = null;
            if (!Action.Description.AutoExit)
            {
                return;
            }

            _progressBar = Manager.CacheManager.Take<LootChestProgressBarController>(CacheType.Object, "loot_progress_bar");
            _progressBar.Init(Manager.CacheManager, Manager.Player.TsNow, BattleController.BattleUiController.MainCanvas, BattleController.BattleUiController.Container.MainCamera);
            _progressBar.Show(new FollowTransformTarget(_character.CharacterContainer.Transfrom, true), Action.Description.EndTime - Action.Description.WaitTime, 1f, Vector3.up * 160f);
        }

        // PORTED_RVA: 0x46600a8
        private void OnExit()
        {
            _character.CharacterContainer.AnimatorController.StopActionStance(true);
            _character.CharacterContainer.AnimatorController.ActivateWeapon(false);
            ProgressBarDetach();
            _currentAnimation = _exitAnimation;
            _character.InstantSetRotation(_character.CharacterContainer.Transfrom.rotation * Quaternion.Euler(0f, 180f, 0f));
            _useTrigger.SetTrigger(BattleController.Location, _target, false);
            Manager.SoundManager.PlaySound(ViewDescription.Sound);
        }

        // PORTED_RVA: 0x46602ec
        private void ProgressBarDetach()
        {
            if (_progressBar != null && _progressBar.IsPlaing)
            {
                _progressBar.Dispose();
                _progressBar = null;
            }
        }

        // PORTED_RVA: 0x466038c
        private void OnUpdate(double obj)
        {
            if (_currentAnimation == null)
            {
                return;
            }

            float t = Mathf.Clamp01(_currentAnimation.Evaluate(Action.CurrentTime));
            Vector3 position = Vector3.Lerp(_enterPosition, _stayPosition, t);
            if (Physics.Raycast(position + Vector3.up, Vector3.down, out RaycastHit hitInfo, 2f, _layerMask))
            {
                position = hitInfo.point;
            }

            _character.CharacterContainer.Transfrom.position = position;
        }

        // PORTED_RVA: 0x466055c
        protected override void OnActionComplete(ILocationAction action)
        {
            _character.CharacterContainer.AnimatorController.ActivateWeapon(true);
            ProgressBarDetach();
            _currentAnimation = null;
        }

        // PORTED_RVA: 0x465fbac
        private void Attach()
        {
            Action.OnEnter += OnEnter;
            Action.OnWait += OnWait;
            Action.OnExit += OnExit;
            Action.OnUpdate += OnUpdate;
        }

        // PORTED_RVA: 0x46605a8
        private void Detach()
        {
            Action.OnEnter -= OnEnter;
            Action.OnWait -= OnWait;
            Action.OnExit -= OnExit;
            Action.OnUpdate -= OnUpdate;
        }

        // PORTED_RVA: 0x4660738
        protected override void OnDispose()
        {
            Detach();
            ProgressBarDetach();
            base.OnDispose();
        }
    }
}
