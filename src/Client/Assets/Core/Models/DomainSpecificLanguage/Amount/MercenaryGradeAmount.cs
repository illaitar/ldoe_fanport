// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.MercenaryGradeAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Model.Mercenaries.Mercenary;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class MercenaryGradeAmount : Amount
    {
        private readonly string _mercenaryId;

        // PORTED_RVA: 0x47d9eb0
        public MercenaryGradeAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _mercenaryId = descrNode.GetString("mercenary_id", string.Empty);
        }

        // PORTED_RVA: 0x47d9f40
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            IEither<IValue, IMercenary> mercenary = entity.Context.Player.NewMercenaries.GetMercenary(_mercenaryId);
            return mercenary.IsLeft ? 0.0 : mercenary.AsRight.Grade.Value;
        }
    }
}
