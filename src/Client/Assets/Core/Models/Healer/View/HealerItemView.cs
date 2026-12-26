// PORTED_CLASS: Assets.Core.Models.Healer.View.HealerItemView
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Extensions;

namespace Assets.Core.Models.Healer.View
{
    public class HealerItemView
    {
        // PORTED_RVA: 0x5dc4024
        // PORTED_RVA: 0x5dc402c
        public ILabel Name { get; private set; }

        // PORTED_RVA: 0x5dc4034
        // PORTED_RVA: 0x5dc403c
        public ILabel Description { get; private set; }

        // PORTED_RVA: 0x5dc4044
        // PORTED_RVA: 0x5dc404c
        public ILabel EffectName { get; private set; }

        // PORTED_RVA: 0x5dc4054
        // PORTED_RVA: 0x5dc405c
        public ILabel EffectDescription { get; private set; }

        // PORTED_RVA: 0x5dc4064
        // PORTED_RVA: 0x5dc406c
        public string Image { get; private set; }

        // PORTED_RVA: 0x5dc4074
        // PORTED_RVA: 0x5dc407c
        public IAmount Duration { get; private set; }

        // PORTED_RVA: 0x5dc4084
        public HealerItemView(IDictionary<string, object> descrNode)
        {
            Name = FactoryManager.Factory.Build<ILabel>(descrNode.GetValue<object>("name"));
            Description = FactoryManager.Factory.Build<ILabel>(descrNode.GetValue<object>("description"));
            EffectName = FactoryManager.Factory.Build<ILabel>(descrNode.GetValue<object>("effect_name"));
            EffectDescription = FactoryManager.Factory.Build<ILabel>(descrNode.GetValue<object>("effect_description"));
            Image = descrNode.GetString("image");
            Duration = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("duration", 1));
        }
    }
}
