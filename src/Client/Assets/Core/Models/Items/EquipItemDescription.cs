// PORTED_CLASS: Assets.Core.Models.Items.EquipItemDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Equip;
using Extensions;

namespace Assets.Core.Models.Items
{
    public class EquipItemDescription : ItemDescription
    {
        public IEquipBehaviour EquipBehaviour { get; }

        // PORTED_RVA: 0x5d53f48
        public EquipItemDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IDictionary<string, object> behaviourNode = descrNode.TryGetNode("equip_behaviour");
            EquipBehaviour = FactoryManager.Factory.Build<IEquipBehaviour>(behaviourNode.GetString("type", "null"), behaviourNode);
        }
    }
}
