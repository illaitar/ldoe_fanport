// PORTED_CLASS: Assets.Core.Models.Effect.RevivalEffect
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;

namespace Assets.Core.Models.Effect
{
    public class RevivalEffect : TimeEffect<RevivalEffectDescription>
    {
        private readonly CharacterModel _character;
        private readonly LimitedResource _health;

        // PORTED_RVA: 0x5df0f60
        public RevivalEffect(IEntity entity, RevivalEffectDescription description)
            : base(entity, description)
        {
            _character = (CharacterModel)entity;
            _health = _character.Stats.Get<LimitedResource>("health");
        }

        // PORTED_RVA: 0x5df10dc
        public RevivalEffect(IEntity entity, RevivalEffectDescription description, IDictionary<string, object> initNode)
            : base(entity, description, initNode)
        {
            _character = (CharacterModel)entity;
            _health = _character.Stats.Get<LimitedResource>("health");
        }

        // PORTED_RVA: 0x5df1268
        private void Attach()
        {
            _health.AmountStartChanging += OnHealthChanging;
        }

        // PORTED_RVA: 0x5df130c
        private void Detach()
        {
            _health.AmountStartChanging -= OnHealthChanging;
        }

        // PORTED_RVA: 0x5df13b0
        public override void Init()
        {
            Attach();
        }

        // PORTED_RVA: 0x5df13b4
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x5df13b8
        protected override void OnStop()
        {
            Detach();
        }

        // PORTED_RVA: 0x5df13bc
        private void OnHealthChanging(IResource resource, double oldValue, double newValue)
        {
            if (newValue <= 0.0)
            {
                Detach();
                _description.ReviveReward.Award(_entity, _arguments);
                SetCompleted();
            }
        }
    }
}
