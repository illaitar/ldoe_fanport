// PORTED_CLASS: Assets.Core.Models.Users.ClientResourceAnalyticsObserverDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Extensions;

namespace Assets.Core.Models.Users
{
    public class ClientResourceAnalyticsObserverDescription
    {
        private readonly Func<double, double, bool> _comparison;

        // PORTED_RVA: 0x5f6fc5c
        public string Resource { get; }
        // PORTED_RVA: 0x5f6fc64
        public ILabel Category { get; }
        // PORTED_RVA: 0x5f6fc6c
        public ILabel Action { get; }
        // PORTED_RVA: 0x5f6fc74
        public ILabel Label { get; }
        // PORTED_RVA: 0x5f6fc7c
        public ILabel Sublabel { get; }

        // PORTED_RVA: 0x5f6fc84
        public ClientResourceAnalyticsObserverDescription(IDictionary<string, object> descrNode)
        {
            Resource = descrNode.GetString("resource", "");
            Category = FactoryManager.Factory.Build<ILabel>(descrNode.GetValue("category"));
            Action = FactoryManager.Factory.Build<ILabel>(descrNode.GetValue("action"));
            Label = FactoryManager.Factory.Build<ILabel>(descrNode.GetValue("label"));
            Sublabel = FactoryManager.Factory.Build<ILabel>(descrNode.GetValue("sublabel"));
            _comparison = GetComparison(descrNode.GetString("comparison", ""));
        }

        // PORTED_RVA: 0x5f6fc30
        public bool CheckComparison(double oldValue, double newValue)
        {
            return _comparison(newValue, oldValue);
        }

        // PORTED_RVA: 0x5f700a0
        private static Func<double, double, bool> GetComparison(string operationId)
        {
            if (operationId == ">")
            {
                return Bigger;
            }
            if (operationId == "<")
            {
                return Less;
            }
            return NoComparison;
        }

        // PORTED_RVA: 0x5f701b4
        private static bool Bigger(double first, double second)
        {
            return first > second;
        }

        // PORTED_RVA: 0x5f701c0
        private static bool Less(double first, double second)
        {
            return first < second;
        }

        // PORTED_RVA: 0x5f701cc
        private static bool NoComparison(double first, double second)
        {
            return true;
        }
    }
}
