// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.InventoryCellIsEmptyRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class InventoryCellIsEmptyRequirement : Requirement
    {
        private readonly string _inventory;
        private readonly int _partId;
        private readonly int _cell;

        // PORTED_RVA: 0x4764128
        public string Inventory => _inventory;

        // PORTED_RVA: 0x4764130
        public int PartId => _partId;

        // PORTED_RVA: 0x4764138
        public int Cell => _cell;

        // PORTED_RVA: 0x4764010
        public InventoryCellIsEmptyRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory", "inventories");
            _partId = descrNode.GetInt("part_id", 0);
            _cell = descrNode.GetInt("cell", 0);
        }

        // PORTED_RVA: 0x4764140
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return entity.Get<Inventories>(_inventory).InventoryParts[_partId].Cells[_cell].IsEmpty();
        }
    }
}
