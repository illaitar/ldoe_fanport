// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.BunkerSiegeLocationAction
using Assets.Any;
using Assets.Assets.Core.Models.LocationActions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Property;
using Assets.Core.Models.State;
using Assets.Core.Models.Tool;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class BunkerSiegeLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private readonly BattleContext _context;
        private readonly ILocationObject _target;
        private readonly CharacterModel _character;
        private readonly Arguments.Arguments _useToolArguments;
        private TagDurabilityTool _tool;
        private IInventoryCell _cell;
        private bool _damaged;
        private double _elapsedTime;
        private float _gatherStartTime;
        private float _gatherEndingTime;
        private int _seageToolUseModifier;
        private IState _cancelled;
        private IState _cancelState;
        private bool _hasNoTool;

        // PORTED_RVA: 0x452bdec
        // PORTED_RVA: 0x452be88
        public event WallOnDamaged OnDamaged;

        // PORTED_RVA: 0x452bf24
        public CharacterModel Character => _character;

        // PORTED_RVA: 0x452bf2c
        public TagDurabilityTool Tool => _tool;

        // PORTED_RVA: 0x452bf34
        public ILocationObject Target => _target;

        // PORTED_RVA: 0x452bf3c
        public BunkerSiegeLocationAction(
            SimpleLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _target = target;
            _character = (CharacterModel)owner;
            _seageToolUseModifier = 9;
            _useToolArguments = new Arguments.Arguments();
            _useToolArguments.AddEntity("location", _context.LocationModel);
            _useToolArguments.AddEntity("player", _context.Player);
            _cancelState = _character.States["cancel_action"];
            _cancelState.Changed += OnCancelChanged;
        }

        // PORTED_RVA: 0x452c23c
        private void OnCancelChanged(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x452c284
        protected override void OnInit()
        {
            string toolId = _target.GetProperty<IPrimitiveProperty<string>>("destruct_tool").Value;
            if (!FindTool(toolId, _character, out IInventoryStack toolStack, out _cell))
            {
                _hasNoTool = true;
                return;
            }

            ToolDescription toolDescription = _context.References.Tools[toolStack.Id];
            _tool = new TagDurabilityTool(toolDescription, (IDurabilityInventoryStack)toolStack);
        }

        // PORTED_RVA: 0x452cce8
        protected override void OnStart()
        {
            if (_hasNoTool)
            {
                Complete();
                return;
            }

            float speed = _tool.Description.SpeedModifier * (float)_character.Stats["gathering_speed_modifier"].GetAmount();
            _gatherStartTime = _tool.Description.StartTime / speed;
            _gatherEndingTime = _tool.Description.EndingTime / speed;
            _cell.StackAdded += OnToolCellChanged;
            _cell.StackRemoved += OnToolCellChanged;
            _elapsedTime = 0.0;
            _character.States.Activate("busy");
            _character.States.Deactivate("default");
            _character.States.Deactivate("player_stealth");
        }

        // PORTED_RVA: 0x452c544
        private bool FindTool(string id, CharacterModel character, out IInventoryStack toolStack, out IInventoryCell toolCell)
        {
            toolStack = null;
            toolCell = null;
            if (string.IsNullOrEmpty(id))
            {
                return false;
            }

            foreach (InventoryModels.Inventory.IInventory inventory in new MergeEnumerable<InventoryModels.Inventory.IInventory>(character.Inventories.InventoryParts, character.Equip.InventoryParts))
            {
                foreach (IInventoryCell cell in inventory.Cells)
                {
                    if (!cell.IsEmpty() && cell.Stack.Id == id)
                    {
                        toolStack = cell.Stack;
                        toolCell = cell;
                        return true;
                    }
                }
            }

            return false;
        }

        // PORTED_RVA: 0x452d1a0
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            _character.ClearDpadSpeed();
            LookAtTarget();
            if (_elapsedTime >= _gatherStartTime && !_damaged)
            {
                _elapsedTime = 0.0;
                _damaged = true;
                _tool.Use(_character, _useToolArguments, _seageToolUseModifier);
                CallOnDamaged();
            }

            if (_elapsedTime >= _gatherEndingTime && _damaged)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x452d3d4
        protected virtual void LookAtTarget()
        {
            Vector3 direction = (_target.GetProperty<PrimitiveProperty<Vector3>>("position").Value - _character.Position).normalized;
            _character.SetRotation(direction.RotationVector());
        }

        // PORTED_RVA: 0x452d2b4
        private void CallOnDamaged()
        {
            OnDamaged?.Invoke(_target.GetProperty<PrimitiveProperty<bool>>("is_broken").Value, _tool);
        }

        // PORTED_RVA: 0x452d5d8
        private void OnToolCellChanged(IInventoryCell cell, IInventoryStack stack)
        {
            if (!_damaged)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x452d634
        protected override void Completed()
        {
            _character.States.Deactivate("busy");
            _character.States.Activate("default");
            _cancelState.Changed -= OnCancelChanged;
            base.Completed();
        }

        // PORTED_RVA: 0x452d874
        protected override void Disposed()
        {
            _cell.StackAdded -= OnToolCellChanged;
            _cell.StackRemoved -= OnToolCellChanged;
        }
    }
}
