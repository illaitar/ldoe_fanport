// PORTED_CLASS: Assets.Core.Game.Battle.Character.CharacterAnimatorController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Battle.Equipment;
using Assets.Core.Game.Battle.Location.ThrowableItems;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using Assets.Core.Models.Avatar.View;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.DragBoxObjects.Views;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Tool;
using Assets.Core.Models.Weapon.Views;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Game.Battle.Character
{
    public class CharacterAnimatorController : MonoBehaviour
    {
        public CharacterContainer CharacterContainer;
        [Space]
        public bool RigActive;
        public GameObject RigObject;
        public Transform SpineTransform;
        public Transform RightHandTransform;
        public Transform RightPalmTransform;
        public Transform DragBoxTransform;
        public List<Transform> DragBoxSlotTransforms = new List<Transform>();
        public Transform LeftHandTransform;
        public Transform LeftPalmTransform;
        public Transform BackTransform;
        public Transform LeftLegTransform;
        public Transform CustomBackpackTransform;
        public GameObject CutLimbsContainer;
        [Space]
        public int ControlledRagdollCount = 11;
        public List<Rigidbody> Ragdoll = new List<Rigidbody>();
        public List<CharacterRagdollLimb> Limbs = new List<CharacterRagdollLimb>();
        [Space]
        public bool UpdateAnimatorSpeed = true;
        private const float RagdollFreezeTime = 7f;
        private const float TakeBoxAnimationDelay = 0.7f;
        private const float OutOfCameraCullingResumeTimeout = 5f;
        private float _moveSpeed = 1f;
        private float _moveRotation;
        private float _bootsSpeed = 1f;
        private float _attackSpeed = 1f;
        private float _gatherSpeed = 1f;
        private int _currentActionParam;
        private bool _outOfCameraCullingEnabled;
        private bool _outOfCameraCullingSuspended;
        private int _outOfCameraCullingPendingTrigger;
        private int _outOfCameraCullingSuspendFrame;
        private float _outOfCameraCullingSuspendTime;
        private bool _ragdollEnabled;
        private bool _ragdollFreezed;
        private bool _ragdollIgnoresObstacles;
        private float _ragdollTimer;
        private int _obstacleLayerMask;
        private bool _enableLookAtTarget;
        private int? _throwingLayerIndex = 0;
        private Transform _leftHand0TransformIK;
        private Transform _leftHand1TransformIK;
        private Transform _rightHand0TransformIK;
        private Transform _rightHand1TransformIK;
        private bool _isIKRotate;
        private ISoundUnit _toolWorkSound;
        private Vector3 _hitVector = Vector3.zero;
        private Vector3 _hitVectorLerp = Vector3.zero;
        private bool _blueprintEnabled;
        private bool _blueprintDisable;
        private float _blueprintDisableTimer;
        private Vector3 lookAtTargetPositionCurrent;
        private int _moveModeNormal;
        private int _moveModeSneak;
        private Vector3 _gyroGravityOrigin;
        private bool _isPissingSimple;
        private float _isPissingSimpleTimer;
        private bool _isPissing;
        private float _pissPowerOrigin;
        private bool _draggingABox;
        private int _currentBowAction;
        private HashSet<int> _actuallyExistingIntParameters = new HashSet<int>();
        private Dictionary<string, SfxInstanceController> _ricochetSfxs = new Dictionary<string, SfxInstanceController>();
        private int _paramMoveSpeed;
        private int _paramMoveRotation;
        private int _paramMoveMode;
        private int _paramBootsSpeed;
        private int _paramRotation;
        private int _paramActionAttackMeleeFists;
        private int _paramActionAttackMeleeOneHand;
        private int _paramActionAttackMeleeTwoHands;
        private int _paramActionAttackRangePistol;
        private int _paramActionAttackRangeRifle;
        private int _paramActionAttackRifleButt;
        private int _paramActionAttackRangeShotgun;
        private int _paramActionAttackRangeHarpoon;
        private int _paramActionAttackRangeWinchester;
        private int _paramActionAttackHeavy;
        private int _paramActionAttackMinigun;
        private int _paramActionAttackChainsaw;
        private int _paramActionAttackDualPistols;
        private int _paramActionEmotion;
        private int _paramActionGatherHands;
        private int _paramActionGatherHatchet;
        private int _paramActionGatherPickaxe;
        private int _paramActionGatherC4;
        private int _paramActionDrill;
        private int _paramActionChainsaw;
        private int _paramActionStartSaw;
        private int _paramActionUseScheme;
        private int _paramActionUseContainer;
        private int _paramActionPiss;
        private int _paramActionTakeShower;
        private int _paramActionTerminal;
        private int _paramActionStop;
        private int _paramActionProcessStop;
        private int _paramActionProcess;
        private int _paramActionSpeed;
        private int _paramActionIndex;
        private int _paramLeftHand0WeightIK;
        private int _paramLeftHand1WeightIK;
        private int _paramRightHand0WeightIK;
        private int _paramRightHand1WeightIK;
        private int _paramOpen;
        private int _paramActionAttackBowStart;
        private int _paramActionAttackCrossbowStart;
        private int _paramActionAttackBowFire;
        private int _paramActionAttackBowOvercharged;
        private int _paramActionDig;
        private int _paramActionGatherDig;
        private int _paramClose;
        private int _placeTankHeart;
        private int _paramRoll;
        private int _paramAttackSpecial;
        private int _paramActionFishingMinigame;
        private int _paramGetOnBikeLeftSide;
        private int _paramGetOnBikeRightSide;
        private int _paramGetOffBikeLeftSide;
        private int _pushBike;
        private int _endPushBike;
        private int _paramGetOffBikeRightSide;
        private int _paramRideIdle;
        private int _stateMovementFree;
        private int _paramPush;
        private int _paramInstantPush;
        private int _layerBikeWeaponAiming;
        private int _paramAimAngle;
        private int _paramPrepareToThrowItem;
        private int _paramReadyToThrowItem;
        private int _paramThrowItem;
        private int _paramSneakThrowItem;
        private int _paramCancelThrowItem;
        private int _paramThrowDistance;
        private int _paramActionFishing;
        private int _paramActionFishingEnd;
        private int _paramActionMissNibbling;
        private int _fishingX;
        private int _fishingY;
        private int _paramEnterToilet;
        private int _paramThrowStartedOrCancelled;
        private int _paramActionSetMine;
        private int _paramActionAttackShotgunWithShield;
        private int _stateTagActionIdle;
        private int _stateTagActionProcess;
        private int _stateActionGatherBox;
        private int _stateActiondropBox;
        private int _parameterRideSlow;
        private int _parameterRideDirection;
        private int _parameterHit;
        private int _parameterHitDirection;
        private int _parameterBikeRideHit;
        private int _paramActionRecoil;
        private int _paramActionCrackDoor;
        private GameManager _manager;
        private EquipmentController _weaponController;
        private EquipmentController _toolController;
        private readonly Dictionary<int, DragBoxEquipmentController> _dragBoxControllers = new Dictionary<int, DragBoxEquipmentController>();
        private readonly Dictionary<int, string> _dragBoxKeys = new Dictionary<int, string>();
        private ThrowableItemController _throwableItemController;
        private int _uiLayer;
        private int _dynamicLayer;
        private Vector3 _lookAtTargetPosition;
        private string _weaponKey;
        private string _toolKey;
        private bool _pissMode;
        private bool _sneakMode;
        private bool _coldMode;
        private Quaternion _gyroGravity;
        private int _countRefill;
        private bool _hitPlayed;
        private bool _rideSlow;
        private bool _isActive;
        private CharacterGender _gender;
        private Transform _cashedIk;
        private bool _canDrawTrail;
        protected CharacterModel CharacterModel;
        private AvatarViewDescription _avatarViewDescription;

        // PORTED_RVA: 0x4b96c38
        // PORTED_RVA: 0x4b96cd4
        public event Action OnRagdollFreezed;

        // PORTED_RVA: 0x4b96d70
        public bool IsLookAtTarget => _enableLookAtTarget;

        // PORTED_RVA: 0x4b96d78
        public Animator Animator => CharacterContainer.Animator;

        // PORTED_RVA: 0x4b96d90
        public bool IsWeaponControllerActivated => _weaponController != null && _weaponController.Inited;

        // PORTED_RVA: 0x4b96e18
        public WeaponContainer WeaponContainer => _weaponController.WeaponContainer;

        // PORTED_RVA: 0x4b96e30
        public bool RagdollFreezed => _ragdollFreezed;

        // PORTED_RVA: 0x4b96e38
        // PORTED_RVA: 0x4b96e50
        public bool SitOnBike
        {
            get => CharacterModel.SitOnBike;
            private set
            {
                SwitchAnimatorController(value ? CharacterContainer.BikeAnimatorController : CharacterContainer.CommonAnimatorController);
                UpdateMovementMode();
                _layerBikeWeaponAiming = CharacterContainer.Animator.GetLayerIndex("WeaponAiming");
                CharacterModel.SitOnBike = value;
            }
        }

        // PORTED_RVA: 0x4b970b4
        private static float Delta => Time.deltaTime * 60f;

        // PORTED_RVA: 0x4b970d4
        public EquipmentController CurrentWeapon => _weaponController;

        // PORTED_RVA: 0x4b970dc
        public ThrowableItemController ThrowableItem => _throwableItemController;

        // PORTED_RVA: 0x4b9cb6c
        protected virtual bool NeedClearLastAction => true;

        // PORTED_RVA: 0x4b970e4
        public void Init(LoadManager loadManager, CharacterModel characterModel, AvatarViewDescription avatarViewDescription, CharacterGender gender = CharacterGender.Male)
        {
            _avatarViewDescription = avatarViewDescription;
            string animatorId = _avatarViewDescription.GetAnimatorId(characterModel.Context.Player);
            if (!string.IsNullOrEmpty(animatorId))
            {
                RuntimeAnimatorController runtimeAnimatorController = loadManager.GetLoader(LoaderType.Other).Get<RuntimeAnimatorController>(animatorId);
                SwitchAnimatorController(runtimeAnimatorController);
            }

            Init(characterModel, gender);
        }

        // PORTED_RVA: 0x4b971d0
        public void Init(CharacterModel characterModel, CharacterGender gender = CharacterGender.Male)
        {
            _manager = GameManager.Instance;
            CharacterModel = characterModel;
            _gender = gender;
            foreach (CharacterRagdollLimb limb in Limbs)
            {
                limb.Init(CutLimbsContainer != null ? CutLimbsContainer.transform : CharacterContainer.Transfrom);
            }

            SetRagdoll(false, (DeathAnimationView)null);
            PrepareValues();
            if (CharacterContainer.BlueprintAnimator != null)
            {
                CharacterContainer.BlueprintObject.SetSafeActive(false);
            }

            _rideSlow = true;
            SetMoveModes(0, 4);
        }

        // PORTED_RVA: 0x4b98ac8
        private int GetThrowingLayerIndex()
        {
            if (!_throwingLayerIndex.HasValue && CharacterContainer.Animator.isActiveAndEnabled)
            {
                _throwingLayerIndex = CharacterContainer.Animator.GetLayerIndex("Throwing");
            }

            return _throwingLayerIndex.GetValueOrDefault();
        }

        // PORTED_RVA: 0x4b97bd8
        private void PrepareValues()
        {
            _paramMoveSpeed = Animator.StringToHash("MoveSpeed");
            _paramMoveRotation = Animator.StringToHash("MoveRotation");
            _paramMoveMode = Animator.StringToHash("MoveMode");
            _paramBootsSpeed = Animator.StringToHash("BootsSpeed");
            _paramRotation = Animator.StringToHash("Rotation");
            _paramActionAttackMeleeFists = Animator.StringToHash("ActionAttackMeleeFists");
            _paramActionAttackMeleeOneHand = Animator.StringToHash("ActionAttackMeleeOneHand");
            _paramActionAttackMeleeTwoHands = Animator.StringToHash("ActionAttackMeleeTwoHands");
            _paramActionAttackRangePistol = Animator.StringToHash("ActionAttackRangePistol");
            _paramActionAttackRangeRifle = Animator.StringToHash("ActionAttackRangeRifle");
            _paramActionAttackRifleButt = Animator.StringToHash("ActionAttackRifleButt");
            _paramActionAttackRangeShotgun = Animator.StringToHash("ActionAttackRangeShotgun");
            _paramActionAttackRangeHarpoon = Animator.StringToHash("ActionAttackRangeHarpoon");
            _paramActionAttackRangeWinchester = Animator.StringToHash("ActionAttackRangeWinchester");
            _paramActionAttackHeavy = Animator.StringToHash("ActionAttackHeavy");
            _paramActionAttackMinigun = Animator.StringToHash("ActionAttackMinigun");
            _paramActionAttackChainsaw = Animator.StringToHash("ActionAttackChainsaw");
            _paramActionCrackDoor = Animator.StringToHash("ActionCrackDoor");
            _paramActionAttackDualPistols = Animator.StringToHash("ActionAttackRangeDual");
            _paramActionEmotion = Animator.StringToHash("ActionEmotion");
            _paramActionGatherHands = Animator.StringToHash("ActionGatherHands");
            _paramActionGatherHatchet = Animator.StringToHash("ActionGatherHatchet");
            _paramActionGatherPickaxe = Animator.StringToHash("ActionGatherPickaxe");
            _paramActionGatherC4 = Animator.StringToHash("ActionPlantC4");
            _paramActionDrill = Animator.StringToHash("ActionDrill");
            _paramActionChainsaw = Animator.StringToHash("ActionChainsaw");
            _paramActionStartSaw = Animator.StringToHash("StartSaw");
            _paramActionUseScheme = Animator.StringToHash("ActionUseScheme");
            _paramActionUseContainer = Animator.StringToHash("ActionUseContainer");
            _paramActionPiss = Animator.StringToHash("ActionPiss");
            _paramActionTakeShower = Animator.StringToHash("ActionTakeShower");
            _paramActionTerminal = Animator.StringToHash("ActionTerminal");
            _paramActionStop = Animator.StringToHash("ActionStop");
            _paramActionProcessStop = Animator.StringToHash("ActionProcessStop");
            _paramActionProcess = Animator.StringToHash("ActionProcess");
            _paramActionSpeed = Animator.StringToHash("ActionSpeed");
            _paramActionIndex = Animator.StringToHash("ActionIndex");
            _paramLeftHand0WeightIK = Animator.StringToHash("LeftHand0WeightIK");
            _paramLeftHand1WeightIK = Animator.StringToHash("LeftHand1WeightIK");
            _paramRightHand0WeightIK = Animator.StringToHash("RightHand0WeightIK");
            _paramRightHand1WeightIK = Animator.StringToHash("RightHand1WeightIK");
            _paramOpen = Animator.StringToHash("Open");
            _paramClose = Animator.StringToHash("Close");
            _uiLayer = LayerMask.NameToLayer("UI");
            _obstacleLayerMask = LayerMask.GetMask("Obstacle");
            _paramActionAttackBowStart = Animator.StringToHash("ActionAttackBowStart");
            _paramActionAttackCrossbowStart = Animator.StringToHash("ActionAttackCrossbowStart");
            _paramActionAttackBowFire = Animator.StringToHash("ActionAttackBowFire");
            _paramActionAttackBowOvercharged = Animator.StringToHash("ActionAttackBowOvercharged");
            _paramActionDig = Animator.StringToHash("ActionDig");
            _paramActionGatherDig = Animator.StringToHash("ActionGatherShovel");
            _dynamicLayer = LayerMask.NameToLayer("ShadowCasterDynamic");
            _placeTankHeart = Animator.StringToHash("ActionHordeHeart");
            _paramRoll = Animator.StringToHash("ActionRoll");
            _paramAttackSpecial = Animator.StringToHash("AttackSpecial");
            _paramGetOffBikeLeftSide = Animator.StringToHash("GetOffBikeLeftSide");
            _paramGetOffBikeRightSide = Animator.StringToHash("GetOffBikeRightSide");
            _paramGetOnBikeLeftSide = Animator.StringToHash("GetOnBikeLeftSide");
            _paramGetOnBikeRightSide = Animator.StringToHash("GetOnBikeRightSide");
            _pushBike = Animator.StringToHash("BikePush");
            _endPushBike = Animator.StringToHash("BikeStop");
            _paramRideIdle = Animator.StringToHash("RideIdle");
            _stateMovementFree = Animator.StringToHash("MovementFree");
            _paramPush = Animator.StringToHash("Push");
            _paramInstantPush = Animator.StringToHash("InstantPush");
            _paramAimAngle = Animator.StringToHash("AimAngle");
            _paramThrowItem = Animator.StringToHash("ThrowItem");
            _paramSneakThrowItem = Animator.StringToHash("SneakThrowItem");
            _paramActionSetMine = Animator.StringToHash("ActionSetMine");
            _paramPrepareToThrowItem = Animator.StringToHash("PrepareToThrowItem");
            _paramReadyToThrowItem = Animator.StringToHash("ReadyToThrowItem");
            _paramCancelThrowItem = Animator.StringToHash("CancelThrowItem");
            _paramThrowDistance = Animator.StringToHash("ThrowDistance");
            _paramThrowStartedOrCancelled = Animator.StringToHash("ThrowStartedOrCancelled");
            _paramActionFishing = Animator.StringToHash("ActionFishing");
            _fishingX = Animator.StringToHash("FishingX");
            _fishingY = Animator.StringToHash("FishingY");
            _paramActionFishingEnd = Animator.StringToHash("ActionFishingEnd");
            _paramActionFishingMinigame = Animator.StringToHash("ActionFishingMiniGame");
            _paramEnterToilet = Animator.StringToHash("ActionToilet");
            _paramActionMissNibbling = Animator.StringToHash("ActionMissNibbling");
            _paramActionAttackShotgunWithShield = Animator.StringToHash("ActionAttackShotgunWithShield");
            _stateTagActionIdle = Animator.StringToHash("ActionIdle");
            _stateTagActionProcess = Animator.StringToHash("ActionProcess");
            _stateActionGatherBox = Animator.StringToHash("ActionPickObject");
            _stateActiondropBox = Animator.StringToHash("ActionDropObject");
            _parameterRideSlow = Animator.StringToHash("RideSlow");
            _parameterRideDirection = Animator.StringToHash("RideDirection");
            _parameterHit = Animator.StringToHash("BikeHit");
            _parameterHitDirection = Animator.StringToHash("HitDirection");
            _parameterBikeRideHit = Animator.StringToHash("BikeRideHit");
            _paramActionRecoil = Animator.StringToHash("ActionRecoil");
        }

        // PORTED_RVA: 0x4b98b98
        public void LateUpdate()
        {
            UpdateOutOfCameraCulling();
            UpdatePissSimple();
            if (_ragdollEnabled)
            {
                if (!_ragdollFreezed)
                {
                    if (_ragdollTimer <= 0f)
                    {
                        SetRigActive(false);
                        if (CutLimbsContainer != null)
                        {
                            CutLimbsContainer.SetActive(false);
                        }

                        _ragdollFreezed = true;
                        CallRagdollFreezed();
                    }
                    else
                    {
                        _ragdollTimer -= Time.deltaTime;
                    }
                }

                return;
            }

            _hitVector = Vector3.MoveTowards(_hitVector, Vector3.zero, Delta * 2f);
            _hitVectorLerp = Vector3.Lerp(_hitVectorLerp, _hitVector, Delta * 0.3f);
            if (SpineTransform != null && _hitVectorLerp.sqrMagnitude > 0.01f)
            {
                SpineTransform.Rotate(_hitVectorLerp);
            }

            if (_blueprintDisable)
            {
                if (_blueprintDisableTimer <= 0f)
                {
                    if (CharacterContainer.BlueprintObject != null)
                    {
                        CharacterContainer.BlueprintObject.SetSafeActive(false);
                    }

                    _blueprintDisable = false;
                }

                _blueprintDisableTimer -= Time.deltaTime;
            }
        }

        // PORTED_RVA: 0x4b991c8
        public void EnableOutOfCameraCulling(float boundsPadding)
        {
            if (CharacterContainer.Animator == null || _outOfCameraCullingEnabled)
            {
                return;
            }

            _outOfCameraCullingEnabled = true;
            if (CharacterContainer.Animator.cullingMode != AnimatorCullingMode.CullCompletely)
            {
                CharacterContainer.Animator.cullingMode = AnimatorCullingMode.CullCompletely;
                ExpandRenderersBounds(boundsPadding);
            }

            SuspendOutOfCameraCulling();
        }

        // PORTED_RVA: 0x4b992b8
        private void ExpandRenderersBounds(float boundsPadding)
        {
            if (boundsPadding <= 0f || CharacterContainer.Renderers == null)
            {
                return;
            }

            foreach (Renderer renderer in CharacterContainer.Renderers)
            {
                if (renderer is SkinnedMeshRenderer skinnedMeshRenderer)
                {
                    Bounds localBounds = skinnedMeshRenderer.localBounds;
                    localBounds.Expand(boundsPadding * 2f);
                    skinnedMeshRenderer.localBounds = localBounds;
                }
            }
        }

        // PORTED_RVA: 0x4b994a0
        protected void SuspendOutOfCameraCulling(int trigger = 0)
        {
            if (!_outOfCameraCullingEnabled)
            {
                return;
            }

            if (trigger != 0)
            {
                _outOfCameraCullingPendingTrigger = trigger;
            }

            _outOfCameraCullingSuspendFrame = Time.frameCount;
            _outOfCameraCullingSuspendTime = Time.time;
            if (!_outOfCameraCullingSuspended)
            {
                _outOfCameraCullingSuspended = true;
                CharacterContainer.Animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
            }
        }

        // PORTED_RVA: 0x4b98f0c
        private void UpdateOutOfCameraCulling()
        {
            if (!_outOfCameraCullingSuspended || Time.frameCount - _outOfCameraCullingSuspendFrame < 2)
            {
                return;
            }

            if (CharacterContainer.Animator == null || !CharacterContainer.Animator.isActiveAndEnabled)
            {
                return;
            }

            if (Time.time - _outOfCameraCullingSuspendTime < OutOfCameraCullingResumeTimeout)
            {
                if (CharacterContainer.Animator.IsInTransition(0))
                {
                    return;
                }

                if (!CharacterContainer.Animator.GetCurrentAnimatorStateInfo(0).loop)
                {
                    return;
                }

                if (_outOfCameraCullingPendingTrigger != 0 &&
                    GetActuallyExistingIntParameters().Contains(_outOfCameraCullingPendingTrigger) &&
                    CharacterContainer.Animator.GetBool(_outOfCameraCullingPendingTrigger))
                {
                    return;
                }
            }

            _outOfCameraCullingSuspended = false;
            _outOfCameraCullingPendingTrigger = 0;
            CharacterContainer.Animator.cullingMode = AnimatorCullingMode.CullCompletely;
        }

        // PORTED_RVA: 0x4b99668
        public void SetGlobalLookAngle(Vector3 globalLookAngle)
        {
            _lookAtTargetPosition = Quaternion.Inverse(CharacterContainer.Transfrom.rotation) * Quaternion.Euler(globalLookAngle) * (Vector3.forward * 10f);
            _enableLookAtTarget = true;
        }

        // PORTED_RVA: 0x4b99810
        public void ResetGlobalLoogAngle()
        {
            _enableLookAtTarget = false;
        }

        // PORTED_RVA: 0x4b991ac
        private void CallRagdollFreezed()
        {
            OnRagdollFreezed?.Invoke();
        }

        // PORTED_RVA: 0x4b99818
        public void SetAsElite(Color32 rimColor)
        {
            CharacterContainer.MeshRenderer.sharedMaterial = CharacterContainer.EliteMaterial;
            CharacterContainer.MeshRenderer.sharedMaterial.SetColor("_RimColor", rimColor);
        }

        // PORTED_RVA: 0x4b998d8
        public void SetColdMode(bool coldMode)
        {
            _coldMode = coldMode;
            if (coldMode)
            {
                StopActionStance();
            }

            ActivateWeapon(!_coldMode && !CharacterModel.SitOnBike);
            ActivateTool(!_coldMode);
            UpdateMovementMode();
        }

        // PORTED_RVA: 0x4b99f1c
        public void SetPissMode(bool pissMode)
        {
            if (pissMode)
            {
                StopActionStance();
            }

            _pissMode = pissMode;
            UpdateMovementMode();
        }

        // PORTED_RVA: 0x4b99f54
        public void SetSneakMode(bool sneakMode)
        {
            if (sneakMode)
            {
                StopActionStance();
            }

            _sneakMode = sneakMode;
            UpdateMovementMode();
        }

        // PORTED_RVA: 0x4b99f8c
        // PORTED_RVA: 0x4ba185c
        public async IAwaiter<Unit> SetWeaponAsync(string key, CharacterController characterController = null, IInventoryStack stack = null, bool isUi = false, int countRefill = 0, bool updateActionStance = true, SimpleCancellationToken cancellationToken = null)
        {
            _countRefill = countRefill;
            if (updateActionStance)
            {
                StopActionStance();
            }

            bool isActive = !CharacterModel.SitOnBike ||
                            CharacterModel.Transport == null ||
                            CharacterModel.Weapon.CanAttackFromBike ||
                            !_manager.EntityContext.Player.GlobalMapMovement.IsInsideLocation;

            if (_weaponKey == key && _isActive == isActive)
            {
                SetWeaponIK();
                return Unit.unit;
            }

            _weaponKey = key;
            _isActive = isActive;
            UnsetWeapon();

            if (!string.IsNullOrEmpty(key))
            {
                if (!_manager.CacheManager.Contains(CacheType.Object, key))
                {
                    AnalyticsManager.TrackClientError("error_id_56_null_weapon_key_" + key, string.Empty);
                }

                if (_manager.CacheManager.HasFreeItems(CacheType.Object, key))
                {
                    _weaponController = _manager.CacheManager.Take<EquipmentController>(CacheType.Object, key);
                }
                else
                {
                    _weaponController = await _manager.CacheManager.TakeAsync<EquipmentController>(CacheType.Object, key);
                }

                if (cancellationToken != null && cancellationToken.IsCancelled)
                {
                    return Unit.unit;
                }

                _weaponController.Init(_manager, stack, characterController, CharacterContainer, isUi);

                if (_weaponController.WeaponContainer.WeaponHanding == WeaponContainer.EWeaponHanding.Right)
                {
                    _weaponController.CachedTransform.SetParent(RightHandTransform, false);
                }

                if (_weaponController.WeaponContainer.WeaponHanding == WeaponContainer.EWeaponHanding.Left)
                {
                    _weaponController.CachedTransform.SetParent(LeftHandTransform, false);
                }

                if (_weaponController.WeaponContainer.WeaponHanding == WeaponContainer.EWeaponHanding.Stationary)
                {
                    _weaponController.CachedTransform.SetParent(CharacterContainer.Transfrom, false);
                }

                if (_weaponController.WeaponContainer.WeaponHanding == WeaponContainer.EWeaponHanding.Nearby)
                {
                    _weaponController.CachedTransform.SetParent(null);
                    _weaponController.CachedTransform.position = CharacterContainer.Transfrom.position;
                }

                foreach (GameObject go in _weaponController.WeaponContainer.ChangeLayerObjects)
                {
                    go.layer = isUi ? _uiLayer : _dynamicLayer;
                }

                ActivateWeapon(isUi || isActive);
            }

            UpdateMovementMode();
            if (isActive)
            {
                SetWeaponIK();
                if (!isUi)
                {
                    StartWeaponIdleSound();
                }
            }

            return Unit.unit;
        }

        // PORTED_RVA: 0x4b9a0ec
        public void UnsetWeapon()
        {
            StopToolWorkSound();
            if (!IsWeaponControllerActivated)
            {
                return;
            }

            ActivateWeapon(false);
            _weaponController.Dispose();
            _weaponController = null;
            UpdateCharacterWeapon();
        }

        // PORTED_RVA: 0x4b9a244
        public void SetDragBox(int slot, string key)
        {
            if (!string.IsNullOrEmpty(key) && _dragBoxKeys.TryGetValue(slot, out string existingKey) && existingKey == key)
            {
                return;
            }

            _draggingABox = true;
            ActivateWeapon(false);
            ActivateTool(false);
            if (!string.IsNullOrEmpty(key))
            {
                DisposeDragBox(slot);
                DragBoxObjectView view = _manager.References.DragBoxObjectViews[key];
                DragBoxEquipmentController controller = _manager.CacheManager.Take<DragBoxEquipmentController>(CacheType.Object, view.PoolId);
                controller.Init(_manager, view);
                controller.CachedTransform.SetParent(GetDragBoxSlotTransform(slot), false);
                _dragBoxControllers[slot] = controller;
                _dragBoxKeys[slot] = key;
                if (slot == 0)
                {
                    SetLeftHandTransformIK(controller.Container.LeftHandIkTransform, null);
                }
            }

            UpdateMovementMode();
        }

        // PORTED_RVA: 0x4b9a67c
        public void RemoveDragBox(int slot)
        {
            DisposeDragBox(slot);
            if (_dragBoxControllers.Count == 0)
            {
                _draggingABox = false;
                ActivateWeapon(true);
                SetLeftHandTransformIK(null, null);
            }

            UpdateMovementMode();
        }

        // PORTED_RVA: 0x4b9a71c
        public void TrimDragBoxes(int count)
        {
            List<int> toRemove = null;
            foreach (int slot in _dragBoxControllers.Keys)
            {
                if (slot >= count)
                {
                    if (toRemove == null)
                    {
                        toRemove = new List<int>();
                    }

                    toRemove.Add(slot);
                }
            }

            if (toRemove == null)
            {
                return;
            }

            foreach (int slot in toRemove)
            {
                DisposeDragBox(slot);
            }

            if (_dragBoxControllers.Count == 0)
            {
                _draggingABox = false;
                ActivateWeapon(true);
                SetLeftHandTransformIK(null, null);
            }

            UpdateMovementMode();
        }

        // PORTED_RVA: 0x4b9a55c
        private Transform GetDragBoxSlotTransform(int slot)
        {
            if (slot > 0 && slot <= DragBoxSlotTransforms.Count)
            {
                return DragBoxSlotTransforms[slot - 1];
            }

            return DragBoxTransform;
        }

        // PORTED_RVA: 0x4b9a474
        private void DisposeDragBox(int slot)
        {
            _dragBoxKeys.Remove(slot);
            if (_dragBoxControllers.Remove(slot, out DragBoxEquipmentController controller) && controller != null)
            {
                controller.Dispose();
            }
        }

        // PORTED_RVA: 0x4b9aaac
        private void DisposeDragBox()
        {
            foreach (DragBoxEquipmentController controller in _dragBoxControllers.Values)
            {
                controller.Dispose();
            }

            _dragBoxControllers.Clear();
            _dragBoxKeys.Clear();
        }

        // PORTED_RVA: 0x4b9ac58
        public void TakeTheBox(int actionIndex, Action onBoxInHands = null)
        {
            StopDroppingTheBox();
            ActivateWeapon(false);
            ActivateTool(false);
            SetWeaponIK(true);
            StartAction(_stateActionGatherBox, actionIndex, 1f);
            if (onBoxInHands != null)
            {
                StartCoroutine(TakeTheBoxDelay(onBoxInHands));
            }
        }

        // PORTED_RVA: 0x4b9af30
        // PORTED_RVA: 0x4ba230c
        private IEnumerator TakeTheBoxDelay(Action onBoxInHands)
        {
            yield return new WaitForSeconds(TakeBoxAnimationDelay);
            onBoxInHands();
        }

        // PORTED_RVA: 0x4b9afc4
        public void DropTheBox(int actionIndex)
        {
            foreach (DragBoxEquipmentController controller in _dragBoxControllers.Values)
            {
                controller.DropAnimate();
            }

            StartAction(_stateActiondropBox, actionIndex, 1f);
        }

        // PORTED_RVA: 0x4b9ace0
        private void StopDroppingTheBox()
        {
            AnimatorResetTrigger(_stateActiondropBox);
        }

        // PORTED_RVA: 0x4b99b08
        public void ActivateWeapon(bool active)
        {
            if (!IsWeaponControllerActivated)
            {
                return;
            }

            if (active)
            {
                WeaponContainer.WeaponObject.SetSafeActive(!_draggingABox && !_coldMode);
            }
            else
            {
                WeaponContainer.WeaponObject.SetSafeActive(false);
                if (WeaponContainer.WeaponTrail != null)
                {
                    WeaponContainer.WeaponTrail.Deactivate();
                }
            }

            if (WeaponContainer.WeaponGenerationView == null)
            {
                return;
            }

            foreach (GameObject sfxInstance in WeaponContainer.WeaponGenerationView.SfxInstances)
            {
                if (WeaponContainer.WeaponTrail == null || sfxInstance != WeaponContainer.WeaponTrail.gameObject)
                {
                    sfxInstance.SetSafeActive(active);
                }
            }

            _weaponController.OnWeaponActivate(active);
            UpdateCharacterWeapon();
        }

        // PORTED_RVA: 0x4b9a220
        private void UpdateCharacterWeapon()
        {
            CharacterModel.SetWeaponActivated(IsWeaponControllerActivated);
        }

        // PORTED_RVA: 0x4b9b180
        public void PlayWeaponSfx(int hitState, CharacterController targetController, bool blankShot, string ricochetType)
        {
            if (!IsWeaponControllerActivated)
            {
                return;
            }

            WeaponView weaponView = _manager.References.WeaponViews[CharacterModel.Weapon.Id];
            if (!weaponView.PlayWeaponSfx)
            {
                return;
            }

            TryPlayShotSfx(hitState);
            TryPlayWeaponFx();
            if (blankShot)
            {
                return;
            }

            TryPlayWeaponHit(targetController);
            if (string.IsNullOrEmpty(ricochetType))
            {
                TryPlayBloodSfx(targetController, weaponView.OverrideBloodPrefabId);
            }
            else if (targetController != null)
            {
                targetController.CharacterContainer.AnimatorController.PlayRicochetSfx(CharacterContainer, ricochetType);
            }
        }

        // PORTED_RVA: 0x4b9b300
        private void TryPlayShotSfx(int hitState)
        {
            if (WeaponContainer.WeaponDualAttackSfx != null)
            {
                if (WeaponContainer.WeaponDualAttackRightIndex == hitState)
                {
                    WeaponContainer.WeaponAttackSfx.Activate(false, Vector3.zero, Vector3.zero);
                }

                if (WeaponContainer.WeaponDualAttackLeftIndex == hitState)
                {
                    WeaponContainer.WeaponDualAttackSfx.Activate(false, Vector3.zero, Vector3.zero);
                }
            }
            else
            {
                if (WeaponContainer.WeaponAttackSfx != null)
                {
                    WeaponContainer.WeaponAttackSfx.Activate(false, Vector3.zero, CharacterContainer.HitTransfrom.position);
                }

                if (WeaponContainer.WeaponBulletShellSfx != null)
                {
                    WeaponContainer.WeaponBulletShellSfx.Activate(false, Vector3.zero, CharacterContainer.HitTransfrom.position);
                }
            }
        }

        // PORTED_RVA: 0x4b9b630
        private void TryPlayWeaponFx()
        {
            if (WeaponContainer.WeaponFxController != null)
            {
                WeaponContainer.WeaponFxController.Play();
            }
        }

        // PORTED_RVA: 0x4b9b6d8
        private void TryPlayWeaponHit(CharacterController targetController)
        {
            if (targetController == null || WeaponContainer.WeaponHitSfx == null)
            {
                return;
            }

            WeaponContainer.WeaponHitSfx.Activate(true, targetController.CharacterContainer.HitTransfrom.position, CharacterContainer.HitTransfrom.position);
        }

        // PORTED_RVA: 0x4b9b82c
        private void TryPlayBloodSfx(CharacterController targetController, string overrideBloodPrefabId)
        {
            if (targetController == null || !WeaponContainer.UseTargetBloodSfx)
            {
                return;
            }

            SfxInstanceController bloodSfx = targetController.CharacterContainer.BloodSfx;
            bloodSfx.SetOverrideBloodPrefab(overrideBloodPrefabId);
            bloodSfx.Play(targetController.CharacterContainer.HitTransfrom.position, CharacterContainer.HitTransfrom.position);
        }

        // PORTED_RVA: 0x4b9b964
        private void PlayRicochetSfx(CharacterContainer attackerContainer, string ricochetType)
        {
            if (GetOrCreateRicochetSfx(ricochetType, out SfxInstanceController ricochetSfx) && !ricochetSfx.IsPlaying)
            {
                ricochetSfx.Play(CharacterContainer.HitTransfrom.position, attackerContainer.HitTransfrom.position);
            }
        }

        // PORTED_RVA: 0x4b9ba2c
        private bool GetOrCreateRicochetSfx(string ricochetType, out SfxInstanceController ricochetSfx)
        {
            if (_ricochetSfxs.TryGetValue(ricochetType, out ricochetSfx))
            {
                return true;
            }

            IElementalArmorViewDescription armorView = _manager.References.ElementalDamageRules.GetArmorView(CharacterModel.ElementalArmor.Value.ArmorDescription.Id);
            if (!armorView.TryGetRicochetView(ricochetType, _manager.References.ElementalDamageRules, out RicochetViewDescription ricochetView))
            {
                return false;
            }

            GameObject prefab = _manager.LoadManager.GetLoader(LoaderType.Sfx).Get<GameObject>(ricochetView.PrefabAddressable);
            ricochetSfx = Instantiate(prefab, CharacterContainer.Transfrom, false).GetComponent<SfxInstanceController>();
            ricochetSfx.AttachTransform.localPosition = ricochetView.Offset;
            ricochetSfx.SetOverrideRadius(ricochetView.ObjectRadius);
            _ricochetSfxs[ricochetType] = ricochetSfx;
            return true;
        }

        // PORTED_RVA: 0x4b9bdd0
        public void BreakWeapon(Transform locationTransform, CharacterController targetController)
        {
            if (!IsWeaponControllerActivated || WeaponContainer.WeaponBreakSfx == null)
            {
                return;
            }

            SfxController sfx = Instantiate(WeaponContainer.WeaponBreakSfx.GameObject, locationTransform).GetComponent<SfxController>();
            sfx.Transform.position = WeaponContainer.WeaponBreakSfx.Transform.position;
            sfx.Transform.rotation = WeaponContainer.WeaponBreakSfx.Transform.rotation;
            sfx.Destruct();
        }

        // PORTED_RVA: 0x4b9bf70
        public void SetTool(string key, CharacterController characterController = null, IInventoryStack stack = null, OffsetDescription toolOffset = null)
        {
            StopActionStance();
            if (_toolKey == key)
            {
                return;
            }

            _toolKey = key;
            DisposeToolController();
            if (string.IsNullOrEmpty(key))
            {
                return;
            }

            ToolViewDescription toolView = _manager.References.ToolsView[key];
            _toolController = _manager.CacheManager.Take<EquipmentController>(CacheType.Object, toolView.PoolId);
            _toolController.Init(_manager, stack, characterController, CharacterContainer, false);
            SetToolParent(_toolController);
            SetToolOffset(_toolController, toolOffset);
            foreach (GameObject go in _toolController.WeaponContainer.ChangeLayerObjects)
            {
                go.layer = _dynamicLayer;
            }
        }

        // PORTED_RVA: 0x4b9c2b4
        private void SetToolParent(EquipmentController toolController)
        {
            switch (toolController.WeaponContainer.WeaponHanding)
            {
                case WeaponContainer.EWeaponHanding.Right:
                    toolController.CachedTransform.SetParent(RightHandTransform, false);
                    break;
                case WeaponContainer.EWeaponHanding.Left:
                    toolController.CachedTransform.SetParent(LeftHandTransform, false);
                    break;
                case WeaponContainer.EWeaponHanding.Back:
                case WeaponContainer.EWeaponHanding.ShieldAndWeapon:
                    toolController.CachedTransform.SetParent(BackTransform, false);
                    break;
            }
        }

        // PORTED_RVA: 0x4b9c354
        private void SetToolOffset(EquipmentController toolController, OffsetDescription toolOffset = null)
        {
            if (toolOffset == null)
            {
                return;
            }

            toolController.CachedTransform.localPosition = toolOffset.Position;
            toolController.CachedTransform.localRotation = Quaternion.Euler(toolOffset.Rotation);
            toolController.CachedTransform.localScale = toolOffset.Scale;
        }

        // PORTED_RVA: 0x4b9c1f0
        private void DisposeToolController()
        {
            StartWeaponIdleSound();
            if (_toolController == null)
            {
                return;
            }

            _toolController.ToolContainer.ToolObject.SetSafeActive(true);
            _toolController.Dispose();
            _toolController = null;
        }

        // PORTED_RVA: 0x4b99e5c
        public void ActivateTool(bool active)
        {
            if (_toolController == null)
            {
                return;
            }

            _toolController.ToolContainer.ToolObject.SetSafeActive(active && !_draggingABox && !_coldMode);
        }

        // PORTED_RVA: 0x4b9c52c
        private void SwitchTool(bool useTool)
        {
            ActivateWeapon(!useTool);
            ActivateTool(useTool);
        }

        // PORTED_RVA: 0x4b9c55c
        private void StartToolWorkSound(string soundId)
        {
            StopToolWorkSound(0.5f);
            if (!string.IsNullOrEmpty(soundId))
            {
                _toolWorkSound = _manager.SoundManager.PlaySound(soundId, CharacterContainer.Transfrom, false, 0f);
            }
        }

        // PORTED_RVA: 0x4b9c41c
        private void StartWeaponIdleSound()
        {
            StopToolWorkSound(0.5f);
            if (!IsWeaponControllerActivated)
            {
                return;
            }

            if (_manager.References.WeaponViews.TryGetValue(CharacterModel.Weapon.Id, out WeaponView weaponView) &&
                !string.IsNullOrEmpty(weaponView.SoundIdle))
            {
                _toolWorkSound = _manager.SoundManager.PlaySound(weaponView.SoundIdle, CharacterContainer.Transfrom, false, 0f);
            }
        }

        // PORTED_RVA: 0x4b9a150
        private void StopToolWorkSound(float fade = 0f)
        {
            if (_toolWorkSound != null)
            {
                _toolWorkSound.Stop(fade);
                _toolWorkSound = null;
            }
        }

        // PORTED_RVA: 0x4b9c5e0
        public void PlayToolSfx(bool useDefaultGatheringSfx, string overwriteGatheringSfxId)
        {
            if (_toolController == null)
            {
                return;
            }

            SfxController sfx;
            if (useDefaultGatheringSfx)
            {
                if (_toolController.ToolContainer.ToolWorkSfx == null)
                {
                    return;
                }

                sfx = _toolController.ToolContainer.ToolWorkSfx;
            }
            else
            {
                if (!_toolController.ToolContainer.OverwriteToolWorkSfxs.ContainsKey(overwriteGatheringSfxId))
                {
                    return;
                }

                sfx = _toolController.ToolContainer.OverwriteToolWorkSfxs[overwriteGatheringSfxId];
            }

            sfx.Activate(false, Vector3.zero, CharacterContainer.HitTransfrom.position);
        }

        // PORTED_RVA: 0x4b9c7d4
        public void StopToolWork()
        {
            if (_toolController == null)
            {
                return;
            }

            if (_toolController.ToolContainer.ToolWorkSfx != null)
            {
                _toolController.ToolContainer.ToolWorkSfx.StopParticles();
            }

            if (_toolController.ToolContainer.ProcessSfx != null)
            {
                _toolController.ToolContainer.ProcessSfx.StopParticles();
            }

            StopToolWorkSound();
            SetActionStopTrigger();
        }

        // PORTED_RVA: 0x4b9c944
        public void BreakTool(Transform locationTransform)
        {
            if (_toolController == null || _toolController.ToolContainer.ToolBreakSfx == null)
            {
                return;
            }

            SfxController sfx = Instantiate(_toolController.ToolContainer.ToolBreakSfx.GameObject, locationTransform).GetComponent<SfxController>();
            sfx.Transform.position = _toolController.ToolContainer.ToolBreakSfx.Transform.position;
            sfx.Transform.rotation = _toolController.ToolContainer.ToolBreakSfx.Transform.rotation;
            sfx.Destruct();
        }

        // PORTED_RVA: 0x4b9cb00
        public void SetBootsSpeed(float bootsSpeed)
        {
            _bootsSpeed = bootsSpeed;
            AnimatorSetFloat(_paramBootsSpeed, _bootsSpeed);
        }

        // PORTED_RVA: 0x4b9cb74
        public void SetMoveSpeed(float moveSpeed)
        {
            if (_avatarViewDescription.Use2DMoveBlendAnimation)
            {
                moveSpeed = Mathf.Clamp01(moveSpeed) * 2f - 1f;
            }

            _moveSpeed = moveSpeed;
            if (UpdateAnimatorSpeed)
            {
                AnimatorSetFloat(_paramMoveSpeed, _moveSpeed);
            }
        }

        // PORTED_RVA: 0x4b9cbc4
        public void SetMoveRotation(float moveRotation)
        {
            if (!_avatarViewDescription.Use2DMoveBlendAnimation)
            {
                return;
            }

            _moveRotation = moveRotation;
            if (UpdateAnimatorSpeed)
            {
                AnimatorSetFloat(_paramMoveRotation, _moveRotation);
            }
        }

        // PORTED_RVA: 0x4b9cbf4
        public void SetAttackSpeed(float attackSpeed)
        {
            _attackSpeed = attackSpeed;
        }

        // PORTED_RVA: 0x4b9cbfc
        public void SetGatherSpeed(float gatherSpeed)
        {
            _gatherSpeed = gatherSpeed;
        }

        // PORTED_RVA: 0x4b9cc04
        public void Attack(int hitState)
        {
            SwitchTool(false);
            if (!IsWeaponControllerActivated)
            {
                StartAction(_paramActionAttackMeleeFists, hitState, _attackSpeed);
                SetLeftHandTransformIK(null, null);
                return;
            }

            if (WeaponContainer.WeaponStartAttackSfx != null)
            {
                WeaponContainer.WeaponStartAttackSfx.Activate(false, Vector3.zero, Vector3.zero);
            }

            WeaponContainer weaponContainer = _weaponController.WeaponContainer;
            WeaponView weaponView = _manager.References.WeaponViews[CharacterModel.Weapon.Id];
            switch (weaponView.GetAttackAnimation(weaponContainer.AttackAnimation))
            {
                case WeaponContainer.WeaponAttackAnimation.Fists:
                    StartAction(_paramActionAttackMeleeFists, hitState, _attackSpeed);
                    SetLeftHandTransformIK(null, null);
                    break;
                case WeaponContainer.WeaponAttackAnimation.OneHand:
                    StartAction(_paramActionAttackMeleeOneHand, hitState, _attackSpeed);
                    SetLeftHandTransformIK(null, null);
                    break;
                case WeaponContainer.WeaponAttackAnimation.TwoHands:
                    StartAction(_paramActionAttackMeleeTwoHands, hitState, _attackSpeed);
                    SetLeftHandTransformIK(weaponContainer.GetLeftHand0TargetIK(_gender), null);
                    break;
                case WeaponContainer.WeaponAttackAnimation.Pistol:
                    StartAction(_paramActionAttackRangePistol, hitState, _attackSpeed);
                    SetLeftHandTransformIK(null, null);
                    break;
                case WeaponContainer.WeaponAttackAnimation.ScoutRifle:
                case WeaponContainer.WeaponAttackAnimation.AutoRifle:
                    StartAction(_paramActionAttackRangeRifle, hitState, _attackSpeed);
                    SetLeftHandTransformIK(weaponContainer.GetLeftHand0TargetIK(_gender), weaponContainer.GetLeftHand1TargetIK(_gender));
                    break;
                case WeaponContainer.WeaponAttackAnimation.Heavy:
                    StartAction(_paramActionAttackHeavy, hitState, _attackSpeed);
                    SetLeftHandTransformIK(weaponContainer.GetLeftHand0TargetIK(_gender), null);
                    break;
                case WeaponContainer.WeaponAttackAnimation.Shotgun:
                    StartAction(_paramActionAttackRangeShotgun, hitState, _attackSpeed);
                    SetLeftHandTransformIK(weaponContainer.GetLeftHand0TargetIK(_gender), weaponContainer.GetLeftHand1TargetIK(_gender));
                    break;
                case WeaponContainer.WeaponAttackAnimation.Minigun:
                    StartAction(_paramActionAttackMinigun, hitState, _attackSpeed);
                    SetLeftHandTransformIK(weaponContainer.GetLeftHand0TargetIK(_gender), null);
                    break;
                case WeaponContainer.WeaponAttackAnimation.Bow:
                    if (WeaponContainer.WeaponAnimator != null)
                    {
                        WeaponContainer.WeaponAnimator.ResetTrigger(_paramActionStop);
                        WeaponContainer.WeaponAnimator.SetTrigger(_paramActionAttackBowStart);
                    }

                    StartAction(_paramActionAttackBowStart, hitState, _attackSpeed);
                    SetLeftHandTransformIK(weaponContainer.GetLeftHand0TargetIK(_gender), null);
                    break;
                case WeaponContainer.WeaponAttackAnimation.DualPistols:
                    StartAction(_paramActionAttackDualPistols, hitState, _attackSpeed);
                    SetLeftHandTransformIK(null, null);
                    break;
                case WeaponContainer.WeaponAttackAnimation.TwoHandPistols:
                    StartAction(_paramActionAttackRangePistol, hitState, _attackSpeed);
                    SetLeftHandTransformIK(weaponContainer.GetLeftHand0TargetIK(_gender), null);
                    break;
                case WeaponContainer.WeaponAttackAnimation.Winchester:
                    StartAction(_paramActionAttackRangeWinchester, hitState, _attackSpeed);
                    SetLeftHandTransformIK(weaponContainer.GetLeftHand0TargetIK(_gender), weaponContainer.GetLeftHand1TargetIK(_gender));
                    break;
                case WeaponContainer.WeaponAttackAnimation.Harpoon:
                    StartAction(_paramActionAttackRangeHarpoon, hitState, _attackSpeed);
                    SetLeftHandTransformIK(weaponContainer.GetLeftHand0TargetIK(_gender), weaponContainer.GetLeftHand1TargetIK(_gender));
                    break;
                case WeaponContainer.WeaponAttackAnimation.Crossbow:
                    if (WeaponContainer.WeaponAnimator != null)
                    {
                        WeaponContainer.WeaponAnimator.ResetTrigger(_paramActionStop);
                        WeaponContainer.WeaponAnimator.SetTrigger(_paramActionAttackCrossbowStart);
                    }

                    StartAction(_paramActionAttackCrossbowStart, hitState, _attackSpeed);
                    SetLeftHandTransformIK(weaponContainer.GetLeftHand0TargetIK(_gender), null);
                    break;
                case WeaponContainer.WeaponAttackAnimation.RifleButt:
                    StartAction(_paramActionAttackRifleButt, hitState, _attackSpeed);
                    SetLeftHandTransformIK(weaponContainer.GetLeftHand0TargetIK(_gender), weaponContainer.GetLeftHand1TargetIK(_gender));
                    break;
                case WeaponContainer.WeaponAttackAnimation.MinivanTurret:
                    if (WeaponContainer.WeaponAnimator != null)
                    {
                        WeaponContainer.WeaponAnimator.ResetTrigger(_paramActionStop);
                        WeaponContainer.WeaponAnimator.SetTrigger(_paramActionAttackCrossbowStart);
                    }

                    StartAction(_paramActionRecoil, hitState, _attackSpeed);
                    break;
                case WeaponContainer.WeaponAttackAnimation.ShieldAndShotgun:
                    StartAction(_paramActionAttackShotgunWithShield, hitState, _attackSpeed);
                    SetLeftHandTransformIK(weaponContainer.GetLeftHand0TargetIK(_gender), weaponContainer.GetLeftHand1TargetIK(_gender));
                    break;
                case WeaponContainer.WeaponAttackAnimation.Chainsaw:
                    StartAction(_paramActionAttackChainsaw, hitState, _attackSpeed);
                    SetLeftHandTransformIK(weaponContainer.GetLeftHand0TargetIK(_gender), null);
                    break;
            }
        }

        // PORTED_RVA: 0x4b9d0ac
        public void SpecialAttack(int hitState, int index, bool useIk)
        {
            StartAction(_paramAttackSpecial, index, _attackSpeed);
            if (useIk)
            {
                SetLeftHandTransformIK(WeaponContainer.GetLeftHand0TargetIK(_gender), WeaponContainer.GetLeftHand1TargetIK(_gender));
            }
            else
            {
                SetLeftHandTransformIK(null, null);
            }
        }

        // PORTED_RVA: 0x4b9d158
        public void RunWeaponAnimation(string trigger)
        {
            if (WeaponContainer.WeaponAnimator != null)
            {
                WeaponContainer.WeaponAnimator.SetTrigger(trigger);
            }
        }

        // PORTED_RVA: 0x4b9d204
        public void Gather(ToolDescription tool, int animationIndex = 0, CharacterController characterController = null, IInventoryStack stack = null, OffsetDescription toolOffset = null)
        {
            double speedMod = CharacterModel.Stats["gathering_speed_modifier"].GetAmount();
            float toolSpeed = tool.SpeedModifier;
            ToolViewDescription toolView = _manager.References.ToolsView[tool.Id];
            if (toolView.SoundGathering.Count > 0)
            {
                string sound = toolView.SoundGathering[UnityEngine.Random.Range(0, toolView.SoundGathering.Count)];
                _manager.SoundManager.PlaySound(sound, CharacterContainer.Transfrom, false, 0f);
            }

            if (toolView.SetTool)
            {
                SetTool(tool.Id, characterController, stack, toolOffset);
            }

            StartToolWorkSound(toolView.SoundWork);
            _gatherSpeed = toolSpeed * (float)speedMod;
            Gather(animationIndex);
            if (toolView.SetTool && _toolController != null && _toolController.ToolContainer.ProcessSfx != null)
            {
                _toolController.ToolContainer.ProcessSfx.Activate(false, Vector3.zero, Vector3.zero, true);
            }
        }

        // PORTED_RVA: 0x4b9d594
        public void Gather(int animationIndex = 0)
        {
            if (_toolController == null)
            {
                GatherHands();
                return;
            }

            ToolContainer toolContainer = _toolController.ToolContainer;
            SwitchTool(true);
            switch (toolContainer.WorkAnimation)
            {
                case ToolContainer.ToolWorkAnimation.Hatchet:
                    StartAction(_paramActionGatherHatchet, animationIndex, _gatherSpeed);
                    break;
                case ToolContainer.ToolWorkAnimation.Pickaxe:
                    StartAction(_paramActionGatherPickaxe, animationIndex, _gatherSpeed);
                    break;
                case ToolContainer.ToolWorkAnimation.C4:
                    StartAction(_paramActionGatherC4, animationIndex, _gatherSpeed);
                    break;
                case ToolContainer.ToolWorkAnimation.Drill:
                    StartAction(_paramActionDrill, animationIndex, _gatherSpeed);
                    break;
                case ToolContainer.ToolWorkAnimation.Shovel:
                    StartAction(_paramActionGatherDig, animationIndex, _gatherSpeed);
                    break;
                case ToolContainer.ToolWorkAnimation.TitanDrill:
                    StartAction(_paramActionAttackMinigun, animationIndex, _gatherSpeed);
                    break;
                case ToolContainer.ToolWorkAnimation.Crowbar:
                    StartAction(_paramActionCrackDoor, animationIndex, _gatherSpeed);
                    break;
                case ToolContainer.ToolWorkAnimation.Chainsaw:
                    if (_toolController.WeaponContainer.WeaponAnimator != null)
                    {
                        _toolController.WeaponContainer.WeaponAnimator.ResetTrigger(_paramActionStop);
                        _toolController.WeaponContainer.WeaponAnimator.SetTrigger(_paramActionStartSaw);
                    }

                    StartAction(_paramActionChainsaw, animationIndex, _gatherSpeed);
                    break;
                case ToolContainer.ToolWorkAnimation.TwoHands:
                    StartAction(_paramActionAttackMeleeTwoHands, animationIndex, _gatherSpeed);
                    break;
            }

            SetLeftHandTransformIK(toolContainer.LeftHand0TargetIK, null);
        }

        // PORTED_RVA: 0x4b9d79c
        public void GatherHands()
        {
            ActivateWeapon(false);
            ActivateTool(false);
            StartAction(_paramActionGatherHands, 0, _gatherSpeed);
            SetLeftHandTransformIK(null, null);
        }

        // PORTED_RVA: 0x4b9d7f0
        public void SetThrowItem(ThrowableItemController throwableItemController)
        {
            StopAnyAttackAnimation();
            ActivateWeapon(false);
            ActivateTool(false);
            _throwableItemController = throwableItemController;
            _throwableItemController.CachedTransform.SetParent(RightPalmTransform, false);
            AnimatorResetTrigger(_paramThrowItem);
            AnimatorResetTrigger(_paramSneakThrowItem);
            AnimatorResetTrigger(_paramCancelThrowItem);
        }

        // PORTED_RVA: 0x4b9d9fc
        public void PrepareToThrowItem()
        {
            AnimatorSetBool(_paramThrowStartedOrCancelled, false);
            StartAction(_paramPrepareToThrowItem, 0, 1f);
        }

        // PORTED_RVA: 0x4b9dad0
        public void ReadyToThrowItem()
        {
            StartAction(_paramReadyToThrowItem, 0, 1f);
        }

        // PORTED_RVA: 0x4b9dae0
        public void ThrowItem()
        {
            AnimatorSetBool(_paramThrowStartedOrCancelled, true);
            StartAction(_paramThrowItem, 0, 1f);
        }

        // PORTED_RVA: 0x4b9db0c
        public void SneakThrowItem()
        {
            StartAction(_paramSneakThrowItem, 0, 1f);
        }

        // PORTED_RVA: 0x4b9db1c
        public void SetMine()
        {
            StartAction(_paramActionSetMine, 0, 1f);
        }

        // PORTED_RVA: 0x4b9db2c
        public void CancelThrowItem()
        {
            CharacterContainer.Animator.SetLayerWeight(GetThrowingLayerIndex(), 0f);
            AnimatorSetBool(_paramThrowStartedOrCancelled, true);
            StartAction(_paramCancelThrowItem, 0, 1f);
        }

        // PORTED_RVA: 0x4b9db90
        public void SetRotationParameter(float rotation)
        {
            AnimatorSetFloat(_paramRotation, rotation);
        }

        // PORTED_RVA: 0x4b9db98
        public void SetThrowDistance(float throwDistance, float throwLayerWeight)
        {
            CharacterContainer.Animator.SetLayerWeight(GetThrowingLayerIndex(), throwLayerWeight);
            AnimatorSetFloat(_paramThrowDistance, throwDistance);
        }

        // PORTED_RVA: 0x4b9dbf8
        public void SetThrowingLayerWeight(float weight)
        {
            CharacterContainer.Animator.SetLayerWeight(GetThrowingLayerIndex(), weight);
        }

        // PORTED_RVA: 0x4b9dc38
        public float GetThrowingLayerWeight()
        {
            return CharacterContainer.Animator.GetLayerWeight(GetThrowingLayerIndex());
        }

        // PORTED_RVA: 0x4b9dc68
        public void UpdateBikeStance(float speed, bool isControlledLegs = true)
        {
            if (!CharacterModel.SitOnBike)
            {
                return;
            }

            _rideSlow = speed <= 2f && isControlledLegs;
            AnimatorSetBool(_parameterRideSlow, _rideSlow);
            if (isControlledLegs)
            {
                AnimatorSetFloat(_parameterRideDirection, Mathf.Clamp(speed, -1f, 1f));
            }
        }

        // PORTED_RVA: 0x4b9dcf4
        public void HitImpulse(Vector3 impulse)
        {
            Matrix4x4 worldToLocalMatrix = CharacterContainer.Transfrom.worldToLocalMatrix;
            if (_hitPlayed)
            {
                AnimatorStateInfo nextState = CharacterContainer.Animator.GetNextAnimatorStateInfo(0);
                AnimatorStateInfo currentState = CharacterContainer.Animator.GetCurrentAnimatorStateInfo(0);
                if (nextState.tagHash == _parameterBikeRideHit || currentState.tagHash == _parameterBikeRideHit)
                {
                    return;
                }

                _hitPlayed = false;
            }

            Vector3 localImpulse = worldToLocalMatrix.MultiplyVector(impulse);
            float sqrMagnitude = localImpulse.sqrMagnitude;
            if (sqrMagnitude < 90000f)
            {
                return;
            }

            Quaternion inverseRot = Quaternion.Inverse(Quaternion.Euler(0f, CharacterContainer.Transfrom.rotation.y, 0f));
            float angle = (inverseRot * Quaternion.LookRotation(localImpulse, Vector3.up)).eulerAngles.y;
            if (angle < 0f)
            {
                angle += 360f;
            }

            double rounded = Math.Round(angle / 90f);
            int dirAngle = double.IsPositiveInfinity(rounded) ? 0 : (int)rounded * 90;
            int hitDirection;
            switch (dirAngle)
            {
                case 0:
                case 360:
                    hitDirection = 1;
                    break;
                case 90:
                    if (sqrMagnitude < 160000f)
                    {
                        return;
                    }

                    hitDirection = 2;
                    break;
                case 180:
                    if (sqrMagnitude < 360000f)
                    {
                        return;
                    }

                    hitDirection = 0;
                    break;
                case 270:
                    if (sqrMagnitude < 160000f)
                    {
                        return;
                    }

                    hitDirection = 3;
                    break;
                default:
                    return;
            }

            AnimatorSetInteger(_parameterHitDirection, hitDirection);
            AnimatorSetTrigger(_parameterHit);
            _hitPlayed = true;
        }

        // PORTED_RVA: 0x4b9e284
        public void InstantStartPushBike()
        {
            AnimatorSetTrigger(_paramInstantPush);
        }

        // PORTED_RVA: 0x4b9e28c
        public void SetBikeWeaponAimingWeight(float weight)
        {
            CharacterContainer.Animator.SetLayerWeight(_layerBikeWeaponAiming, weight);
        }

        // PORTED_RVA: 0x4b9e2b8
        public void SetBikeAimingMode()
        {
            AnimatorSetTrigger(_paramActionAttackRangePistol);
            if (_cashedIk == null)
            {
                _cashedIk = _rightHand0TransformIK;
            }

            SetRightHandTransformIK(null, null, true);
        }

        // PORTED_RVA: 0x4b9e3a4
        public void SetAimAngle(float angle)
        {
            AnimatorSetFloat(_paramAimAngle, angle);
        }

        // PORTED_RVA: 0x4b9e3ac
        public void ResetBikeAimingMode()
        {
            AnimatorSetTrigger(_paramActionStop);
            if (_cashedIk != null)
            {
                SetRightHandTransformIK(_cashedIk, null, true);
            }

            _cashedIk = null;
        }

        // PORTED_RVA: 0x4b9e458
        public void PushBike()
        {
            SitOnBike = true;
            AnimatorSetTrigger(_pushBike);
        }

        // PORTED_RVA: 0x4b9e478
        public void BikePushEnd()
        {
            AnimatorSetTrigger(_endPushBike);
        }

        // PORTED_RVA: 0x4b9e480
        public void InstantGetOnBike()
        {
            SitOnBike = true;
            CharacterContainer.Animator.Play(_paramRideIdle);
            SuspendOutOfCameraCulling();
        }

        // PORTED_RVA: 0x4b9e4c0
        public void InstantGetOffBike()
        {
            SitOnBike = false;
            if (_currentActionParam != 0)
            {
                AnimatorResetTrigger(_currentActionParam);
            }

            CharacterContainer.Animator.Play(_stateMovementFree, 0, 0f);
            SuspendOutOfCameraCulling();
        }

        // PORTED_RVA: 0x4b9e518
        public void StartHitReaction(Vector3 direction)
        {
            _hitVector = Quaternion.Euler(0f, 90f, 0f) * direction * 40f;
            _hitVector = Vector3.ClampMagnitude(_hitVector, 30f);
        }

        // PORTED_RVA: 0x4b9e628
        public void GetOnLeftSide()
        {
            SitOnBike = true;
            AnimatorSetTrigger(_paramGetOnBikeLeftSide);
        }

        // PORTED_RVA: 0x4b9e648
        public void GetOnRightSide()
        {
            SitOnBike = true;
            AnimatorSetTrigger(_paramGetOnBikeRightSide);
        }

        // PORTED_RVA: 0x4b9e668
        public void GetOffLeftSide()
        {
            AnimatorSetTrigger(_paramGetOffBikeLeftSide);
        }

        // PORTED_RVA: 0x4b9e670
        public void GetOffRightSide()
        {
            AnimatorSetTrigger(_paramGetOffBikeRightSide);
        }

        // PORTED_RVA: 0x4b9e678
        public void SetOnBikeState()
        {
            SitOnBike = true;
        }

        // PORTED_RVA: 0x4b9e680
        public void GetOffBikeComplete()
        {
            SitOnBike = false;
        }

        // PORTED_RVA: 0x4b9e688
        public void Build()
        {
            ActivateWeapon(false);
            ActivateTool(false);
            StartAction(_paramActionUseScheme, 0, 1f);
            if (CharacterContainer.BlueprintObject != null)
            {
                CharacterContainer.BlueprintObject.SetSafeActive(true);
                CharacterContainer.BlueprintAnimator.SetTrigger(_paramOpen);
                _blueprintEnabled = true;
                _blueprintDisable = false;
            }
        }

        // PORTED_RVA: 0x4b9e764
        public void StopBuild()
        {
            AnimatorSetBool(_paramActionStop, IsInActionState());
            if (_blueprintEnabled && CharacterContainer.BlueprintObject != null)
            {
                CharacterContainer.BlueprintAnimator.SetTrigger(_paramClose);
                _blueprintEnabled = false;
                _blueprintDisable = true;
                _blueprintDisableTimer = CharacterContainer.BlueprintDisableTime;
            }
        }

        // PORTED_RVA: 0x4b9e870
        public void UseContainer()
        {
            ActivateWeapon(false);
            ActivateTool(false);
            StartAction(_paramActionUseContainer, 0, 1f);
        }

        // PORTED_RVA: 0x4b9e8a4
        public void PlaceTankHeart()
        {
            ActivateWeapon(false);
            ActivateTool(false);
            StartAction(_placeTankHeart, 0, 1f);
        }

        // PORTED_RVA: 0x4b9e8d8
        public void Roll()
        {
            StartAction(_paramRoll, 0, 1f);
        }

        // PORTED_RVA: 0x4b9e8e8
        public void DigOut()
        {
            SetTool("shovel");
            ActivateWeapon(false);
            StartAction(_paramActionDig, 0, 1f);
            SetLeftHandTransformIK(_toolController.ToolContainer.LeftHand0TargetIK, null);
            ActivateTool(true);
        }

        // PORTED_RVA: 0x4b9e99c
        public void UseChineseGongbeater()
        {
            SetTool("chinese_gongbeater");
            ActivateWeapon(false);
            StartAction(_paramActionGatherHatchet, 0, 1f);
            SetLeftHandTransformIK(_toolController.ToolContainer.LeftHand0TargetIK, null);
            ActivateTool(true);
        }

        // PORTED_RVA: 0x4b9ea50
        public void Stink(bool value)
        {
            SfxInstanceController stinkSfx = CharacterContainer.StinkSfx;
            if (stinkSfx == null)
            {
                return;
            }

            if (value)
            {
                stinkSfx.Play();
            }
            else
            {
                stinkSfx.Stop();
            }
        }

        // PORTED_RVA: 0x4b9eb0c
        public void PissSimple()
        {
            if (CharacterContainer.UrineSfx != null)
            {
                SetRigActive(true);
                CharacterContainer.UrineSfx.Play();
                _isPissingSimple = true;
                _isPissingSimpleTimer = 3f;
            }
        }

        // PORTED_RVA: 0x4b990cc
        private void UpdatePissSimple()
        {
            if (!_isPissingSimple)
            {
                return;
            }

            if (_isPissingSimpleTimer <= 0f)
            {
                SetRigActive(false);
                _isPissingSimple = false;
            }

            _isPissingSimpleTimer -= Time.deltaTime;
        }

        // PORTED_RVA: 0x4b9ebbc
        public void Piss()
        {
            ActivateWeapon(false);
            ActivateTool(false);
            StartAction(_paramActionPiss, 0, 1f);
            _ = CharacterContainer;
            if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, 1f) && hit.transform.CompareTag("Water"))
            {
                if (CharacterContainer.WaterUrineSfx != null)
                {
                    CharacterContainer.WaterUrineSfx.Play();
                    _isPissing = true;
                    Input.gyro.enabled = true;
                    _gyroGravityOrigin = Vector3.zero;
                    ParticleSystem.MainModule? mainModule = CharacterContainer.WaterUrineSfx.GetParticleMainModule();
                    if (mainModule.HasValue)
                    {
                        _pissPowerOrigin = mainModule.Value.startSpeedMultiplier;
                    }
                }
            }
            else if (CharacterContainer.UrineSfx != null)
            {
                CharacterContainer.UrineSfx.Play();
                _isPissing = true;
                Input.gyro.enabled = true;
                _gyroGravityOrigin = Vector3.zero;
                ParticleSystem.MainModule? mainModule = CharacterContainer.UrineSfx.GetParticleMainModule();
                if (mainModule.HasValue)
                {
                    _pissPowerOrigin = mainModule.Value.startSpeedMultiplier;
                }
            }
        }

        // PORTED_RVA: 0x4b9ef30
        public void UpdatePiss()
        {
            if ((CharacterContainer.UrineSfx == null && CharacterContainer.WaterUrineSfx == null) || !_isPissing)
            {
                return;
            }

            _gyroGravity = GetGyroGravity();
            CharacterContainer.UrineSfxTransform.localRotation = _gyroGravity;

            ParticleSystem.MainModule? urineMain = CharacterContainer.UrineSfx.GetParticleMainModule();
            if (urineMain.HasValue)
            {
                ParticleSystem.MainModule main = urineMain.Value;
                main.startSpeedMultiplier = _pissPowerOrigin - Mathf.Clamp(_gyroGravity.x, -50f, 0f);
            }

            ParticleSystem.MainModule? waterUrineMain = CharacterContainer.WaterUrineSfx.GetParticleMainModule();
            if (waterUrineMain.HasValue)
            {
                ParticleSystem.MainModule main = waterUrineMain.Value;
                main.startSpeedMultiplier = _pissPowerOrigin - Mathf.Clamp(_gyroGravity.x, -50f, 0f);
            }
        }

        // PORTED_RVA: 0x4b9f114
        private Quaternion GetGyroGravity()
        {
            if (_gyroGravityOrigin.sqrMagnitude < 0.25f)
            {
                _gyroGravityOrigin = Input.gyro.gravity;
            }

            Quaternion delta = Quaternion.Inverse(Quaternion.Euler(_gyroGravityOrigin)) * Quaternion.Euler(Input.gyro.gravity);
            float x = Clamp180(delta.eulerAngles.x);
            float y = Clamp180(delta.eulerAngles.y);
            _ = delta.eulerAngles.z;
            return Quaternion.Euler(Mathf.Clamp(y * 250f - 15f, -50f, 25f), Mathf.Clamp(x * 175f, -35f, 35f), 0f);
        }

        // PORTED_RVA: 0x4b9f3e8
        private float Clamp180(float angle)
        {
            if (angle < -180f)
            {
                angle += 360f;
            }

            if (angle > 180f)
            {
                angle -= 360f;
            }

            return angle;
        }

        // PORTED_RVA: 0x4b9f424
        public void StopPiss()
        {
            if (CharacterContainer.UrineSfx != null || CharacterContainer.WaterUrineSfx != null)
            {
                _isPissing = false;
                Input.gyro.enabled = false;
            }
        }

        // PORTED_RVA: 0x4b9f4ec
        public void LookOut()
        {
            ActivateWeapon(false);
            ActivateTool(false);
            StartAction(_paramActionEmotion, 4, 1f);
        }

        // PORTED_RVA: 0x4b9f520
        public void TakeShower()
        {
            ActivateWeapon(false);
            ActivateTool(false);
            StartAction(_paramActionTakeShower, 0, 1f);
        }

        // PORTED_RVA: 0x4b9f554
        public void UseTerminal()
        {
            ActivateWeapon(false);
            ActivateTool(false);
            StartAction(_paramActionTerminal, 0, 1f);
        }

        // PORTED_RVA: 0x4b9f588
        public void ShowEmotion(int index)
        {
            StopActionStance();
            ActivateWeapon(false);
            ActivateTool(false);
            StartAction(_paramActionEmotion, index, 1f);
        }

        // PORTED_RVA: 0x4b9ae34
        public void StartAction(int actionParam, int index, float speed)
        {
            if (_paramActionStop == actionParam)
            {
                AnimatorResetTrigger(_paramActionProcessStop);
                AnimatorSetTrigger(actionParam);
            }
            else
            {
                AnimatorResetTrigger(_paramActionStop);
                AnimatorResetTrigger(_paramActionProcessStop);
                if (_currentActionParam != actionParam || !IsInActionState())
                {
                    AnimatorSetTrigger(actionParam);
                }
            }

            if (_currentActionParam != 0 && _currentActionParam != actionParam)
            {
                AnimatorResetTrigger(_currentActionParam);
            }

            if (_currentActionParam == actionParam && IsStateTag(_stateTagActionProcess, true, true))
            {
                AnimatorSetTrigger(_paramActionProcessStop);
            }

            AnimatorSetTrigger(_paramActionProcess);
            AnimatorSetFloat(_paramActionSpeed, speed);
            AnimatorSetInteger(_paramActionIndex, index);
            _currentActionParam = actionParam;
        }

        // PORTED_RVA: 0x4b9f6bc
        public void AnimatorPlay(string stateName)
        {
            CharacterContainer.Animator.Play(stateName);
            SuspendOutOfCameraCulling();
        }

        // PORTED_RVA: 0x4b9950c
        private HashSet<int> GetActuallyExistingIntParameters()
        {
            if (_actuallyExistingIntParameters.Count == 0 && CharacterContainer.Animator.isActiveAndEnabled)
            {
                _actuallyExistingIntParameters = new HashSet<int>();
                AnimatorControllerParameter[] parameters = CharacterContainer.Animator.parameters;
                for (int i = 0; i < parameters.Length; i++)
                {
                    _actuallyExistingIntParameters.Add(Animator.StringToHash(parameters[i].name));
                }
            }

            return _actuallyExistingIntParameters;
        }

        // PORTED_RVA: 0x4b9f6f0
        private bool HasAnimatorParameter(int animationIndex)
        {
            return CharacterContainer.Animator != null && GetActuallyExistingIntParameters().Contains(animationIndex);
        }

        // PORTED_RVA: 0x4b9f7a0
        private void ClearActuallyExistingIntParameters()
        {
            _actuallyExistingIntParameters.Clear();
        }

        // PORTED_RVA: 0x4b9e1a0
        public void AnimatorSetInteger(int animationIndex, int value)
        {
            if (!HasAnimatorParameter(animationIndex))
            {
                return;
            }

            if (_outOfCameraCullingEnabled && CharacterContainer.Animator.GetInteger(animationIndex) != value)
            {
                SuspendOutOfCameraCulling();
            }

            CharacterContainer.Animator.SetInteger(animationIndex, value);
        }

        // PORTED_RVA: 0x4b9cb0c
        public void AnimatorSetFloat(int animationIndex, float value)
        {
            if (HasAnimatorParameter(animationIndex))
            {
                CharacterContainer.Animator.SetFloat(animationIndex, value);
            }
        }

        // PORTED_RVA: 0x4b9e22c
        public void AnimatorSetTrigger(int animationIndex)
        {
            if (!HasAnimatorParameter(animationIndex))
            {
                return;
            }

            CharacterContainer.Animator.SetTrigger(animationIndex);
            SuspendOutOfCameraCulling(animationIndex);
        }

        // PORTED_RVA: 0x4b9b134
        public void AnimatorResetTrigger(int animationIndex)
        {
            if (HasAnimatorParameter(animationIndex))
            {
                CharacterContainer.Animator.ResetTrigger(animationIndex);
            }
        }

        // PORTED_RVA: 0x4b9da28
        public void AnimatorSetBool(int animationIndex, bool value)
        {
            if (!HasAnimatorParameter(animationIndex))
            {
                return;
            }

            if (_outOfCameraCullingEnabled && CharacterContainer.Animator.GetBool(animationIndex) != value)
            {
                SuspendOutOfCameraCulling(value && animationIndex == _paramActionStop ? animationIndex : 0);
            }

            CharacterContainer.Animator.SetBool(animationIndex, value);
        }

        // PORTED_RVA: 0x4b9f7f0
        public void StopLookOut()
        {
            AnimatorResetTrigger(_paramActionEmotion);
        }

        // PORTED_RVA: 0x4b9f7f8
        public void AnimatorSetBoneLocalRotation(HumanBodyBones bone, Quaternion myBoneLocalRotation)
        {
            CharacterContainer.Animator.SetBoneLocalRotation(bone, myBoneLocalRotation);
        }

        // PORTED_RVA: 0x4b99940
        public void StopActionStance(bool force = false)
        {
            int previousAction = _currentActionParam;
            if (!force && previousAction == 0)
            {
                return;
            }

            _currentActionParam = 0;
            ActivateWeapon(true);
            ActivateTool(false);
            StartWeaponIdleSound();
            TryCancelPendingAction(previousAction);
            AnimatorSetBool(_paramActionStop, force || IsInActionState());
            SetWeaponIK();
            if (_blueprintEnabled && CharacterContainer.BlueprintObject != null)
            {
                CharacterContainer.BlueprintAnimator.SetTrigger(_paramClose);
                _blueprintEnabled = false;
                _blueprintDisable = true;
                _blueprintDisableTimer = CharacterContainer.BlueprintDisableTime;
            }

            if (IsWeaponControllerActivated && WeaponContainer.WeaponTrail != null)
            {
                WeaponContainer.WeaponTrail.Deactivate();
            }
        }

        // PORTED_RVA: 0x4b9f8ac
        public virtual void PlayDeath(DeathAnimationView deathAnimationView, bool isFirst)
        {
            StopToolWorkSound();
            if (deathAnimationView != null && !Mathf.Approximately(deathAnimationView.DeathAnimationDelay, 0f))
            {
                StartCoroutine(PlayDeathDelay(deathAnimationView));
            }
            else
            {
                SetRagdoll(true, deathAnimationView);
            }
        }

        // PORTED_RVA: 0x4b9f97c
        // PORTED_RVA: 0x4ba1724
        private IEnumerator PlayDeathDelay(DeathAnimationView deathAnimationView)
        {
            AnimatorSetTrigger(Animator.StringToHash(deathAnimationView.DeathAnimationTrigger));
            yield return new WaitForSeconds(deathAnimationView.DeathAnimationDelay);
            SetRagdoll(true, deathAnimationView);
        }

        // PORTED_RVA: 0x4b9fa2c
        public void SetRagdollIgnoresObstacles(bool ignores)
        {
            _ragdollIgnoresObstacles = ignores;
        }

        // PORTED_RVA: 0x4b97474
        public void SetRagdoll(bool ragdoll, DeathAnimationView deathAnimationView)
        {
            if (ragdoll)
            {
                SetLeftHandTransformIK(null, null);
            }
            else
            {
                _ragdollIgnoresObstacles = false;
            }

            _ragdollEnabled = ragdoll;
            _ragdollTimer = RagdollFreezeTime;
            _ragdollFreezed = false;
            if (CutLimbsContainer != null)
            {
                CutLimbsContainer.SetSafeActive(true);
            }

            CharacterContainer.Animator.enabled = !ragdoll;
            SetRigActive(ragdoll || RigActive);
            LayerMask excludeMask = _ragdollIgnoresObstacles ? _obstacleLayerMask : 0;

            for (int i = 0; i < Ragdoll.Count && i < ControlledRagdollCount; i++)
            {
                Rigidbody rb = Ragdoll[i];
                rb.useGravity = ragdoll;
                rb.isKinematic = !ragdoll;
                rb.excludeLayers = excludeMask;

                Vector3 velocity = Vector3.zero;
                if (ragdoll && deathAnimationView != null)
                {
                    velocity = !CharacterModel.HidingObjectsDataInstance.IsInsideHidingObject()
                        ? deathAnimationView.GetForceViewDirection(i, CharacterContainer.Transfrom, _manager.Player.Character.Position)
                        : Vector3.zero;
                    velocity *= rb.mass;
                }

                if (rb.isKinematic)
                {
                    rb.MovePosition(rb.position + velocity);
                }
                else
                {
                    rb.linearVelocity = velocity;
                    rb.angularVelocity = Vector3.zero;
                }
            }

            if (ragdoll && deathAnimationView != null)
            {
                for (int i = 0; i < deathAnimationView.CutLimbs.Count && i < Limbs.Count; i++)
                {
                    bool cut = deathAnimationView.CutLimbs[i];
                    Limbs[i].CutLimb(cut);
                    if (cut && !string.IsNullOrEmpty(deathAnimationView.CutLimbsSound[i]))
                    {
                        _manager.SoundManager.PlaySound(deathAnimationView.CutLimbsSound[i], CharacterContainer.Transfrom);
                    }
                }
            }
            else
            {
                foreach (CharacterRagdollLimb limb in Limbs)
                {
                    limb.CutLimb(false);
                }
            }

            foreach (CharacterRagdollLimb limb in Limbs)
            {
                limb.CutLimbRigidbody.excludeLayers = excludeMask;
            }

            DropEquipment(IsWeaponControllerActivated ? _weaponController : _toolController);
        }

        // PORTED_RVA: 0x4b9fa34
        private void DropEquipment(EquipmentController equipment)
        {
            if (equipment != null)
            {
                equipment.DropPhysically();
            }
        }

        // PORTED_RVA: 0x4b9fab4
        public void SetRagdoll(bool ragdoll, Vector3[] forces, bool[] cutLimbs)
        {
            if (ragdoll)
            {
                SetLeftHandTransformIK(null, null);
            }

            _ragdollEnabled = ragdoll;
            _ragdollTimer = RagdollFreezeTime;
            _ragdollFreezed = false;
            if (CutLimbsContainer != null)
            {
                CutLimbsContainer.SetSafeActive(true);
            }

            CharacterContainer.Animator.enabled = !ragdoll;
            SetRigActive(ragdoll || RigActive);

            for (int i = 0; i < Ragdoll.Count && i < ControlledRagdollCount; i++)
            {
                Rigidbody rb = Ragdoll[i];
                rb.useGravity = ragdoll;
                rb.isKinematic = !ragdoll;
                rb.linearVelocity = ragdoll
                    ? CharacterContainer.Transfrom.TransformDirection(forces[i]) * rb.mass
                    : Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            if (ragdoll)
            {
                for (int i = 0; i < Limbs.Count; i++)
                {
                    Limbs[i].CutLimb(cutLimbs[i]);
                }
            }
            else
            {
                foreach (CharacterRagdollLimb limb in Limbs)
                {
                    limb.CutLimb(false);
                }
            }
        }

        // PORTED_RVA: 0x4b9911c
        public void SetRigActive(bool active)
        {
            if (RigObject != null)
            {
                RigObject.SetSafeActive(active);
            }
        }

        // PORTED_RVA: 0x4b98abc
        public void SetMoveModes(int moveModeNormal = 0, int moveModeSneak = 4)
        {
            _moveModeNormal = moveModeNormal;
            _moveModeSneak = moveModeSneak;
            UpdateMovementMode();
        }

        // PORTED_RVA: 0x4b96f28
        public void UpdateMovementMode()
        {
            if (CharacterContainer == null || !CharacterContainer.gameObject.activeInHierarchy)
            {
                return;
            }

            if (_draggingABox)
            {
                ChangeMovementMode(100);
            }
            else if (_pissMode)
            {
                ChangeMovementMode(WeaponContainer.WeaponMovementAnimation.Piss.GetHashCode());
            }
            else if (_coldMode)
            {
                ChangeMovementMode(9);
            }
            else if (_weaponController == null)
            {
                ChangeMovementMode(_sneakMode ? _moveModeSneak : _moveModeNormal);
            }
            else
            {
                ChangeMovementMode(_sneakMode
                    ? WeaponContainer.SneakAnimation.GetHashCode()
                    : WeaponContainer.MovementAnimation.GetHashCode());
            }
        }

        // PORTED_RVA: 0x4b9fedc
        private void ChangeMovementMode(int moveMode)
        {
            AnimatorSetInteger(_paramMoveMode, moveMode);
        }

        // PORTED_RVA: 0x4b9f5d4
        private bool IsStateTag(int stateTag, bool checkCurrent, bool checkNext)
        {
            bool isCurrent = checkCurrent && CharacterContainer.Animator.GetCurrentAnimatorStateInfo(0).tagHash == stateTag;
            bool isNext = checkNext && CharacterContainer.Animator.GetNextAnimatorStateInfo(0).tagHash == stateTag;
            return isCurrent || isNext;
        }

        // PORTED_RVA: 0x4b9e830
        private bool IsInActionState()
        {
            return IsStateTag(_stateTagActionIdle, true, true) || IsStateTag(_stateTagActionProcess, true, true);
        }

        // PORTED_RVA: 0x4b9f81c
        private bool TryCancelPendingAction(int actionParam)
        {
            if (actionParam == 0 ||
                actionParam == _paramActionStop ||
                actionParam == _paramCancelThrowItem ||
                !HasAnimatorParameter(actionParam))
            {
                return false;
            }

            if (!CharacterContainer.Animator.GetBool(actionParam))
            {
                return false;
            }

            AnimatorResetTrigger(actionParam);
            AnimatorResetTrigger(_paramActionProcess);
            return true;
        }

        // PORTED_RVA: 0x4b9feec
        public void EnterToilet()
        {
            AnimatorResetTrigger(_paramActionStop);
            AnimatorSetTrigger(_paramEnterToilet);
        }

        // PORTED_RVA: 0x4b9ace8
        public void SetWeaponIK(bool reset = false)
        {
            if (_draggingABox)
            {
                return;
            }

            if (!reset && IsWeaponControllerActivated)
            {
                WeaponContainer weaponContainer = _weaponController.WeaponContainer;
                switch (weaponContainer.MovementAnimation)
                {
                    case WeaponContainer.WeaponMovementAnimation.Free:
                    case WeaponContainer.WeaponMovementAnimation.OneHand:
                    case WeaponContainer.WeaponMovementAnimation.SneakFree:
                        SetLeftHandTransformIK(null, null);
                        break;
                    case WeaponContainer.WeaponMovementAnimation.Rifle:
                    case WeaponContainer.WeaponMovementAnimation.SneakRifle:
                        SetLeftHandTransformIK(weaponContainer.GetLeftHand0TargetIK(_gender), weaponContainer.GetLeftHand1TargetIK(_gender));
                        break;
                    case WeaponContainer.WeaponMovementAnimation.Heavy:
                    case WeaponContainer.WeaponMovementAnimation.Minigun:
                    case WeaponContainer.WeaponMovementAnimation.Bow:
                    case WeaponContainer.WeaponMovementAnimation.Crossbow:
                    case WeaponContainer.WeaponMovementAnimation.SneakCrossbow:
                    case WeaponContainer.WeaponMovementAnimation.SneakShieldAndWeapon:
                        SetLeftHandTransformIK(weaponContainer.GetLeftHand0TargetIK(_gender), null);
                        break;
                }
            }
            else
            {
                SetLeftHandTransformIK(null, null);
            }
        }

        // PORTED_RVA: 0x4b9a648
        public void SetLeftHandTransformIK(Transform leftHand0TransformIK, Transform leftHand1TransformIK)
        {
            _leftHand0TransformIK = leftHand0TransformIK;
            _leftHand1TransformIK = leftHand1TransformIK;
        }

        // PORTED_RVA: 0x4b9e364
        public void SetRightHandTransformIK(Transform rightHand0TransformIK, Transform rightHand1TransformIK, bool isIKRotate = true)
        {
            _rightHand0TransformIK = rightHand0TransformIK;
            _rightHand1TransformIK = rightHand1TransformIK;
            _isIKRotate = isIKRotate;
        }

        // PORTED_RVA: 0x4b9ff0c
        public void OnAnimatorIK(int layerIndex)
        {
            UpdateDualWeapon();

            if (_leftHand0TransformIK != null)
            {
                float weight = WeightSinus(CharacterContainer.Animator.GetFloat(_paramLeftHand0WeightIK));
                Vector3 pos = _leftHand0TransformIK.position;
                Quaternion rot = _leftHand0TransformIK.rotation;
                if (_leftHand1TransformIK != null)
                {
                    float weight1 = WeightSinus(CharacterContainer.Animator.GetFloat(_paramLeftHand1WeightIK));
                    weight = Mathf.Min(weight + weight1, 1f);
                    pos = Vector3.Lerp(pos, _leftHand1TransformIK.position, weight1);
                    rot = Quaternion.Lerp(rot, _leftHand1TransformIK.rotation, weight1);
                }

                CharacterContainer.Animator.SetIKPositionWeight(AvatarIKGoal.LeftHand, weight);
                CharacterContainer.Animator.SetIKPosition(AvatarIKGoal.LeftHand, pos);
                CharacterContainer.Animator.SetIKRotationWeight(AvatarIKGoal.LeftHand, weight);
                CharacterContainer.Animator.SetIKRotation(AvatarIKGoal.LeftHand, rot);
            }

            if (_rightHand0TransformIK != null)
            {
                float weight = WeightSinus(CharacterContainer.Animator.GetFloat(_paramRightHand0WeightIK));
                Vector3 pos = _rightHand0TransformIK.position;
                Quaternion rot = _rightHand0TransformIK.rotation;
                if (_rightHand1TransformIK != null)
                {
                    float weight1 = WeightSinus(CharacterContainer.Animator.GetFloat(_paramRightHand1WeightIK));
                    weight = Mathf.Min(weight + weight1, 1f);
                    pos = Vector3.Lerp(pos, _rightHand1TransformIK.position, weight1);
                    rot = Quaternion.Lerp(rot, _rightHand1TransformIK.rotation, weight1);
                }

                CharacterContainer.Animator.SetIKPositionWeight(AvatarIKGoal.RightHand, weight);
                CharacterContainer.Animator.SetIKPosition(AvatarIKGoal.RightHand, pos);
                CharacterContainer.Animator.SetIKRotationWeight(AvatarIKGoal.RightHand, _isIKRotate ? weight : 0f);
                CharacterContainer.Animator.SetIKRotation(AvatarIKGoal.RightHand, rot);
            }

            if (_enableLookAtTarget)
            {
                CharacterContainer.Animator.SetLookAtWeight(1f);
            }
            else
            {
                CharacterContainer.Animator.SetLookAtWeight(0f);
                if (_isPissing)
                {
                    Vector3 target = Quaternion.Euler(_gyroGravity.eulerAngles) * new Vector3(0f, 0.25f, 2f);
                    target.y = Mathf.Clamp(target.y, 0f, 1.5f);
                    CharacterContainer.Animator.SetLookAtWeight(0.5f);
                    _lookAtTargetPosition = target;
                }
                else
                {
                    _lookAtTargetPosition = new Vector3(0f, 1.5f, 2f);
                }
            }

            lookAtTargetPositionCurrent = Vector3.Lerp(lookAtTargetPositionCurrent, _lookAtTargetPosition, Time.deltaTime * 5f);
            CharacterContainer.Animator.SetLookAtPosition(CharacterContainer.Transfrom.TransformPoint(lookAtTargetPositionCurrent));
        }

        // PORTED_RVA: 0x4ba05f0
        public void UpdateDualWeapon()
        {
            if (IsWeaponControllerActivated && WeaponContainer.WeaponDualTransform != null && LeftHandTransform != null)
            {
                WeaponContainer.WeaponDualTransform.position = LeftHandTransform.position;
                WeaponContainer.WeaponDualTransform.rotation = LeftPalmTransform.rotation;
            }
        }

        // PORTED_RVA: 0x4ba074c
        public void StartMiniGame()
        {
            AnimatorSetTrigger(_paramActionFishingMinigame);
            if (_toolController.ToolContainer is FishingRodContainer rod)
            {
                rod.FishingController.StartMiniGame();
            }
        }

        // PORTED_RVA: 0x4ba07f0
        public void StartNibbling()
        {
            if (_toolController.ToolContainer is FishingRodContainer rod)
            {
                rod.FishingController.StartNibbling();
            }
        }

        // PORTED_RVA: 0x4ba0888
        public void StopNibbling()
        {
            if (_toolController.ToolContainer is FishingRodContainer rod)
            {
                rod.FishingController.StopNibbling();
            }
        }

        // PORTED_RVA: 0x4ba0920
        public void MissNibbling()
        {
            if (_toolController.ToolContainer is FishingRodContainer rod)
            {
                rod.FishingController.MissNibbling();
            }

            AnimatorSetTrigger(_paramActionMissNibbling);
        }

        // PORTED_RVA: 0x4ba09b8
        public void StartFishing(string fishingRod, float progress)
        {
            AnimatorSetTrigger(_paramActionFishing);
            SetTool(fishingRod);
            SwitchTool(true);
            if (_toolController.ToolContainer is FishingRodContainer rod)
            {
                rod.FishingController.StartFishing(CharacterContainer.Transfrom);
            }

            AnimatorResetTrigger(_paramActionStop);
            SetFishingState(0f, 0f, progress);
        }

        // PORTED_RVA: 0x4ba0b28
        public void SetFishingState(float x, float y, float progress)
        {
            AnimatorSetFloat(_fishingX, x);
            AnimatorSetFloat(_fishingY, y);
            if (_toolController.ToolContainer is FishingRodContainer rod)
            {
                rod.FishingController.FishingProgress(progress);
            }
        }

        // PORTED_RVA: 0x4ba0c08
        public void StopFishing(bool showFish, string fishId)
        {
            if (showFish)
            {
                AnimatorSetTrigger(_paramActionFishingEnd);
            }

            if (_toolController.ToolContainer is FishingRodContainer rod)
            {
                rod.FishingController.EndFishing(showFish, fishId);
            }
        }

        // PORTED_RVA: 0x4ba0ccc
        public void FishingFinal()
        {
            AnimatorSetTrigger(_paramActionStop);
        }

        // PORTED_RVA: 0x4ba0cd4
        public void HideFishingRod()
        {
            ActivateTool(false);
            ActivateWeapon(true);
        }

        // PORTED_RVA: 0x4ba0710
        private float WeightSinus(float weight)
        {
            float t = Mathf.Clamp01(weight * (Mathf.PI / 2f) - (Mathf.PI / 2f) + 1f);
            return t * t;
        }

        // PORTED_RVA: 0x4b9d880
        public void StopAnyAttackAnimation()
        {
            if (IsWeaponControllerActivated && WeaponContainer.WeaponTrail != null)
            {
                WeaponContainer.WeaponTrail.Deactivate();
            }

            if (IsWeaponControllerActivated && WeaponContainer.WeaponAnimator != null)
            {
                if (_currentBowAction != 0)
                {
                    WeaponContainer.WeaponAnimator.ResetTrigger(_currentBowAction);
                }

                WeaponContainer.WeaponAnimator.SetTrigger(_paramActionStop);
                _currentBowAction = _paramActionStop;
            }

            AnimatorResetTrigger(_currentActionParam);
            if (NeedClearLastAction)
            {
                AnimatorSetTrigger(_paramActionStop);
            }

            _currentActionParam = _paramActionStop;
        }

        // PORTED_RVA: 0x4ba0cf4
        public void FireRangeAttackAnimation(int hitState)
        {
            if (IsWeaponControllerActivated && WeaponContainer.WeaponAnimator != null)
            {
                if (_currentBowAction != 0)
                {
                    WeaponContainer.WeaponAnimator.ResetTrigger(_currentBowAction);
                }

                WeaponContainer.WeaponAnimator.SetTrigger(_paramActionAttackBowFire);
                _currentBowAction = _paramActionAttackBowFire;
                SetLeftHandTransformIK(WeaponContainer.GetLeftHand0TargetIK(_gender), null);
            }

            AnimatorResetTrigger(_paramActionAttackBowOvercharged);
            StartAction(_paramActionAttackBowFire, hitState, _attackSpeed);
        }

        // PORTED_RVA: 0x4ba0e30
        public void FullStopRangeAttackAnimation(int hitState)
        {
            if (IsWeaponControllerActivated && WeaponContainer.WeaponAnimator != null)
            {
                if (_currentBowAction != 0)
                {
                    WeaponContainer.WeaponAnimator.ResetTrigger(_currentBowAction);
                }

                WeaponContainer.WeaponAnimator.SetTrigger(_paramActionStop);
                _currentBowAction = _paramActionStop;
            }

            AnimatorResetTrigger(_paramActionAttackBowStart);
            AnimatorResetTrigger(_paramActionAttackBowOvercharged);
            AnimatorResetTrigger(_paramActionAttackBowFire);
            AnimatorSetTrigger(_paramActionStop);
        }

        // PORTED_RVA: 0x4ba0f38
        public void StopRangeAttackAnimation()
        {
            AnimatorResetTrigger(_paramActionAttackBowFire);
        }

        // PORTED_RVA: 0x4ba0f40
        public void StopOverchargedRangeAttackAnimation()
        {
            AnimatorResetTrigger(_paramActionAttackBowOvercharged);
        }

        // PORTED_RVA: 0x4ba0f48
        public void StartOverchargeAnimation(int hitState)
        {
            AnimatorResetTrigger(_paramActionAttackBowFire);
            if (IsWeaponControllerActivated && WeaponContainer.WeaponAnimator != null)
            {
                if (_currentBowAction != 0)
                {
                    WeaponContainer.WeaponAnimator.ResetTrigger(_currentBowAction);
                }

                WeaponContainer.WeaponAnimator.SetTrigger(_paramActionAttackBowOvercharged);
                _currentBowAction = _paramActionAttackBowOvercharged;
                SetLeftHandTransformIK(WeaponContainer.GetLeftHand0TargetIK(_gender), null);
            }

            StartAction(_paramActionAttackBowOvercharged, hitState, _attackSpeed);
        }

        // PORTED_RVA: 0x4ba1084
        public void StopBowAttackAnimation(int hitState)
        {
            if (IsWeaponControllerActivated && WeaponContainer.WeaponAnimator != null)
            {
                if (_currentBowAction != 0)
                {
                    WeaponContainer.WeaponAnimator.ResetTrigger(_currentBowAction);
                }

                WeaponContainer.WeaponAnimator.SetTrigger(_paramActionStop);
                _currentBowAction = _paramActionStop;
            }
        }

        // PORTED_RVA: 0x4b9c924
        public void SetActionStopTrigger()
        {
            TryCancelPendingAction(_currentActionParam);
            AnimatorSetTrigger(_paramActionStop);
        }

        // PORTED_RVA: 0x4ba1160
        public void WeaponTrailsOn()
        {
            if (_canDrawTrail && IsWeaponControllerActivated && WeaponContainer != null && WeaponContainer.WeaponTrail != null)
            {
                WeaponContainer.WeaponTrail.Activate();
            }
        }

        // PORTED_RVA: 0x4ba1248
        public void WeaponTrailsOff(float fadeTime = 0f)
        {
            if (!IsWeaponControllerActivated || WeaponContainer == null || WeaponContainer.WeaponTrail == null)
            {
                return;
            }

            if (Mathf.Approximately(fadeTime, 0f))
            {
                WeaponContainer.WeaponTrail.Deactivate();
            }
            else
            {
                WeaponContainer.WeaponTrail.StopSmoothly(fadeTime);
            }
        }

        // PORTED_RVA: 0x4ba13cc
        public void EnableTrail()
        {
            _canDrawTrail = true;
        }

        // PORTED_RVA: 0x4ba13d8
        public void DisableTrail()
        {
            _canDrawTrail = false;
        }

        // PORTED_RVA: 0x4ba13e0
        public void Dispose()
        {
            UnsetWeapon();
            DisposeDragBox();
            DisposeToolController();
        }

        // PORTED_RVA: 0x4b96ef8
        public void SwitchAnimatorController(RuntimeAnimatorController runtimeAnimatorController)
        {
            CharacterContainer.Animator.runtimeAnimatorController = runtimeAnimatorController;
            ClearActuallyExistingIntParameters();
        }

        // PORTED_RVA: 0x4ba1400
        public CharacterAnimatorController()
        {
        }
    }
}
