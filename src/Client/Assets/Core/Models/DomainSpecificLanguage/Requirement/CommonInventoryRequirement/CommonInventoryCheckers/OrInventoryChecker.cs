// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.CommonInventoryRequirement.CommonInventoryCheckers.OrInventoryChecker
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.CommonInventoryRequirement.CommonInventoryCheckers
{
    public class OrInventoryChecker : TypedDescription, ICommonInventoryChecker, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly List<ICommonInventoryChecker> _checkers;

        // PORTED_RVA: 0x4781b58
        public OrInventoryChecker(IDictionary<string, object> descrNode) : base(string.Empty, descrNode)
        {
            IList<IDictionary<string, object>> nodeList = descrNode.GetNodeList("checkers");
            _checkers = new List<ICommonInventoryChecker>(nodeList.Count);
            foreach (IDictionary<string, object> node in nodeList)
            {
                _checkers.Add(BuildTypedDescription<ICommonInventoryChecker>(node));
            }
        }

        // PORTED_RVA: 0x4781fa0
        public bool Check(IEntity entity, IEnumerable<InventoryStackContext> stacks)
        {
            for (int i = 0; i < _checkers.Count; i++)
            {
                if (_checkers[i].Check(entity, stacks))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
