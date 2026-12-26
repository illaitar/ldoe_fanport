// PORTED_CLASS: Models.Model.SpellTarget.InventorySlotPointSpellTargetDescription
using Framework.Legacy.Core.References;
using Framework.Legacy.Ecs.Entity;
using Models.Maths;
using Models.Model.Spell;

namespace Models.Model.SpellTarget
{
    public class InventorySlotPointSpellTargetDescription : InventorySlotSpellTargetDescription
    {
        private readonly string _pointSpellTarget;

        // PORTED_RVA: 0x8b4aca8
        public InventorySlotPointSpellTargetDescription(string id, string type, string pointSpellTarget)
            : base(id, type)
        {
            _pointSpellTarget = pointSpellTarget;
        }

        // PORTED_RVA: 0x8b4ace0
        public override bool CheckStartCastUid(IEntity entity, int index, ISpellDescription spell)
        {
            return false;
        }

        // PORTED_RVA: 0x8b4ace8
        public override bool CheckCastUid(IEntity entity, int index, ISpellDescription spell)
        {
            return false;
        }

        // PORTED_RVA: 0x8b4acf0
        public override bool CheckStartCastInventorySlotUid(IEntity entity, int index, string inventoryId, string slotId, ISpellDescription spell)
        {
            return false;
        }

        // PORTED_RVA: 0x8b4acf8
        public override bool CheckStartCastPoint(IEntity entity, Vector2D point, ISpellDescription spell)
        {
            return false;
        }

        // PORTED_RVA: 0x8b4ad00
        public override bool CheckStartCastInventorySlotPoint(IEntity entity, Vector2D point, string inventoryId, string slotId, ISpellDescription spell)
        {
            if (GetPointSpellTargetDescription(entity.Context.References).CheckStartCastPoint(entity, point, spell))
            {
                return false;
            }
            return CheckCommon(entity, point, inventoryId, slotId, spell);
        }

        // PORTED_RVA: 0x8b4b070
        private bool CheckCommon(IEntity entity, Vector2D point, string inventoryId, string slotId, ISpellDescription spell)
        {
            return CheckInventoryItemSpell(entity, inventoryId, slotId, spell);
        }

        // PORTED_RVA: 0x8b4af14
        private ISpellTargetDescription GetPointSpellTargetDescription(IReferences references)
        {
            return references.Get<ISpellTargetDescription>("spell_targets")[_pointSpellTarget];
        }
    }
}
