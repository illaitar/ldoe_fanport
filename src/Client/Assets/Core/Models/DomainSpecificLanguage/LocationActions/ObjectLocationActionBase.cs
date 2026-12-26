// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ObjectLocationActionBase
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.State;
using Assets.Core.Models.States;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public abstract class ObjectLocationActionBase : LocationActionBase<SimpleLocationActionDescription>
    {
        protected readonly BattleContext _context;
        protected readonly ILocationObject _owner;
        private readonly ILocationObject _target;
        protected readonly IReasoner _reasoner;
        private IState _cancelled;
        private IState _pressed;
        private IState _default;
        private bool _needMoveFinished;
        private bool _firstStart;
        private States.States _ownerStates;

        public IReasoner Reasoner
        {
            // PORTED_RVA: 0x457e0e4
            get => _reasoner;
        }

        // PORTED_RVA: 0x457e0ec
        protected ObjectLocationActionBase(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _owner = owner;
            _target = target;
            _reasoner = new Reasoner();
        }

        // PORTED_RVA: 0x457e1d4
        protected override void OnInit()
        {
            _firstStart = true;
            _ownerStates = _owner.GetProperty<States.States>("states");
            _ownerStates.Deactivate("auto");
            _cancelled = _ownerStates["cancel_action"];
            _pressed = _ownerStates[GetPressedStateId()];
            _default = _ownerStates["default"];
            _ownerStates.Activate(GetActionStateId());
            _needMoveFinished = CheckNeedToMove();
            _cancelled.Changed += OnCancelledChanged;
        }

        // PORTED_RVA: 0x457e4a8
        protected override void OnStart()
        {
        }

        protected abstract string GetActionStateId();

        protected abstract string GetPressedStateId();

        protected abstract bool CheckNeedToMove();

        protected abstract bool Interact();

        // PORTED_RVA: 0x457e4ac
        protected virtual ILocationObject GetTarget()
        {
            return _target;
        }

        // PORTED_RVA: 0x457e4b4
        protected virtual Vector3 GetTargetPosition(Vector3 characterPosition, ILocationObject currentTarget)
        {
            Bounds bounds = currentTarget.GetProperty<IPrimitiveProperty<Bounds>>("bounds").Value;
            Vector3 targetCenter = new Vector3(bounds.center.x, 0f, bounds.center.z);
            Vector3 direction = (characterPosition - targetCenter).normalized;
            Ray ray = new Ray(targetCenter, direction);
            bounds.IntersectRay(ray, out float distance);
            if (float.IsInfinity(distance))
            {
                distance = 0f;
            }

            return targetCenter - direction * (distance - 0.1f);
        }

        // PORTED_RVA: 0x457e7a4
        private void OnCancelledChanged(IState state)
        {
            _cancelled.Changed -= OnCancelledChanged;
            _reasoner.Clear();
            Complete();
        }

        // PORTED_RVA: 0x457e930
        public override void Update(double deltaTime)
        {
            if (!_default.Activated)
            {
                return;
            }

            _reasoner.Clear();
            if (_firstStart)
            {
                _firstStart = false;
            }
            else if (_needMoveFinished)
            {
                _needMoveFinished = false;
            }
            else if (!_pressed.Activated)
            {
                Complete();
                return;
            }

            TryInteract();
        }

        // PORTED_RVA: 0x457eb1c
        private void TryInteract()
        {
            if (!Interact())
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x457eb88
        protected override void Completed()
        {
            base.Completed();
            _ownerStates.Deactivate(GetActionStateId());
        }

        // PORTED_RVA: 0x457ec00
        protected override void Disposed()
        {
            _cancelled.Changed -= OnCancelledChanged;
        }
    }
}
