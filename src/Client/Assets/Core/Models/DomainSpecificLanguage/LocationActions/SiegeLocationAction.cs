// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.SiegeLocationAction
using Assets.Assets.Core.Models.LocationActions;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.State;
using Assets.Core.Models.Tool;
using Assets.Core.Models.Tuple;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class SiegeLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private readonly BattleContext _context;
        private readonly IBuilding _building;
        private readonly CharacterModel _character;
        private readonly Arguments.Arguments _useToolArguments;
        private readonly IState _cancelState;
        private TagDurabilityTool _tool;
        private IInventoryCell _cell;
        private bool _damaged;
        private double _elapsedTime;
        private float _gatherStartTime;
        private float _gatherEndingTime;
        private bool _hasNoTool;

        // PORTED_RVA: 0x45a2114
        // PORTED_RVA: 0x45a21b0
        public event WallOnDamaged OnDamaged;

        public CharacterModel Character
        {
            // PORTED_RVA: 0x45a224c
            get => _character;
        }

        public TagDurabilityTool Tool
        {
            // PORTED_RVA: 0x45a2254
            get => _tool;
        }

        public IBuilding Building
        {
            // PORTED_RVA: 0x45a225c
            get => _building;
        }

        public bool IsCanceled
        {
            // PORTED_RVA: 0x45a2264
            get;
            // PORTED_RVA: 0x45a226c
            private set;
        }

        // PORTED_RVA: 0x45a2274
        public SiegeLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _building = (IBuilding)target;
            _character = (CharacterModel)owner;
            _useToolArguments = new Arguments.Arguments();
            _useToolArguments.AddEntity("location", _context.LocationModel);
            _useToolArguments.AddEntity("player", _context.Player);
            _cancelState = _character.States["cancel_action"];
        }

        // PORTED_RVA: 0x45a2518
        protected override void OnInit()
        {
            if (!_building.FindDestructTool(_character, _context.LocationModel, out IInventoryStack toolStack, out _cell))
            {
                _hasNoTool = true;
                return;
            }
            _tool = new TagDurabilityTool(_context.References.Tools[toolStack.Id], (IDurabilityInventoryStack)toolStack);
        }

        // PORTED_RVA: 0x45a2740
        protected override void OnStart()
        {
            if (_hasNoTool)
            {
                Complete();
                return;
            }

            double speedModifier = _character.Stats["gathering_speed_modifier"].GetAmount();
            float startOffset = 0f;
            float endingOffset = 0f;
            if (_building.Description.SiegeTimeOffsets.ContainsKey(_tool.Description.Id))
            {
                CustomTuple<float, float> tuple = _building.Description.SiegeTimeOffsets[_tool.Description.Id];
                startOffset = tuple.Item1;
                endingOffset = tuple.Item2;
            }
            float speed = _tool.Description.SpeedModifier * (float)speedModifier;
            _gatherStartTime = startOffset + _tool.Description.StartTime / speed;
            _gatherEndingTime = endingOffset + _tool.Description.EndingTime / speed;
            _cell.StackAdded += OnToolCellChanged;
            _cell.StackRemoved += OnToolCellChanged;
            _cancelState.Changed += OnCancelChanged;
            _elapsedTime = 0d;
            _character.States.Deactivate("default");
            _character.States.Deactivate("player_stealth");
        }

        // PORTED_RVA: 0x45a2e68
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            _character.ClearDpadSpeed();
            if (_elapsedTime >= _gatherStartTime && !_damaged)
            {
                _elapsedTime = 0d;
                _damaged = true;
                _building.DamageBuilding(_context.Player, _context.LocationModel, _tool.Description.ToolDamage, _character == _context.Player.Character, string.Empty, _tool.Description.Id);
                int useCost = _building.Description.DestructTools.Get(_context.LocationModel)[_tool.Description.Id].GetValue();
                _tool.Use(_character, _useToolArguments, useCost);
                CallOnDamaged();
            }
            if (_elapsedTime >= _gatherEndingTime && _damaged)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x45a3240
        private void CallOnDamaged()
        {
            OnDamaged?.Invoke(_building.IsBroken, _tool);
        }

        // PORTED_RVA: 0x45a3314
        private void OnToolCellChanged(IInventoryCell cell, IInventoryStack stack)
        {
            if (!_damaged)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x45a3370
        private void OnCancelChanged(IState state)
        {
            IsCanceled = true;
            Complete();
        }

        // PORTED_RVA: 0x45a33c0
        protected override void Completed()
        {
            _cancelState.Changed -= OnCancelChanged;
            _character.States.Deactivate("busy");
            _character.States.Activate("default");
            base.Completed();
        }

        // PORTED_RVA: 0x45a35f8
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
