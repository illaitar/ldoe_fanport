// PORTED_CLASS: Assets.Core.Models.Comprasion.Comparison
using System.Collections.Generic;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Comprasion
{
    public abstract class Comparison : IComparison, ITyped
    {
        protected readonly string _type;

        // PORTED_RVA: 0x5e365a4
        public string Type => _type;

        // PORTED_RVA: 0x5e36518
        public Comparison(IDictionary<string, object> descrNode)
        {
            _type = descrNode.GetString("type", string.Empty);
        }

        public abstract bool Check(double first, double second);
    }
}
