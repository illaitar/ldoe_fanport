// PORTED_CLASS: Assets.Core.Models.Builder.Building.DestructToolsDescription
using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.Builder.Building
{
    public sealed class DestructToolsDescription
    {
        private readonly List<ValueTuple<IRequirement, IReadOnlyDictionary<string, IntPrivate>>> _cases = new List<ValueTuple<IRequirement, IReadOnlyDictionary<string, IntPrivate>>>();

        // PORTED_RVA: 0x5eea874
        public IReadOnlyList<ValueTuple<IRequirement, IReadOnlyDictionary<string, IntPrivate>>> Cases => _cases;

        // PORTED_RVA: 0x5eea87c
        public IReadOnlyDictionary<string, IntPrivate> Default { get; }

        // PORTED_RVA: 0x5ee6e68
        public DestructToolsDescription(object rawValue)
        {
            if (rawValue is IDictionary<string, object> dict)
            {
                foreach (IDictionary<string, object> caseNode in dict.GetNodeList("cases"))
                {
                    IRequirement requirement = FactoryManager.Factory.Build<IRequirement>(caseNode.TryGetNode("requirement"));
                    _cases.Add((requirement, ParseTools(caseNode.GetObjectList("value"))));
                }

                Default = ParseTools(dict.TryGetNode("default").GetObjectList("value"));
                return;
            }

            Default = ParseTools(rawValue as IList<object>);
        }

        // PORTED_RVA: 0x5eead30
        public IReadOnlyDictionary<string, IntPrivate> Get(LocationModel location)
        {
            foreach (ValueTuple<IRequirement, IReadOnlyDictionary<string, IntPrivate>> pair in _cases)
            {
                if (pair.Item1.Check(location))
                {
                    return pair.Item2;
                }
            }

            return Default;
        }

        // PORTED_RVA: 0x5eea884
        private static Dictionary<string, IntPrivate> ParseTools(IList<object> rawTools)
        {
            Dictionary<string, IntPrivate> result = new Dictionary<string, IntPrivate>();
            if (rawTools == null)
            {
                return result;
            }

            foreach (object rawTool in rawTools)
            {
                IList<object> pair = (IList<object>)rawTool;
                result.Add(pair[0].ToString(), new IntPrivate(Convert.ToInt32(pair[1])));
            }

            return result;
        }
    }
}
