// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.BunkerBravoTerminalComponentDescription
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class BunkerBravoTerminalComponentDescription : ObjectComponentDescription
    {
        // PORTED_RVA: 0x5fae13c
        public int BulbCount { get; }

        // PORTED_RVA: 0x5fae144
        public List<LightBulbDescription> LightBulbs { get; }

        // PORTED_RVA: 0x5fae14c
        public BunkerBravoTerminalComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IList<IDictionary<string, object>> nodeList = descrNode.GetNodeList("light_bulbs");
            BulbCount = nodeList.Count;
            LightBulbs = new List<LightBulbDescription>(BulbCount);
            for (int i = 0; i < BulbCount; i++)
            {
                LightBulbs.Add(new LightBulbDescription(nodeList[i]));
            }
        }

        // PORTED_RVA: 0x5fae40c
        public override void SetData(LocationModel locationModel, LocationObjectModel objectModel, IDictionary<string, object> itemNode)
        {
        }

        // PORTED_RVA: 0x5fae410
        public override void ClearData(LocationModel locationModel, LocationObjectModel objectModel)
        {
        }
    }
}
