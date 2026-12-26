// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.PickByIndexAmount
using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class PickByIndexAmount : Amount
    {
        private readonly List<IAmount> _amounts;
        private readonly IAmount _index;

        // PORTED_RVA: 0x47dd69c
        public PickByIndexAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _amounts = new List<IAmount>();
            foreach (object obj in descrNode.GetObjectList("amounts"))
            {
                _amounts.Add(FactoryManager.Factory.Build<IAmount>(obj));
            }
            _index = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("index", (object)0));
        }

        // PORTED_RVA: 0x47ddc28
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            if (_amounts.Count == 0)
            {
                return 0.0;
            }

            int index = Math.Clamp((int)_index.Generate(entity, arguments), 0, _amounts.Count - 1);
            return _amounts[index].Generate(entity, arguments);
        }
    }
}
