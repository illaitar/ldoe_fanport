// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.CurveAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class CurveAmount : Amount
    {
        private readonly string _curve;
        private readonly IAmount _amount;

        // PORTED_RVA: 0x47cdd50
        public CurveAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _curve = descrNode.GetString("curve", string.Empty);
            _amount = BuildTyped<IAmount>(descrNode.GetValue("amount", (object)0));
        }

        // PORTED_RVA: 0x47cded4
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            AnimationCurve curve = entity.Context.References.CurveReferences.GetByKey(_curve);
            float time = (float)_amount.Generate(entity, arguments);
            return curve.Evaluate(time);
        }
    }
}
