// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.Amount
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public abstract class Amount : IAmount, ITyped
    {
        private readonly string _type;

        // PORTED_RVA: 0x47c7d9c
        public string Type => _type;

        // PORTED_RVA: 0x47c7d94
        private void BuildDebugMessage(IDictionary<string, object> descrNode)
        {
        }

        // PORTED_RVA: 0x47c7d98
        private void DebugGenerate(double result)
        {
        }

        // PORTED_RVA: 0x47c76d8
        protected Amount(IDictionary<string, object> descrNode)
        {
            _type = descrNode.GetString("type", string.Empty);
        }

        // PORTED_RVA: 0x47c7da4
        public double Generate(IEntity entity, IArguments arguments = default)
        {
            return OnGenerate(entity, arguments);
        }

        protected abstract double OnGenerate(IEntity entity, IArguments arguments = default);

        // PORTED_RVA: 0x669f82c
        protected T BuildTyped<T>(IDictionary<string, object> rawData)
        {
            return FactoryManager.Factory.Build<T>(rawData.GetString("type", string.Empty), rawData);
        }

        // PORTED_RVA: 0x669f964
        protected T BuildTyped<T>(params object[] param)
        {
            return FactoryManager.Factory.Build<T>(param);
        }

        // PORTED_RVA: 0x669fcdc
        protected T BuildTyped<TPrimitive, T>(params object[] param) where TPrimitive : class where T : class, TPrimitive
        {
            return (T)FactoryManager.Factory.Build<TPrimitive>(param);
        }

        // PORTED_RVA: 0x669fd9c
        protected T[] BuildTypedArray<T>(IList<IDictionary<string, object>> nodeList)
        {
            T[] array = new T[nodeList.Count];
            for (int i = 0; i < nodeList.Count; i++)
            {
                array[i] = BuildTyped<T>(nodeList[i]);
            }
            return array;
        }

        // PORTED_RVA: 0x66a0098
        protected T[] BuildTypedArray<TPrimitive, T>(IList<IDictionary<string, object>> nodeList) where TPrimitive : class where T : class, TPrimitive
        {
            T[] array = new T[nodeList.Count];
            for (int i = 0; i < nodeList.Count; i++)
            {
                array[i] = BuildTyped<TPrimitive, T>(nodeList[i]);
            }
            return array;
        }
    }
}
