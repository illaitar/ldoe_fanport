// PORTED_CLASS: Assets.Core.Models.Effect.AmountTickEffect
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.Effect
{
    public class AmountTickEffect : TickEffect
    {
        private readonly IAmount _endTsAmount;

        // PORTED_RVA: 0x5dee130
        public AmountTickEffect(IEntity entity, AmountTickEffectDescription description)
            : base(entity, description)
        {
            _endTsAmount = entity.Context.References.Amounts[description.EndTsAmountId].Amount;
        }

        // PORTED_RVA: 0x5dee2ac
        public AmountTickEffect(IEntity entity, AmountTickEffectDescription description, IDictionary<string, object> initNode)
            : base(entity, description, initNode)
        {
            _endTsAmount = entity.Context.References.Amounts[description.EndTsAmountId].Amount;
        }

        // PORTED_RVA: 0x5dee430
        protected override bool GetOverState()
        {
            return _endTsAmount.Generate(_entity, _arguments) < _entity.Context.TsNow.Now;
        }
    }
}
