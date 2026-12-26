// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.Descriptions.ActsDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.ActsDialog.Descriptions
{
    public class ActsDescription : Description
    {
        // PORTED_RVA: 0x52e55f0
        public List<IActDescription> Acts { get; }

        // PORTED_RVA: 0x52e517c
        public ActsDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IList<IDictionary<string, object>> actNodes = descrNode.GetNodeList("acts");
            Acts = new List<IActDescription>(actNodes.Count);
            foreach (IDictionary<string, object> node in actNodes)
            {
                Acts.Add(new ActDescription("", node));
            }
        }
    }
}
