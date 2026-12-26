// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.StartSiegeC4LocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Property;
using Assets.Core.Models.State;
using Assets.Core.Models.Tool;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class StartSiegeC4LocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private readonly BattleContext _context;
        private readonly IBuilding _building;
        private readonly CharacterModel _character;
        private readonly Arguments.Arguments _useToolArguments;
        private readonly IState _cancelState;
        private ITool _tool;
        private float _gatherTime;
        private IInventoryCell _cell;
        private bool _damaged;
        private double _elapsedTime;
        private float _gatherEndingSpeed;
        private bool _hasNoTool;

        public IBuilding Building
        {
            // PORTED_RVA: 0x45af3d4
            get => _building;
        }

        public CharacterModel Character
        {
            // PORTED_RVA: 0x45af3dc
            get => _character;
        }

        public ITool Tool
        {
            // PORTED_RVA: 0x45af3e4
            get => _tool;
        }

        public bool IsCanceled
        {
            // PORTED_RVA: 0x45af3ec
            get;
            // PORTED_RVA: 0x45af3f4
            private set;
        }

        // PORTED_RVA: 0x45af3fc
        public StartSiegeC4LocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target) : base(description, context, owner, target)
        {
            _context = context;
            _character = (CharacterModel)owner;
            _building = (IBuilding)target;
            _useToolArguments = new Arguments.Arguments();
            _useToolArguments.AddEntity("location", context.LocationModel);
            _useToolArguments.AddEntity("player", context.Player);
            _cancelState = _character.States["cancel_action"];
        }

        // PORTED_RVA: 0x45af6a0
        protected override void OnInit()
        {
            if (!_building.FindDestructTool(_character, _context.LocationModel, out IInventoryStack toolStack, out _cell) || !(toolStack is LimitedInventoryStack limitedStack))
            {
                _hasNoTool = true;
                return;
            }

            ToolDescription descr = _context.References.Tools[limitedStack.Id];
            _tool = new LimitedInventoryTool(descr, limitedStack);
        }

        // PORTED_RVA: 0x45af8b8
        protected override void OnStart()
        {
            if (_hasNoTool)
            {
                Complete();
                return;
            }

            ToolDescription descr = _tool.Description;
            double speedModifier = _character.Stats["gathering_speed_modifier"].GetAmount();
            float speed = descr.SpeedModifier * (float)speedModifier;
            _gatherTime = descr.StartTime / speed;
            _gatherEndingSpeed = descr.EndingTime / speed;

            _cell.StackAdded += OnToolCellChanged;
            _cell.StackRemoved += OnToolCellChanged;
            _cancelState.Changed += OnCancelChanged;
            _elapsedTime = 0.0;

            _character.States.Deactivate("default");
            _character.States.Deactivate("pressed");
            _character.States.Deactivate("player_stealth");
        }

        // PORTED_RVA: 0x45afe90
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            _character.ClearDpadSpeed();

            if (_elapsedTime >= _gatherTime && !_damaged)
            {
                _damaged = true;
                int amount = _building.Description.DestructTools.Get(_context.LocationModel)[_tool.Description.Id].GetValue();
                _tool.Use(_character, _useToolArguments, amount);

                SiegeC4LocationActionDescription c4Descr = _context.References.LocationActions.Get<SiegeC4LocationActionDescription>(_tool.Description.SiegeActionId);
                SiegeC4LocationAction action = new SiegeC4LocationAction(c4Descr, _context.Player, _context.LocationModel, _character, _building, _tool.Description.ToolDamage);
                _context.LocationModel.Actions.AddAction(action);

                _building.GetProperty<BoolProperty>("is_bombed").Value = true;
                _elapsedTime -= _gatherTime;
            }

            if (_damaged && _elapsedTime >= _gatherEndingSpeed)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x45b0458
        private void OnToolCellChanged(IInventoryCell cell, IInventoryStack stack)
        {
            if (_damaged)
            {
                return;
            }

            Complete();
        }

        // PORTED_RVA: 0x45b04b4
        private void OnCancelChanged(IState state)
        {
            IsCanceled = true;
            Complete();
        }

        // PORTED_RVA: 0x45b0504
        protected override void Completed()
        {
            if (_cell != null)
            {
                _cell.StackAdded -= OnToolCellChanged;
                _cell.StackRemoved -= OnToolCellChanged;
            }

            _cancelState.Changed -= OnCancelChanged;
            _character.States.Activate("default");
            _character.States.Deactivate("busy");
            base.Completed();
        }

        // PORTED_RVA: 0x45b089c
        protected override void Disposed()
        {
        }
    }
}
