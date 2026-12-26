// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ThrowItemLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryItemBehaviour;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Property;
using Assets.Core.Models.Resources;
using Assets.Core.Models.State;
using Assets.Core.Models.States;
using Assets.Core.Models.ThrowableItems;
using Assets.Core.Models.Users.LocationObject;
using Core.Models.LocationActions;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ThrowItemLocationAction : LocationObjectAction<ThrowItemLocationActionDescription>
    {
        private readonly IStates _states;
        private readonly IState _readyToThrowState;
        protected float _quickDpadAngle;
        private double _elapsedTime;
        private bool _isThrown;
        private bool _canThrow;
        private IState _stunState;
        private ConsumableResource _defecateResource;
        private bool _drawn;
        private FloatProperty _itemTimeProperty;

        // PORTED_RVA: 0x45b7210
        // PORTED_RVA: 0x45b72ac
        public event Action OnThrowItem;

        // PORTED_RVA: 0x45b7348
        // PORTED_RVA: 0x45b73e4
        public event Action OnReadyToThrow;

        // PORTED_RVA: 0x45b7480
        // PORTED_RVA: 0x45b751c
        public event Action OnUpdatePosition;

        // PORTED_RVA: 0x45b75b8
        // PORTED_RVA: 0x45b7654
        public event Action OnTotalThrowTimeExpired;

        // PORTED_RVA: 0x45b76f0
        // PORTED_RVA: 0x45b778c
        public event Action OnObjectDrawn;

        public ILocationObject Target
        {
            // PORTED_RVA: 0x45b7828
            get => _target;
        }

        public CharacterModel CharacterModel
        {
            // PORTED_RVA: 0x45b7830
            get;
            // PORTED_RVA: 0x45b7838
            private set;
        }

        public InventoryStackDescription InventoryStackDescription
        {
            // PORTED_RVA: 0x45b7840
            get;
            // PORTED_RVA: 0x45b7848
            private set;
        }

        public ThrowableItem Item
        {
            // PORTED_RVA: 0x45b7850
            get;
            // PORTED_RVA: 0x45b7858
            private set;
        }

        public bool IsReadyToSneakThrow
        {
            // PORTED_RVA: 0x45b7860
            get;
            // PORTED_RVA: 0x45b7868
            private set;
        }

        public bool IsReadyToThrow
        {
            // PORTED_RVA: 0x45b7870
            get;
            // PORTED_RVA: 0x45b7878
            private set;
        }

        public bool IsTotalThrowTimeExpired
        {
            // PORTED_RVA: 0x45b7880
            get;
            // PORTED_RVA: 0x45b7888
            private set;
        }

        public bool Drawn
        {
            // PORTED_RVA: 0x45b7890
            get => _drawn;
        }

        // PORTED_RVA: 0x45b7898
        public ThrowItemLocationAction(ThrowItemLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _states = owner.GetProperty<IStates>("states");
            _readyToThrowState = _states["ready_to_throw"];
            CharacterModel = (CharacterModel)owner;
            InventoryStackDescription = CharacterModel.TaggedEquip[description.Slot].Stack.GetDescription();
        }

        // PORTED_RVA: 0x45b7b70
        protected override void OnInit()
        {
            _states.Deactivate("default");
            _states.Activate("start_quick_dpad_action");
            _states.Activate("busy");
            IsReadyToSneakThrow = _states["sneak_throw"].Activated;
            _defecateResource = CharacterModel.Stats.Get<ConsumableResource>("defecate");
            _quickDpadAngle = _context.ManagerModelView.GetQuickButtonDpadModelView(Description.Slot).Rotation;
            _elapsedTime = 0d;
            _isThrown = false;
            _canThrow = false;
            IsReadyToThrow = false;
            IsTotalThrowTimeExpired = false;
            CheckWalls();
            LookAtTarget();
            Item = new ThrowableItem(
                InventoryStackDescription.Id,
                _context.LocationModel.Context,
                CharacterModel,
                _context.References.LocationObjectDescriptions[InventoryStackDescription.Id]);
            _itemTimeProperty = Item.GetProperty<FloatProperty>("time");
            if (_readyToThrowState.Activated)
            {
                IsReadyToThrow = true;
            }
            else
            {
                _readyToThrowState.Changed += OnReadyToThrowStateChanged;
            }
            Attach();
        }

        // PORTED_RVA: 0x45b8848
        private bool IsTimeToDefecate()
        {
            return Math.Abs(_defecateResource.GetAmount() - _defecateResource.Maximum) < 0.001;
        }

        // PORTED_RVA: 0x45b8540
        private void Attach()
        {
            _stunState = CharacterModel.States["stun"];
            _stunState.Changed += OnStunChanged;
            _defecateResource.AmountChanged += OnDefecateChanged;
            Item.GetProperty<BoolProperty>("drown").Changed += OnDrawn;
            Item.OnEnterCollision += ItemCollisionEnter;
        }

        // PORTED_RVA: 0x45b88ec
        private void Detach()
        {
            _readyToThrowState.Changed -= OnReadyToThrowStateChanged;
            _stunState.Changed -= OnStunChanged;
            _defecateResource.AmountChanged -= OnDefecateChanged;
            Item.GetProperty<BoolProperty>("drown").Changed -= OnDrawn;
            Item.OnEnterCollision -= ItemCollisionEnter;
        }

        // PORTED_RVA: 0x45b8be8
        private void ItemCollisionEnter(ThrowableItem _, int __)
        {
            if (InventoryStackDescription.ThrowData.ContactExplosion)
            {
                Item.CallUse(_owner);
                OnTotalThrowTimeExpired?.Invoke();
                Complete();
            }
        }

        // PORTED_RVA: 0x45b8c84
        private void OnDrawn(IProperty property)
        {
            CallDrawn();
            _drawn = true;
        }

        // PORTED_RVA: 0x45b8cb4
        private void CallDrawn()
        {
            OnObjectDrawn?.Invoke();
        }

        // PORTED_RVA: 0x45b8cd0
        private void OnDefecateChanged(IResource resource, double oldValue, double newValue)
        {
            if (!_isThrown && IsTimeToDefecate())
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x45b8d38
        private void OnStunChanged(IState state)
        {
            if (state.Activated && !_isThrown)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x45b8188
        private void CheckWalls()
        {
            Quaternion rotation = Target == null || _context.ManagerModelView.GetQuickButtonDpadModelView(Description.Slot).Speed > 0.1
                ? Quaternion.Euler(CharacterModel.Rotation)
                : Quaternion.LookRotation(Target.GetProperty<Vector3Property>("position").Value - CharacterModel.Position);
            int obstacleLayer = LayerMask.NameToLayer("Obstacle");
            int attackColliderLayer = LayerMask.NameToLayer("AttackCollider");
            Vector3 origin = CharacterModel.Position + rotation * Description.ThrowPointCheck;
            Vector3 direction = rotation * Vector3.forward;
            _canThrow = !Physics.Raycast(origin, direction, Description.CheckDistance, (1 << attackColliderLayer) | (1 << obstacleLayer));
        }

        // PORTED_RVA: 0x45b8e14
        public override void Update(double deltaTime)
        {
            if (!IsReadyToSneakThrow && !IsReadyToThrow)
            {
                return;
            }
            _elapsedTime += deltaTime;
            _itemTimeProperty.Value = InventoryStackDescription.ThrowData.LifeTime - (float)_elapsedTime;
            CallOnUpdate(deltaTime);
            CheckLifeTime();
            if (CheckThrowItem())
            {
                ThrowItem();
            }
            else if (_isThrown && !IsTotalThrowTimeExpired && _elapsedTime > InventoryStackDescription.ThrowData.TotalThrowTime)
            {
                IsTotalThrowTimeExpired = true;
                _states.Deactivate("default");
                _states.Activate("busy");
                OnTotalThrowTimeExpired?.Invoke();
                if (!_canThrow)
                {
                    Complete();
                }
            }
        }

        // PORTED_RVA: 0x45b94a4
        protected virtual void LookAtTarget()
        {
            if (_context.ManagerModelView.GetQuickButtonDpadModelView(Description.Slot).Speed >= 0.1)
            {
                CharacterModel.SetRotation(new Vector3(0f, _quickDpadAngle, 0f));
                return;
            }
            Vector3 direction = Target.GetProperty<Vector3Property>("position").Value - CharacterModel.Position;
            CharacterModel.SetRotation(direction.normalized.RotationVector());
        }

        // PORTED_RVA: 0x45b970c
        private void OnReadyToThrowStateChanged(IState state)
        {
            if (state.Activated)
            {
                OnReadyToThrow?.Invoke();
                IsReadyToThrow = true;
            }
        }

        // PORTED_RVA: 0x45b8fdc
        private void CheckLifeTime()
        {
            CallUpdateItemPosition();
            if (_elapsedTime >= InventoryStackDescription.ThrowData.LifeTime)
            {
                if (_canThrow && !_drawn)
                {
                    Item.CallUse(_owner);
                }
                Complete();
            }
        }

        // PORTED_RVA: 0x45b9094
        private bool CheckThrowItem()
        {
            bool sneakReady = IsReadyToSneakThrow && _elapsedTime > InventoryStackDescription.ThrowData.SneakThrowingTime;
            bool normalReady = IsReadyToThrow && _elapsedTime > InventoryStackDescription.ThrowData.ThrowingTime;
            return !_isThrown && (normalReady || sneakReady);
        }

        // PORTED_RVA: 0x45b9110
        private void ThrowItem()
        {
            _isThrown = true;
            _states.Deactivate("ready_to_throw");
            _states.Deactivate("sneak_throw");
            if (!_canThrow)
            {
                return;
            }
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddEntity("character", _context.Player.Character);
            arguments.AddEntity("location", _context.LocationModel);
            IInventoryItemBehaviour useBehaviour = InventoryStackDescription.UseBehaviour;
            if (useBehaviour.Check(_context.Player, arguments))
            {
                useBehaviour.Use(
                    _context.Player,
                    _context.LocationModel,
                    CharacterModel,
                    CharacterModel.Inventories,
                    _context.References,
                    CharacterModel.TaggedEquip[Description.Slot].Stack);
            }
            OnThrowItem?.Invoke();
        }

        // PORTED_RVA: 0x45b97d8
        private void CallUpdateItemPosition()
        {
            OnUpdatePosition?.Invoke();
        }

        // PORTED_RVA: 0x45b97f4
        protected override void Completed()
        {
            Detach();
            base.Completed();
        }

        // PORTED_RVA: 0x45b9844
        protected override void Disposed()
        {
            Detach();
            if (!IsTotalThrowTimeExpired)
            {
                _states.Deactivate("busy");
                _states.Activate("default");
            }
        }
    }
}
