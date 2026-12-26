// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.CompanionStaminaRestorePriceAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Companions;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class CompanionStaminaRestorePriceAmount : Amount
    {
        public const string TypeId = "companion_stamina_restore_price";
        private readonly string _companion;

        // PORTED_RVA: 0x47c79b4
        public CompanionStaminaRestorePriceAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _companion = descrNode.GetString("companion", string.Empty);
        }

        // PORTED_RVA: 0x47c7a40
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            CompanionService companions = entity.Context.Player.Companions;
            if (companions.TryResolveId(_companion, entity, out string id))
            {
                return (long)(companions.GetMissingStamina(id) * 3.0);
            }
            return 0.0;
        }
    }
}
