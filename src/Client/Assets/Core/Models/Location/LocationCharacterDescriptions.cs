// PORTED_CLASS: Assets.Core.Models.Location.LocationCharacterDescriptions
using System.Collections.Generic;
using Assets.Core.Factory;
using Extensions;

namespace Assets.Core.Models.Location
{
    public static class LocationCharacterDescriptions
    {
        // PORTED_RVA: 0x5cf48a4
        public static List<LocationCharacterDescription> BuildAll(IDictionary<string, object> rawData)
        {
            List<LocationCharacterDescription> list = new List<LocationCharacterDescription>();
            foreach (string avatarId in rawData.Keys)
            {
                IList<IDictionary<string, object>> nodeList = rawData.GetNodeList(avatarId);
                for (int i = 0; i < nodeList.Count; i++)
                {
                    list.Add(Build(avatarId, nodeList[i]));
                }
            }
            return list;
        }

        // PORTED_RVA: 0x5cf4dac
        public static LocationCharacterDescription Build(string avatarId, IDictionary<string, object> descrNode)
        {
            return FactoryManager.Factory.Build<LocationCharacterDescription>(descrNode.GetString("type", string.Empty), avatarId, descrNode);
        }
    }
}
