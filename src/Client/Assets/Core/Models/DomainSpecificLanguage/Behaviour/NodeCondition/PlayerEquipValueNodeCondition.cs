// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.PlayerEquipValueNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class PlayerEquipValueNodeCondition : EquipValueNodeCondition<PlayerEquipValueNodeConditionDescription>
    {
        // PORTED_RVA: 0x46c6dc4
        protected override IInventories GetInventories(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return player.Character.Equip;
        }

        // PORTED_RVA: 0x46c6de4
        public PlayerEquipValueNodeCondition()
        {
        }
    }
}
