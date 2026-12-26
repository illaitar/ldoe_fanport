// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.BlackboardDataDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public sealed class BlackboardDataDescription : Description.Description
    {
        private const string _entriesKey = "entries";
        private const string _parentScopeKey = "parent_scope";
        private const string _parentScopeLocation = "location";

        // PORTED_RVA: 0x467595c
        public BlackboardData Data { get; }

        // PORTED_RVA: 0x4675964
        public BlackboardParentScope ParentScope { get; }

        // PORTED_RVA: 0x467596c
        public BlackboardDataDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IList<object> entries = descrNode.ContainsKey(_entriesKey)
                ? descrNode.GetArray(_entriesKey)
                : new List<object>();
            Data = new BlackboardData(entries);
            ParentScope = ParseParentScope(descrNode);
        }

        // PORTED_RVA: 0x4675b00
        private static BlackboardParentScope ParseParentScope(IDictionary<string, object> descrNode)
        {
            return descrNode.GetString(_parentScopeKey, string.Empty).Equals(_parentScopeLocation)
                ? BlackboardParentScope.Location
                : BlackboardParentScope.None;
        }
    }
}
