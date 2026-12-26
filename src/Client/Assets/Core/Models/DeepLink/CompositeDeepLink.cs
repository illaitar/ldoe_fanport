// PORTED_CLASS: Assets.Core.Models.DeepLink.CompositeDeepLink
using System.Collections.Generic;
using Extensions;
using Assets.Core.Factory;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DeepLink
{
    public class CompositeDeepLink : DeepLink
    {
        private readonly List<DeepLink> _deepLinks;

        // PORTED_RVA: 0x5e20114
        public CompositeDeepLink(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            IList<IDictionary<string, object>> nodeList = descrNode.GetNodeList("deeplinks");
            _deepLinks = new List<DeepLink>(nodeList.Count);
            foreach (IDictionary<string, object> node in nodeList)
            {
                _deepLinks.Add(FactoryManager.Factory.Build<DeepLink>(node.GetString("type", ""), "", node));
            }
        }

        // PORTED_RVA: 0x5e206b0
        public override void Invoke(BattleContext context)
        {
            foreach (DeepLink deepLink in _deepLinks)
            {
                if (deepLink.Check(context))
                {
                    deepLink.Invoke(context);
                }
            }
        }

        // PORTED_RVA: 0x5e20814
        public override bool Check(BattleContext context)
        {
            if (!base.Check(context))
            {
                return false;
            }
            foreach (DeepLink deepLink in _deepLinks)
            {
                if (deepLink.Check(context))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
