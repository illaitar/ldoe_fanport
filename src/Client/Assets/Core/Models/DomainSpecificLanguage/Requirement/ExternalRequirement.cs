// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ExternalRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class ExternalRequirement : Requirement, IWrappedRequirement, IRequirement, ITyped
    {
        private readonly string _id;
        private IRequirement _cachedRequirement;

        // PORTED_RVA: 0x475edd0
        public string InnerRequirement => _id;

        // PORTED_RVA: 0x475edd8
        public ExternalRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _id = descrNode.GetString("id", "");
        }

        // PORTED_RVA: 0x475ee8c
        public ExternalRequirement(string id) : base("external")
        {
            _id = id;
        }

        // PORTED_RVA: 0x475ef18
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return GetWrappedRequirement(arguments).Check(entity, arguments);
        }

        // PORTED_RVA: 0x475efd8
        public IRequirement GetWrappedRequirement(IArguments arguments = null)
        {
            if (_cachedRequirement == null)
            {
                _cachedRequirement = References.Instance.Requirements[_id].Requirement;
            }
            return _cachedRequirement;
        }

        // PORTED_RVA: 0x475f100
        public IEntity GetEntity(IEntity entity, IArguments arguments = null)
        {
            return entity;
        }

        // PORTED_RVA: 0x475f108
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            bool containsKey = references.Requirements.ContainsKey(_id);
            if (!containsKey)
            {
                logFunc(this, "There is no " + _id + " requirement");
            }
            return containsKey;
        }
    }
}
