// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.CharacterTaggedEquipContainsStackWithTagRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class CharacterTaggedEquipContainsStackWithTagRequirement : Requirement
    {
        private readonly string _equipId;
        private readonly string _stackTag;

        // PORTED_RVA: 0x4755b28
        public string EquipId => _equipId;

        // PORTED_RVA: 0x4755a3c
        public CharacterTaggedEquipContainsStackWithTagRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _equipId = descrNode.GetString("equip_id", "");
            _stackTag = descrNode.GetString("stack_tag", "");
        }

        // PORTED_RVA: 0x4755b30
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            TagInventoryCell cell = entity.Context.Player.Character.TaggedEquip[_equipId];
            if (cell.IsEmpty())
            {
                return false;
            }
            return cell.Stack.GetDescription().Tags.Contains(_stackTag);
        }
    }
}
