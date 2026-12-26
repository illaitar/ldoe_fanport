// PORTED_CLASS: Assets.Core.Game.Dialogs.CurrencyView.CurrencyViewDescription
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Game.Dialogs.CurrencyView
{
    public class CurrencyViewDescription : TypedDescription
    {
        // PORTED_RVA: 0x52129e0
        public string CurrencyId { get; }

        // PORTED_RVA: 0x52129e8
        public IRequirement ShowCurrencyRequirement { get; }

        // PORTED_RVA: 0x52129f0
        public CurrencyViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ShowCurrencyRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("show_currency_requirement", Consts.EmptyNode));
            CurrencyId = descrNode.GetString("currency_id", string.Empty);
        }

        // PORTED_RVA: 0x5212b18
        public CurrencyViewDescription(string currencyId, string type, IRequirement showCurrencyRequirement)
            : base(currencyId, new Dictionary<string, object> { { "type", type } })
        {
            CurrencyId = currencyId;
            ShowCurrencyRequirement = showCurrencyRequirement;
        }
    }
}
