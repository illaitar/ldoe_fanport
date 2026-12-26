// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.SiegeObjectByC4LocationAction
using System.Collections.Generic;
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
    public class SiegeObjectByC4LocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private const string SwampAtvLocationId = "swamp_atv_location";
        private const string SwampAtvCategory = "swamp_atv";
        private const string MapObjectsAction = "map_objects";
        private const string C4UseLabel = "c4_use";
        private readonly BattleContext _context;
        private readonly LocationObjectModel _target;
        private readonly CharacterModel _character;
        private readonly ObjectHealthComponentDescription _health;
        private readonly Arguments.Arguments _useToolArguments;
        private readonly ObjectDestructToolsComponentDescription _tools;
        private readonly ITriggerComponentDescription _objectTrigger;
        private ITool _tool;
        private IInventoryCell _cell;
        private bool _damaged;
        private double _elapsedTime;
        private float _gatherStartTime;
        private float _gatherEndingTime;
        private IState _cancelled;
        private IState _cancelState;

        // PORTED_RVA: 0x45a37a0
        // PORTED_RVA: 0x45a383c
        public event WallOnDamaged OnDamaged;

        public CharacterModel Character
        {
            // PORTED_RVA: 0x45a38d8
            get => _character;
        }

        public ITool Tool
        {
            // PORTED_RVA: 0x45a38e0
            get => _tool;
        }

        public ILocationObject Target
        {
            // PORTED_RVA: 0x45a38e8
            get => _target;
        }

        // PORTED_RVA: 0x45a38f0
        public SiegeObjectByC4LocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, LocationObjectModel target)
            : base(description, context, owner, target)
        {
            _context = context;
            _target = target;
            _character = (CharacterModel)owner;
            _health = _target.Description.Components.Get<ObjectHealthComponentDescription>("object_health");
            _tools = _target.Description.Components.Get<ObjectDestructToolsComponentDescription>("destruct_tools");
            _objectTrigger = _target.Description.Components.Get<ITriggerComponentDescription>("location_trigger");
            _useToolArguments = new Arguments.Arguments();
            _useToolArguments.AddEntity("location", _context.LocationModel);
            _useToolArguments.AddEntity("player", _context.Player);
            _cancelState = _character.States["cancel_action"];
            _cancelState.Changed += OnCancelChanged;
        }

        // PORTED_RVA: 0x45a3ce4
        private void OnCancelChanged(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x45a3d2c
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
            _character.States.Activate("in_process");
            _character.States.Deactivate("default");
            _character.States.Deactivate("player_stealth");
        }

        // PORTED_RVA: 0x45a42e4
        private ITool GetTool(IInventoryStack stack)
        {
            if (stack is IDurabilityInventoryStack durabilityStack)
            {
                return new TagDurabilityTool(_context.References.Tools[stack.Id], durabilityStack);
            }
            return new TagTool(_context.References.Tools[stack.Id], stack);
        }

        // PORTED_RVA: 0x45a44ec
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x45a44f0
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
                SiegeC4LocationActionDescription c4Description = _context.References.LocationActions.Get<SiegeC4LocationActionDescription>("c4_explosive");
                C4ExplosiveLocationAction c4Action = new C4ExplosiveLocationAction(c4Description, _context, _character, _target);
                _context.LocationModel.Actions.AddAction(c4Action);
                TrySendSwampAtvC4UseTrack();
            }
            if (_elapsedTime >= _gatherEndingTime && _damaged)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x45a46c0
        private void TrySendSwampAtvC4UseTrack()
        {
            if (_context.LocationModel.Id != SwampAtvLocationId)
            {
                return;
            }
            string poiId = _context.AnalyticsManager.GetPointOfInterestId(_target);
            if (string.IsNullOrEmpty(poiId))
            {
                return;
            }
            Dictionary<string, object> fields = new Dictionary<string, object>
            {
                { "sublabel_2", poiId }
            };
            _context.AnalyticsManager.CustomTrack(true, true, SwampAtvCategory, MapObjectsAction, C4UseLabel, 1, string.Empty, fields);
        }

        // PORTED_RVA: 0x45a485c
        protected virtual void LookAtTarget()
        {
            Vector3 direction = (_target.GetProperty<PrimitiveProperty<Vector3>>("position").Value - _character.Position).normalized;
            _character.SetRotation(direction.RotationVector(), true);
        }

        // PORTED_RVA: 0x45a4a60
        private void CallOnDamaged(int health)
        {
            OnDamaged?.Invoke(health <= 0, _tool);
        }

        // PORTED_RVA: 0x45a4a8c
        private void OnToolCellChanged(IInventoryCell cell, IInventoryStack stack)
        {
            if (!_damaged)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x45a4ae8
        protected override void Completed()
        {
            _character.States.Deactivate("busy");
            _character.States.Deactivate("in_process");
            _character.States.Activate("default");
            _cancelState.Changed -= OnCancelChanged;
            base.Completed();
        }

        // PORTED_RVA: 0x45a4db0
        protected override void Disposed()
        {
            if (_cell == null)
            {
                return;
            }
            _cell.StackAdded -= OnToolCellChanged;
            _cell.StackRemoved -= OnToolCellChanged;
        }
    }
}
