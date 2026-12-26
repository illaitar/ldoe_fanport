// PORTED_CLASS: Assets.Core.Models.Effect.StunEffect
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.States;

namespace Assets.Core.Models.Effect
{
    public class StunEffect : TimeEffect<StunEffectDescription>
    {
        private IStates _states;

        // PORTED_RVA: 0x5df4a6c
        public StunEffect(IEntity entity, StunEffectDescription description)
            : base(entity, description)
        {
        }

        // PORTED_RVA: 0x5df4acc
        public StunEffect(IEntity entity, StunEffectDescription description, IDictionary<string, object> initNode)
            : base(entity, description, initNode)
        {
        }

        // PORTED_RVA: 0x5df4b3c
        public override void Init()
        {
            _states = _entity.Get<IStates>("states");
        }

        // PORTED_RVA: 0x5df4c28
        public override bool CheckApplyToEntity()
        {
            if (!base.CheckApplyToEntity())
            {
                return false;
            }
            return !_entity.Get<IStates>("states")["stun_immune"].Activated;
        }

        // PORTED_RVA: 0x5df4e40
        protected override void OnStart()
        {
            _states.Activate("stun");
            _states.Activate("cancel_action");
            _states.Deactivate("default");
            _states.Activate("busy");
            ((CharacterModel)_entity).Behaviour.Skip();
        }

        // PORTED_RVA: 0x5df5130
        protected override void OnStop()
        {
            _states.Deactivate("stun");
            _states.Activate("default");
            _states.Deactivate("busy");
            _states.Deactivate("stun");
            ((CharacterModel)_entity).Behaviour.UnSkip();
        }
    }
}
