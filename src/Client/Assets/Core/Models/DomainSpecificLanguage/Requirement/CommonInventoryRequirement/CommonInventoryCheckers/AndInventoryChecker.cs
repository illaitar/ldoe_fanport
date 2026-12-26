// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.CommonInventoryRequirement.CommonInventoryCheckers.AndInventoryChecker
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.CommonInventoryRequirement.CommonInventoryCheckers
{
    public class AndInventoryChecker : TypedDescription, ICommonInventoryChecker, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly List<ICommonInventoryChecker> _checkers;

        // PORTED_RVA: 0x478157c
        public AndInventoryChecker(IDictionary<string, object> descrNode) : base(string.Empty, descrNode)
        {
            IList<IDictionary<string, object>> nodeList = descrNode.GetNodeList("checkers");
            _checkers = new List<ICommonInventoryChecker>(nodeList.Count);
            foreach (IDictionary<string, object> node in nodeList)
            {
                _checkers.Add(BuildTypedDescription<ICommonInventoryChecker>(node));
            }
        }

        // PORTED_RVA: 0x47819c4
        public bool Check(IEntity entity, IEnumerable<InventoryStackContext> stacks)
        {
            for (int i = 0; i < _checkers.Count; i++)
            {
                if (!_checkers[i].Check(entity, stacks))
                {
                    return false;
                }
            }
            return true;
        }
    }
}
