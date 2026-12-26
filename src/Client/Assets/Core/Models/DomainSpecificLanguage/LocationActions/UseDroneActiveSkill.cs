// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.UseDroneActiveSkill
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Linq;
using Assets.Core.Game.Battle.Location.Generation.LocationTerrain;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Location;
using Assets.Core.Models.Property;
using Assets.Core.Models.Resources;
using Assets.Core.Models.State;
using Assets.Core.Models.States;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Core.Models.LocationActions;
using Extensions;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class UseDroneActiveSkill : LocationObjectAction<UseDroneActiveSkillDescription>
    {
        private readonly LocationViewDescription _locationViewDescription;
        private readonly DpadModelView _dpadModelView;
        private readonly ConsumableResource _defecateResource;
        private readonly IStates _states;
        private readonly IState _startDpadActionState;
        private readonly IState _manualMoveState;
        private readonly IState _stunState;
        private readonly IState _playerDroneActiveState;
        private readonly int _obstacleMask;
        private double _elapsedTime;
        private float _maxDistance;
        private readonly IState _cancelActionState;
        private bool _cancelled;

        public CharacterModel CharacterModel
        {
            // PORTED_RVA: 0x45c1650
            get;
        }

        public InventoryStackDescription InventoryStackDescription
        {
            // PORTED_RVA: 0x45c1658
            get;
        }

        public Vector3 Direction
        {
            // PORTED_RVA: 0x45c1660
            get;
            // PORTED_RVA: 0x45c166c
            private set;
        }

        public float Speed
        {
            // PORTED_RVA: 0x45c1678
            get;
            // PORTED_RVA: 0x45c1680
            private set;
        }

        public bool IsWorkWithDpadComplete
        {
            // PORTED_RVA: 0x45c1688
            get;
            // PORTED_RVA: 0x45c1690
            private set;
        }

        public bool IsSneakThrow
        {
            // PORTED_RVA: 0x45c1698
            get => Speed < 0.1f && Description.IsSneakThrowSupported && _elapsedTime < Description.SneakThrowBoundTime;
        }

        // PORTED_RVA: 0x45c1724
        public UseDroneActiveSkill(UseDroneActiveSkillDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _dpadModelView = _context.ManagerModelView.GetQuickButtonDpadModelView(description.ItemSlot);
            _dpadModelView.SetInversion(description.Inverted);
            _locationViewDescription = context.References.LocationsView[context.LocationModel.Description.Id];
            CharacterModel = (CharacterModel)owner;
            InventoryStackDescription = CharacterModel.TaggedEquip[description.ItemSlot].Stack.GetDescription();
            _defecateResource = CharacterModel.Stats.Get<ConsumableResource>("defecate");
            _states = CharacterModel.States;
            _startDpadActionState = _states["start_quick_dpad_action"];
            _stunState = _states["stun"];
            _manualMoveState = _states["manual_move"];
            _cancelActionState = _states["cancel_action"];
            _playerDroneActiveState = _states["player_drone_active"];
            _obstacleMask = LayerMask.GetMask(Description.RaycastLayers);
        }

        // PORTED_RVA: 0x45c1d50
        protected override void OnInit()
        {
            _cancelled = false;
            _states.Activate(Description.ActivateState);
            _states.Activate("cancel_action");
            _maxDistance = (float)Description.MaxDistance.Generate(CharacterModel, _context.StandardArguments);
        }

        // PORTED_RVA: 0x45c1f44
        protected override void OnStart()
        {
            FillDirections();
            _states.Deactivate("player_stealth");
            IsWorkWithDpadComplete = false;
            _elapsedTime = 0.0;
            Attach();
        }

        // PORTED_RVA: 0x45c24f8
        public override void Update(double deltaTime)
        {
            if (IsWorkWithDpadComplete)
            {
                Complete();
                return;
            }
            Direction = _dpadModelView.Direction;
            Speed = _dpadModelView.Speed;
            if (Speed > 0.1f)
            {
                CharacterModel.SetRotation(Direction.normalized.RotationVector());
            }
            _elapsedTime += deltaTime;
            if (!IsSneakThrow)
            {
                CallOnUpdate(deltaTime);
            }
        }

        // PORTED_RVA: 0x45c2060
        private void Attach()
        {
            _manualMoveState.Changed += OnManualMoveStateChanged;
            _startDpadActionState.Changed += OnStartDpadAction;
            _context.ManagerModelView.DialogsModel.Dialogs.OnDialogShow += OnDialogShow;
            _context.ManagerModelView.BuilderModeModelView.OnOpenBuilderMode += OnOpenBuilderMode;
            _defecateResource.AmountChanged += OnDefecateChanged;
            _stunState.Changed += OnStunChanged;
            _cancelActionState.Changed += OnCancelAction;
            _playerDroneActiveState.Changed += OnPlayerDroneActiveStateChanged;
        }

        // PORTED_RVA: 0x45c26bc
        private void Detach()
        {
            _manualMoveState.Changed -= OnManualMoveStateChanged;
            _startDpadActionState.Changed -= OnStartDpadAction;
            _context.ManagerModelView.DialogsModel.Dialogs.OnDialogShow -= OnDialogShow;
            _context.ManagerModelView.BuilderModeModelView.OnOpenBuilderMode -= OnOpenBuilderMode;
            _defecateResource.AmountChanged -= OnDefecateChanged;
            _stunState.Changed -= OnStunChanged;
            _cancelActionState.Changed -= OnCancelAction;
            _playerDroneActiveState.Changed -= OnPlayerDroneActiveStateChanged;
        }

        // PORTED_RVA: 0x45c2b68
        private void OnPlayerDroneActiveStateChanged(IState state)
        {
            if (!state.Activated)
            {
                _cancelled = true;
                Complete();
            }
        }

        // PORTED_RVA: 0x45c2c44
        private void OnCancelAction(IState state)
        {
            _cancelled = true;
            Complete();
        }

        // PORTED_RVA: 0x45c2c94
        private bool IsTimeToDefecate()
        {
            return Math.Abs(_defecateResource.GetAmount() - _defecateResource.Maximum) < 0.001;
        }

        // PORTED_RVA: 0x45c2d38
        public Vector3 GetDestinationPosition()
        {
            Vector3 position = CharacterModel.Position + Direction * Speed * _maxDistance;
            return AdjustY(position);
        }

        // PORTED_RVA: 0x45c2d98
        private Vector3 AdjustY(Vector3 position)
        {
            return LocationGrounding.TryPutOnTheGround(_locationViewDescription, position);
        }

        // PORTED_RVA: 0x45c2e1c
        private void OnStunChanged(IState state)
        {
            if (state.Activated)
            {
                CancelAction();
            }
        }

        // PORTED_RVA: 0x45c2fc0
        private void OnDefecateChanged(IResource resource, double oldValue, double newValue)
        {
            if (IsTimeToDefecate())
            {
                CancelAction();
            }
        }

        // PORTED_RVA: 0x45c2fe4
        private void OnDialogShow(string dialogId)
        {
            CancelAction();
        }

        // PORTED_RVA: 0x45c2fe8
        private void OnManualMoveStateChanged(IState state)
        {
            if (state.Activated)
            {
                CancelAction();
            }
        }

        // PORTED_RVA: 0x45c30a4
        private void OnOpenBuilderMode()
        {
            CancelAction();
        }

        // PORTED_RVA: 0x45c2ed8
        private void CancelAction()
        {
            _states.Deactivate("ready_to_throw");
            Complete();
        }

        // PORTED_RVA: 0x45c30a8
        private void OnStartDpadAction(IState state)
        {
            IsWorkWithDpadComplete = true;
            if (IsSneakThrow)
            {
                _states.Activate("sneak_throw");
            }
            Complete();
        }

        // PORTED_RVA: 0x45c319c
        protected override void Completed()
        {
            _states.Deactivate(Description.ActivateState);
            if (!_cancelled)
            {
                TryToSetPointToLocation();
            }
            Detach();
        }

        // PORTED_RVA: 0x45c3274
        private void TryToSetPointToLocation()
        {
            Vector3 point;
            if (IsSneakThrow)
            {
                CharacterModel droneTarget = _context.LocationModel.Characters.FirstOrDefault(x => x.AvatarDescription.Id == Description.DroneAvatarId);
                if (droneTarget == null)
                {
                    return;
                }
                point = droneTarget.Position;
            }
            else
            {
                point = GetDestinationPosition();
                if (!CheckPoint(point))
                {
                    return;
                }
            }
            _context.LocationModel.AddPointOfInterest(Description.PointOfInterestId, point);
        }

        // PORTED_RVA: 0x45c33e4
        public bool CheckPoint(Vector3 point)
        {
            return CheckPoint(_context.LocationModel, CharacterModel.Position, point, Description.MaxOffsetFromNavmesh, _obstacleMask);
        }

        // PORTED_RVA: 0x45c3480
        public static bool CheckPoint(LocationModel location, Vector3 sourcePosition, Vector3 point, float maxOffsetFromNavmesh, int obstacleMask)
        {
            if (!CheckNavmeshIncludesPoint(point, maxOffsetFromNavmesh))
            {
                return false;
            }
            return CheckPointToRaycast(sourcePosition, point, 1f, obstacleMask) || location.FindPath(sourcePosition, point) != null;
        }

        // PORTED_RVA: 0x45c35b0
        private static bool CheckPointToRaycast(Vector3 startPosition, Vector3 targetPosition, float height, int obstacleMask)
        {
            Vector3 origin = new Vector3(startPosition.x, height, startPosition.z);
            Vector3 diff = new Vector3(targetPosition.x, height, targetPosition.z) - origin;
            return !Physics.Raycast(origin, diff.normalized, out RaycastHit _, diff.magnitude, obstacleMask);
        }

        // PORTED_RVA: 0x45c3578
        private static bool CheckNavmeshIncludesPoint(Vector3 point, float maxOffsetFromNavmesh)
        {
            return NavMesh.SamplePosition(point, out NavMeshHit _, maxOffsetFromNavmesh, NavMesh.AllAreas);
        }

        // PORTED_RVA: 0x45c2034
        private void FillDirections()
        {
            Direction = _dpadModelView.Direction;
            Speed = _dpadModelView.Speed;
        }

        // PORTED_RVA: 0x45c375c
        protected override void Disposed()
        {
            _states.Deactivate(Description.ActivateState);
            Detach();
        }
    }
}
