// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.OrRequirement
using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class OrRequirement : Requirement
    {
        private readonly IRequirement[] _requirements;

        // PORTED_RVA: 0x476bf04
        public IEnumerable<IRequirement> Requirements => _requirements;

        // PORTED_RVA: 0x476bbd4
        public OrRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            IList<IDictionary<string, object>> nodeList = descrNode.GetNodeList("requirements");
            _requirements = new IRequirement[nodeList.Count];
            for (int i = 0; i < _requirements.Length; i++)
            {
                IDictionary<string, object> node = nodeList[i];
                _requirements[i] = FactoryManager.Factory.Build<IRequirement>(node.GetString("type", ""), node);
            }
        }

        // PORTED_RVA: 0x476bf0c
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            foreach (IRequirement requirement in _requirements.AsSpan())
            {
                if (requirement.Check(entity, arguments))
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x476c040
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            bool result = true;
            for (int i = 0; i < _requirements.Length; i++)
            {
                Requirement requirement = (Requirement)_requirements[i];
                result &= requirement.Validate(references, logFunc, new Dictionary<string, object>(args));
            }
            return result;
        }
    }
}
