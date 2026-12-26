// PORTED_CLASS: Assets.Core.Game.Battle.Cats.CatFurnitureSlotsDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;
using Assets.Core.Factory;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;

namespace Assets.Core.Game.Battle.Cats
{
    public class CatFurnitureSlotsDescription : Description
    {
        // PORTED_RVA: 0x4be8650
        public Descriptions<CatPlacementSlotDescription> PlacementSlots { get; }

        // PORTED_RVA: 0x4be8658
        public IAmount RollWeight { get; }

        // PORTED_RVA: 0x4be8660
        public CatFurnitureSlotsDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            PlacementSlots = new Descriptions<CatPlacementSlotDescription>();
            RollWeight = FactoryManager.Factory.Build<IAmount>(new object[] { descrNode.GetValue("weight", 1) });
            IDictionary<string, object> slotsNode = descrNode.GetNode("placement_slots");
            foreach (KeyValuePair<string, object> kv in slotsNode)
            {
                PlacementSlots.Add(kv.Key, new CatPlacementSlotDescription(kv.Key, slotsNode.GetNode(kv.Key)));
            }
        }
    }
}
