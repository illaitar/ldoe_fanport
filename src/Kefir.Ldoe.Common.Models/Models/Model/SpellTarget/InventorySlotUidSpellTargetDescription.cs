// PORTED_CLASS: Models.Model.SpellTarget.InventorySlotUidSpellTargetDescription
using Framework.Legacy.Core.References;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using Models.EntitiesAgent;
using Models.Maths;
using Models.Model.CharacterDescription;
using Models.Model.GatheringResource;
using Models.Model.GatheringTool;
using Models.Model.SelectedEntitiesAgent;
using Models.Model.Spell;

namespace Models.Model.SpellTarget
{
    public class InventorySlotUidSpellTargetDescription : InventorySlotSpellTargetDescription
    {
        private readonly string _uidSpellTarget;

        // PORTED_RVA: 0x8b4b460
        public InventorySlotUidSpellTargetDescription(string id, string type, string uidSpellTarget)
            : base(id, type)
        {
            _uidSpellTarget = uidSpellTarget;
        }

        // PORTED_RVA: 0x8b4b490
        public override bool CheckStartCastUid(IEntity entity, int index, ISpellDescription spell)
        {
            return false;
        }

        // PORTED_RVA: 0x8b4b498
        public override bool CheckCastUid(IEntity entity, int index, ISpellDescription spell)
        {
            return false;
        }

        // PORTED_RVA: 0x8b4b4a0
        public override bool CheckStartCastInventorySlotUid(IEntity entity, int index, string inventoryId, string slotId, ISpellDescription spell)
        {
            if (!GetUidSpellTargetDescription(entity.Context.References).CheckStartCastUid(entity, index, spell))
            {
                return false;
            }
            return CheckCommon(entity, index, inventoryId, slotId, spell);
        }

        // PORTED_RVA: 0x8b4b994
        public override bool CheckStartCastPoint(IEntity entity, Vector2D point, ISpellDescription spell)
        {
            return false;
        }

        // PORTED_RVA: 0x8b4b99c
        public override bool CheckStartCastInventorySlotPoint(IEntity entity, Vector2D point, string inventoryId, string slotId, ISpellDescription spell)
        {
            return false;
        }

        // PORTED_RVA: 0x8b4b6a0
        private ISpellTargetDescription GetUidSpellTargetDescription(IReferences references)
        {
            return references.Get<ISpellTargetDescription>("spell_targets")[_uidSpellTarget];
        }

        // PORTED_RVA: 0x8b4b7fc
        private bool CheckCommon(IEntity entity, int index, string inventoryId, string slotId, ISpellDescription spell)
        {
            IEntity targetEntity = GetEntitiesAgent(entity)[index];
            if (!CheckInventoryItemSpell(entity, inventoryId, slotId, spell))
            {
                return false;
            }
            return !spell.CheckGatheringTool || CheckGatheringTool(entity, targetEntity, inventoryId, slotId);
        }

        // PORTED_RVA: 0x8b4bae8
        private bool CheckGatheringTool(IEntity entity, IEntity targetEntity, string inventoryId, string slotId)
        {
            IGatheringResourceDescription gatheringResource = GetCharacterDescription(targetEntity).GatheringResource;
            IGatheringToolDescription gatheringTool = GetInventory(entity, inventoryId).GetSlot(slotId).ItemDescription.GatheringTool;
            if (gatheringResource == null || gatheringTool == null)
            {
                return false;
            }
            return gatheringTool.ResourceGroup == gatheringResource.ResourceGroup && gatheringTool.Tier >= gatheringResource.Tier;
        }

        // PORTED_RVA: 0x8b4bef4
        private ICharacterDescription GetCharacterDescription(IEntity entity)
        {
            return entity.Get<ISelectedModel<ICharacterDescription>>("d").Value;
        }

        // PORTED_RVA: 0x8b4b9a4
        private IEntitiesAgent GetEntitiesAgent(IEntity entity)
        {
            return entity.Get<ISelectedEntitiesAgent>("entities_agent").Value;
        }
    }
}
