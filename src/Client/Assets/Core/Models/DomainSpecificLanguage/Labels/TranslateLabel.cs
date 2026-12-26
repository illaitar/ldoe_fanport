// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Labels.TranslateLabel
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;
using I2.Loc;

namespace Assets.Core.Models.DomainSpecificLanguage.Labels
{
    public class TranslateLabel : ILabel
    {
        private readonly ILabel _term;

        // PORTED_RVA: 0x4673ac4
        public TranslateLabel(IDictionary<string, object> descrNode)
        {
            _term = FactoryManager.Factory.Build<ILabel>(descrNode.GetValue("term"));
        }

        // PORTED_RVA: 0x4673c20
        public string GetLabel(IEntity entity, IArguments arguments = default)
        {
            return LocalizationManager.GetTermTranslation(_term.GetLabel(entity, arguments));
        }
    }
}
