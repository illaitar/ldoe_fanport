// PORTED_CLASS: Models.Model.SpellTarget.AirSpellTargetDescription
using Framework.Legacy.Ecs.Entity;
using Models.Maths;
using Models.Model.Spell;

namespace Models.Model.SpellTarget
{
    public class AirSpellTargetDescription : SpellTargetDescription
    {
        // PORTED_RVA: 0x8b4ab54
        public AirSpellTargetDescription(string id, string type)
            : base(id, type)
        {
        }

        // PORTED_RVA: 0x8b4ab64
        public override bool CheckStartCastUid(IEntity entity, int index, ISpellDescription spell)
        {
            return false;
        }

        // PORTED_RVA: 0x8b4ab6c
        public override bool CheckCastUid(IEntity entity, int index, ISpellDescription spell)
        {
            return false;
        }

        // PORTED_RVA: 0x8b4ab74
        public override bool CheckStartCastInventorySlotUid(IEntity entity, int index, string inventoryId, string slotId, ISpellDescription spell)
        {
            return false;
        }

        // PORTED_RVA: 0x8b4ab7c
        public override bool CheckStartCastPoint(IEntity entity, Vector2D point, ISpellDescription spell)
        {
            return false;
        }

        // PORTED_RVA: 0x8b4ab84
        public override bool CheckStartCastInventorySlotPoint(IEntity entity, Vector2D point, string inventoryId, string slotId, ISpellDescription spell)
        {
            return false;
        }
    }
}
