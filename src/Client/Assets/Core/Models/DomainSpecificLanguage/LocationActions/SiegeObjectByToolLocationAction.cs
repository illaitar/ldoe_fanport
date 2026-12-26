// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.SiegeObjectByToolLocationAction
using Assets.Assets.Core.Models.LocationActions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Property;
using Assets.Core.Models.State;
using Assets.Core.Models.Tool;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class SiegeObjectByToolLocationAction : LocationActionBase<SiegeObjectByToolLocationActionDescription>
    {
        private readonly IState _cancelState;
        private readonly BattleContext _context;
        private readonly CharacterModel _character;
        private readonly LocationObjectModel _target;
        private readonly Arguments.Arguments _arguments;
        private readonly Arguments.Arguments _useToolArguments;
        private readonly ObjectHealthComponentDescription _health;
        private readonly ITriggerComponentDescription _objectTrigger;
        private readonly ObjectDestructToolsComponentDescription _tools;
        private ITool _tool;
        private IState _cancelled;
        private IInventoryCell _cell;
        private bool _damaged;
        private double _elapsedTime;
        private float _gatherStartTime;
        private float _gatherEndingTime;

        // PORTED_RVA: 0x45a4f58
        // PORTED_RVA: 0x45a4ff4
        public event WallOnDamaged OnDamaged;

        public CharacterModel Character
        {
            // PORTED_RVA: 0x45a5090
            get => _character;
        }

        public ITool Tool
        {
            // PORTED_RVA: 0x45a5098
            get => _tool;
        }

        public ILocationObject Target
        {
            // PORTED_RVA: 0x45a50a0
            get => _target;
        }

        // PORTED_RVA: 0x45a50a8
        public SiegeObjectByToolLocationAction(SiegeObjectByToolLocationActionDescription description, BattleContext context, ILocationObject owner, LocationObjectModel target)
            : base(description, context, owner, target)
        {
            _context = context;
            _target = target;
            _character = (CharacterModel)owner;
            _arguments = new Arguments.Arguments();
            _arguments.AddObject("location_object", _target);
            _arguments.AddEntity("character", _character);
            _arguments.AddEntity("location", _context.LocationModel);
            _arguments.AddEntity("player", _context.Player);
            _health = _target.Description.Components.Get<ObjectHealthComponentDescription>("object_health");
            _tools = _target.Description.Components.Get<ObjectDestructToolsComponentDescription>("destruct_tools");
            _objectTrigger = _target.Description.Components.Get<ITriggerComponentDescription>("location_trigger");
            _useToolArguments = new Arguments.Arguments();
            _useToolArguments.AddEntity("location", _context.LocationModel);
            _useToolArguments.AddEntity("player", _context.Player);
            _cancelState = _character.States["cancel_action"];
            _cancelState.Changed += OnCancelChanged;
        }

        // PORTED_RVA: 0x45a5554
        private void OnCancelChanged(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x45a559c
        protected override void OnInit()
        {
            _tools.FindTool(_character, out IInventoryStack stack, out _cell);
            _tool = GetTool(stack);
            float speed = _tool.Description.SpeedModifier * (float)_character.Stats["gathering_speed_modifier"].GetAmount();
            _gatherStartTime = _tool.Description.StartTime / speed;
            _gatherEndingTime = _tool.Description.EndingTime / speed;
            _cell.StackAdded += OnToolCellChanged;
            _cell.StackRemoved += OnToolCellChanged;
            _elapsedTime = 0d;
            _character.States.Activate("busy");
            _character.States.Deactivate("default");
            _character.States.Deactivate("player_stealth");
        }

        // PORTED_RVA: 0x45a5acc
        private ITool GetTool(IInventoryStack stack)
        {
            if (stack is IDurabilityInventoryStack durabilityStack)
            {
                return new TagDurabilityTool(_context.References.Tools[stack.Id], durabilityStack);
            }
            return new TagTool(_context.References.Tools[stack.Id], stack);
        }

        // PORTED_RVA: 0x45a5cd4
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x45a5cd8
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            _character.ClearDpadSpeed();
            LookAtTarget();
            if (_elapsedTime >= _gatherStartTime && !_damaged)
            {
                _elapsedTime = 0d;
                _damaged = true;
                _tools.UseTool(_tool, _character, _useToolArguments);
                int damage = _tools.GetDamage(_tool);
                int health = _health.Change(_context.LocationModel, _target, -damage, DamageSource.Other);
                if (health <= 0)
                {
                    _objectTrigger.SetTrigger(_context.LocationModel, _target, true);
                    Description.DestroyReward.Award(_context.Player, _arguments);
                }
                CallOnDamaged(health);
            }
            if (_elapsedTime >= _gatherEndingTime && _damaged)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x45a5f88
        private void CallOnDamaged(int health)
        {
            OnDamaged?.Invoke(health <= 0, _tool);
        }

        // PORTED_RVA: 0x45a5fb4
        protected virtual void LookAtTarget()
        {
            Vector3 direction = (_target.GetProperty<PrimitiveProperty<Vector3>>("position").Value - _character.Position).normalized;
            _character.SetRotation(direction.RotationVector(), true);
        }

        // PORTED_RVA: 0x45a61b8
        private void OnToolCellChanged(IInventoryCell cell, IInventoryStack stack)
        {
            if (!_damaged)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x45a6214
        protected override void Completed()
        {
            _character.States.Deactivate("busy");
            _character.States.Activate("default");
            _cancelState.Changed -= OnCancelChanged;
            base.Completed();
        }

        // PORTED_RVA: 0x45a6454
        protected override void Disposed()
        {
            if (_cell != null)
            {
                _cell.StackAdded -= OnToolCellChanged;
                _cell.StackRemoved -= OnToolCellChanged;
            }
            _arguments.Clear();
        }
    }
}
