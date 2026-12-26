// PORTED_CLASS: Assets.Core.Game.Battle.Location.BunkerLiftController
using System;
using System.Collections;
using Assets.Core.Any.NotifyHud;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.CodeLocations;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location
{
    public class BunkerLiftController : ControllerBase, IUseTargetController, ITargetController, ILocationObjectTargetController
    {
        public BunkerLiftContainer Container;
        private GameManager _manager;
        private BattleController _battleController;
        private CodeLocation _codeLocation;
        private int _animatorOpenState;
        private int _animatorStuckState;
        private SimpleLocationObject _locationObject;
        private LocationObjectController _locationObjectController;
        private ActualProperty<Vector3> _actualPosition;
        private ActualProperty<Bounds> _actualBounds;

        // PORTED_RVA: 0x4ab893c
        public event Action<ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4ab8934
        public ILocationObject LocationObject => _locationObject;

        // PORTED_RVA: 0x4ab8aec
        public bool IsLowDevice => Container.Requirement == LiftRequirement.Device && !SystemRequirementHelper.BunkerValidate();

        // PORTED_RVA: 0x4ab96c0
        public float Radius => Container.Radius;

        // PORTED_RVA: 0x4ab96d8
        public string ControllerTag => "bunker_lift";

        // PORTED_RVA: 0x4ab9718
        public Transform Transform => Container.Transform;

        // PORTED_RVA: 0x4ab9730
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4ab925c
        public Collider Collider => Container.Collider;

        // PORTED_RVA: 0x4ab9740
        public CodeLocation CodeLocation => _codeLocation;

        // PORTED_RVA: 0x4ab8be0
        public Animator Animator => Container.Animator;

        // PORTED_RVA: 0x4ab948c
        public ParticleSystem OpenSfx => Container.OpenSfx;

        // PORTED_RVA: 0x4ab93cc
        public ParticleSystem StuckSfx => Container.StuckSfx;

        // PORTED_RVA: 0x4ab9748
        public float StuckShakeDelay => Container.StuckShakeDelay;

        // PORTED_RVA: 0x4ab9760
        public Transform TargetTransform => Container.TargetTransform;

        // PORTED_RVA: 0x4ab8a9c
        public bool CheckUse(CharacterModel model = default)
        {
            switch (Container.Requirement)
            {
                case LiftRequirement.True:
                case LiftRequirement.Device:
                    return true;
                case LiftRequirement.Code:
                    return _codeLocation.CheckUnlocked();
                default:
                    return false;
            }
        }

        // PORTED_RVA: 0x4ab8b28
        private void OnCodeLocationUnlocked(bool unlock)
        {
            if (Animator != null && Container.Requirement == LiftRequirement.Code && unlock)
            {
                PlayAnimatedLift();
                StartCoroutine(RunShake());
            }
        }

        // PORTED_RVA: 0x4ab8c8c
        public void Init(GameManager manager, BattleController battleController)
        {
            _manager = manager;
            _battleController = battleController;
            _codeLocation = _manager.Player.GlobalMapMovement.CodeLocationsCollection.Dictionary[Container.CodeLocationId];
            _codeLocation.OnUnlocked += OnCodeLocationUnlocked;
            _animatorOpenState = Animator.StringToHash("Open");
            _animatorStuckState = Animator.StringToHash("Stuck");
            _locationObject = new SimpleLocationObject(Container.LocationObjectId);
            _locationObject.SetBounds(Collider.bounds);
            _locationObject.SetAsPrimitiveProperty("entrance_point_id", Container.EntrancePointId);
            _locationObject.SetAsPrimitiveProperty("level_indexes", Container.LevelIndexes);
            _locationObject.SetAsPrimitiveProperty("lift_requirement", Container.Requirement);
            _locationObject.SetAsPrimitiveProperty("code_location", Container.CodeLocationId);
            _actualPosition = _locationObject.GetProperty<ActualProperty<Vector3>>("position");
            _actualPosition.UpdateProperty += OnUpdatePosition;
            _actualBounds = _locationObject.GetProperty<ActualProperty<Bounds>>("bounds");
            _actualBounds.UpdateProperty += OnUpdateBounds;
            _locationObjectController = new LocationObjectController(_locationObject, battleController.BattleContext);
            _locationObjectController.Init();
            if (Animator != null && (IsLowDevice || (Container.Requirement == LiftRequirement.Code && _codeLocation.CheckUnlocked())))
            {
                PlayAnimatedLift();
            }
            IsInitialized = true;
        }

        // PORTED_RVA: 0x4ab9274
        private Bounds OnUpdateBounds()
        {
            return Collider.bounds;
        }

        // PORTED_RVA: 0x4ab92bc
        protected virtual Vector3 OnUpdatePosition()
        {
            return Container.Transform.position;
        }

        // PORTED_RVA: 0x4ab92e0
        private void PlayStuckLift()
        {
            Animator.SetTrigger(_animatorStuckState);
            if (StuckSfx != null)
            {
                StuckSfx.Play(true);
            }
            _manager.SoundManager.PlaySound("sounds/other/open_bunker_alpha_stuck", Container.Transform);
        }

        // PORTED_RVA: 0x4ab93e4
        private void PlayOpenLift()
        {
            Animator.SetTrigger(_animatorOpenState);
            OpenSfx.Play(true);
            _manager.SoundManager.PlaySound("sounds/other/open_bunker_alpha", Container.Transform);
        }

        // PORTED_RVA: 0x4ab8bf8
        private void PlayAnimatedLift()
        {
            if (IsLowDevice)
            {
                PlayStuckLift();
            }
            else
            {
                PlayOpenLift();
            }
        }

        // PORTED_RVA: 0x4ab8c20
        private IEnumerator RunShake()
        {
            _manager.ModelView.CameraModelView.Shake(default);
            if (IsLowDevice)
            {
                yield return new WaitForSeconds(Container.StuckShakeDelay);
                _manager.ModelView.CameraModelView.Shake(default);
                yield return new WaitForSeconds(0.3f);
                _battleController.BattleUiController.Speech(_battleController.Characters[_battleController.Character].CachedTransform, NotifyHudType.Bad, NotifyHudPriority.Great, "bunker_terminal_weak_power_speech", 5f, 2f);
            }
        }

        // PORTED_RVA: 0x4ab94cc
        public override void Dispose()
        {
            IsInitialized = false;
            if (_actualPosition != null)
            {
                _actualPosition.UpdateProperty -= OnUpdatePosition;
            }
            if (_actualBounds != null)
            {
                _actualBounds.UpdateProperty -= OnUpdateBounds;
            }
            _locationObjectController.Dispose();
            _codeLocation.OnUnlocked -= OnCodeLocationUnlocked;
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4ab9778
        public BunkerLiftController()
        {
        }
    }
}
