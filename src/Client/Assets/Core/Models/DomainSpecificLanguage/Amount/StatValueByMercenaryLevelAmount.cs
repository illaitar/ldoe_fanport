// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.StatValueByMercenaryLevelAmount
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Model.Mercenaries.Mercenary;
using Models.Model.Mercenaries.Mercenary.Description;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class StatValueByMercenaryLevelAmount : Amount
    {
        private readonly string _mercenaryId;
        private readonly List<float> _values;

        public IEnumerable<float> Values
        {
            // PORTED_RVA: 0x47e7ec4
            get => _values;
        }

        // PORTED_RVA: 0x47e7ecc
        public StatValueByMercenaryLevelAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _mercenaryId = descrNode.GetString("mercenary_id", string.Empty);
            _values = descrNode.GetFloatList("values");
        }

        // PORTED_RVA: 0x47e7f98
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            IEither<IValue, IMercenary> mercenary = entity.Context.Player.NewMercenaries.GetMercenary(_mercenaryId);
            if (!MercenaryDescription.Enum.Keys.Contains(_mercenaryId))
            {
                return 0.0;
            }

            int level = mercenary.IsRight ? mercenary.AsRight.ExperienceResource.CurrentLevel : 0;
            if (level >= _values.Count)
            {
                level = _values.Count - 1;
            }
            return _values[level];
        }
    }
}
