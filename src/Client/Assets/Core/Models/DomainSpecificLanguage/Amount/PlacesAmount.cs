// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.PlacesAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class PlacesAmount : Amount, ISingleProxyAmount, IAmount, ITyped
    {
        private readonly IAmount _amount;

        public IAmount Amount
        {
            // PORTED_RVA: 0x47dddcc
            get => _amount;
        }

        public List<Vector3> Places
        {
            // PORTED_RVA: 0x47dddd4
            get;
            // PORTED_RVA: 0x47ddddc
            private set;
        }

        // PORTED_RVA: 0x47ddde4
        public PlacesAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Places = descrNode.GetVector3List("places");
            _amount = BuildTyped<IAmount>(descrNode.GetValue("amount", (object)0));
        }

        // PORTED_RVA: 0x47ddf4c
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return _amount.Generate(entity, arguments);
        }
    }
}
