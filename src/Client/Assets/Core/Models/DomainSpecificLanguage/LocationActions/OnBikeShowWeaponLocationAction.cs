// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.OnBikeShowWeaponLocationAction
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class OnBikeShowWeaponLocationAction : LocationActionBase<DelayLocationActionDescription>
    {
        private float _elapsedTime;
        private IState _attackPressed;
        private BattleContext _battleContext;

        public CharacterModel Character
        {
            // PORTED_RVA: 0x457f404
            get;
            // PORTED_RVA: 0x457f40c
            private set;
        }

        public CharacterModel Target
        {
            // PORTED_RVA: 0x457f414
            get;
            // PORTED_RVA: 0x457f41c
            private set;
        }

        // PORTED_RVA: 0x457f424
        public OnBikeShowWeaponLocationAction(DelayLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target, float delay)
            : base(description, context, owner, target)
        {
            _battleContext = context;
            Character = (CharacterModel)owner;
            Target = (CharacterModel)target;
            _elapsedTime = Description.Delay - delay;
        }

        // PORTED_RVA: 0x457f550
        public OnBikeShowWeaponLocationAction(DelayLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _battleContext = context;
            Character = (CharacterModel)owner;
            Target = (CharacterModel)target;
            _elapsedTime = 0f;
        }

        // PORTED_RVA: 0x457f64c
        protected override void OnInit()
        {
            _attackPressed = Character.States["attack_pressed"];
            _attackPressed.Changed += OnAttackPressedChanged;
            Character.EnemyTarget.Selected += OnTargetSelected;
            Character.WeaponCell.Changed += OnWeaponStackChanged;
            Character.States.Activate("attacking");
        }

        // PORTED_RVA: 0x457f9b8
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x457f9bc
        private void OnWeaponStackChanged(IInventoryCell cell)
        {
            CancelAiming();
        }

        // PORTED_RVA: 0x457fc20
        private void OnTargetSelected(Selection<ILocationObject> self, ILocationObject olditem, ILocationObject newitem)
        {
            if (newitem == null)
            {
                CancelAiming();
            }
        }

        // PORTED_RVA: 0x457fc2c
        private void OnAttackPressedChanged(IState state)
        {
            CancelAiming();
        }

        // PORTED_RVA: 0x457f9c0
        private void CancelAiming()
        {
            Complete();
            LocationActionDescriptionBase description = _battleContext.References.LocationActions["on_bike_hide_weapon_delay"];
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>("on_bike_hide_weapon_delay", new object[]
            {
                description,
                _battleContext,
                Character,
                null,
                _elapsedTime
            });
            _battleContext.LocationModel.Actions.AddAction(action);
        }

        // PORTED_RVA: 0x457fc30
        public float GetProgress()
        {
            return _elapsedTime / Description.Delay;
        }

        // PORTED_RVA: 0x457fc80
        public override void Update(double deltaTime)
        {
            CallOnUpdate(deltaTime);
            _elapsedTime += (float)deltaTime;
            if (_elapsedTime >= Description.Delay)
            {
                StartShooting();
            }
        }

        // PORTED_RVA: 0x457fd24
        private void StartShooting()
        {
            Complete();
            LocationActionDescriptionBase description = _battleContext.References.LocationActions["bike_attack"];
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>("bike_attack", new object[]
            {
                description,
                _battleContext,
                Character,
                Character.EnemyTarget.Item
            });
            _battleContext.LocationModel.Actions.AddAction(action);
        }

        // PORTED_RVA: 0x457ff78
        protected override void Disposed()
        {
            _attackPressed.Changed -= OnAttackPressedChanged;
            Character.EnemyTarget.Selected -= OnTargetSelected;
            Character.WeaponCell.Changed -= OnWeaponStackChanged;
        }
    }
}
