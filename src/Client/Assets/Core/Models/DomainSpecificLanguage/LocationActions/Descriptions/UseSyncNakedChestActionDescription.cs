// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.UseSyncNakedChestActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class UseSyncNakedChestActionDescription : LocationActionDescriptionBase
    {
        private readonly string _playerInventoryId;
        private readonly string _playerEquipId;

        public string PlayerInventoryId
        {
            // PORTED_RVA: 0x45e72c0
            get => _playerInventoryId;
        }

        public string PlayerEquipId
        {
            // PORTED_RVA: 0x45e72c8
            get => _playerEquipId;
        }

        // PORTED_RVA: 0x45e71e8
        public UseSyncNakedChestActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _playerInventoryId = descrNode.GetString("player_inventory_id");
            _playerEquipId = descrNode.GetString("player_equip_id");
        }
    }
}
