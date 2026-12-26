// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ApplyEffectLocationAction
using System;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Effects;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ApplyEffectLocationAction : LocationActionBase<ApplyEffectLocationActionDescription>
    {
        private readonly CharacterModel _owner;
        private readonly BattleContext _context;
        private readonly Arguments.Arguments _arguments;
        private readonly IState _cancelState;
        private double _elapsedTime;

        // PORTED_RVA: 0x451cb04
        // PORTED_RVA: 0x451cba0
        public event Action OnCancelled;

        // PORTED_RVA: 0x451d1bc
        public double Delay => Description.Delay;

        // PORTED_RVA: 0x451d204
        public CharacterModel Character => _owner;

        // PORTED_RVA: 0x451cc3c
        public ApplyEffectLocationAction(
            ApplyEffectLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _owner = (CharacterModel)owner;
            _context = context;
            _arguments = new Arguments.Arguments();
            _cancelState = _owner.States["cancel_action"];
            _cancelState.Changed += OnCancelChanged;
        }

        // PORTED_RVA: 0x451cec4
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x451cec8
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x451cecc
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            if (_elapsedTime > Description.Delay)
            {
                ApplyEffect();
                Complete();
            }
        }

        // PORTED_RVA: 0x451cf68
        private void ApplyEffect()
        {
            _owner.Get<IEffects>("effects").Add(Description.EffectId);
        }

        // PORTED_RVA: 0x451d068
        private void OnCancelChanged(IState state)
        {
            OnCancelled?.Invoke();
            Complete();
        }

        // PORTED_RVA: 0x451d0c8
        protected override void Completed()
        {
            _cancelState.Changed -= OnCancelChanged;
        }

        // PORTED_RVA: 0x451d20c
        protected override void Disposed()
        {
        }
    }
}
