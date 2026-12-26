// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.CharacterEquipValueNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class CharacterEquipValueNodeCondition : EquipValueNodeCondition<CharacterEquipValueNodeConditionDescription>
    {
        // PORTED_RVA: 0x46bb5d4
        protected override IInventories GetInventories(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            return behaviourOwner.Equip;
        }

        // PORTED_RVA: 0x46bb5e8
        public CharacterEquipValueNodeCondition()
        {
        }
    }
}
