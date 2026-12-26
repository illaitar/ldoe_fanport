// PORTED_CLASS: Assets.Core.Game.Features.StPatrickCauldron.StPatrickCauldronInfoPointsDialogDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Game.Features.StPatrickCauldron
{
    public class StPatrickCauldronInfoPointsDialogDescription : Description
    {
        public string Title;
        public string GroupId;

        // PORTED_RVA: 0x4865860
        public StPatrickCauldronInfoPointsDialogDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Title = descrNode.GetString("title", string.Empty);
            GroupId = descrNode.GetString("items_group", string.Empty);
        }

        // PORTED_RVA: 0x4865938
        public IList<ItemGroupInfo> GetItemsGroupsInfos(References references)
        {
            IList<IDictionary<string, object>> groups = references.ContentViews[GroupId].ParamsNode.GetNodeList("groups");
            List<ItemGroupInfo> result = new List<ItemGroupInfo>(groups.Count);
            foreach (IDictionary<string, object> groupNode in groups)
            {
                ItemGroupInfoDescription desc = new ItemGroupInfoDescription(string.Empty, groupNode);
                result.Add(desc.GetItemGroupInfo(references));
            }

            return result;
        }
    }
}
