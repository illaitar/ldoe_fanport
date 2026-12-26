// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.OnBikeHideWeaponDelayLocationAction
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class OnBikeHideWeaponDelayLocationAction : LocationActionBase<DelayLocationActionDescription>
    {
        private float _elapsedTime;
        private IState _attackPressed;
        private BattleContext _battleContext;

        public CharacterModel Character
        {
            // PORTED_RVA: 0x457ecf4
            get;
            // PORTED_RVA: 0x457ecfc
            private set;
        }

        // PORTED_RVA: 0x457ed04
        public OnBikeHideWeaponDelayLocationAction(DelayLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target, float delay)
            : base(description, context, owner, target)
        {
            _battleContext = context;
            Character = (CharacterModel)owner;
            _elapsedTime = Description.Delay - delay;
        }

        // PORTED_RVA: 0x457ee04
        public OnBikeHideWeaponDelayLocationAction(DelayLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _battleContext = context;
            Character = (CharacterModel)owner;
            _elapsedTime = 0f;
        }

        // PORTED_RVA: 0x457eed4
        protected override void OnInit()
        {
            _attackPressed = Character.States["attack_pressed"];
            _attackPressed.Changed += OnAttackPressedChanged;
        }

        // PORTED_RVA: 0x457f074
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x457f078
        private void OnAttackPressedChanged(IState state)
        {
            Complete();
            Character.States.Deactivate("attacking");
        }

        // PORTED_RVA: 0x457f160
        public float GetProgress()
        {
            return 1f - _elapsedTime / Description.Delay;
        }

        // PORTED_RVA: 0x457f1b8
        public override void Update(double deltaTime)
        {
            CallOnUpdate(deltaTime);
            _elapsedTime += (float)deltaTime;
            if (_elapsedTime >= Description.Delay)
            {
                Complete();
                Character.States.Deactivate("attacking");
            }
        }

        // PORTED_RVA: 0x457f310
        protected override void Disposed()
        {
            _attackPressed.Changed -= OnAttackPressedChanged;
        }
    }
}
