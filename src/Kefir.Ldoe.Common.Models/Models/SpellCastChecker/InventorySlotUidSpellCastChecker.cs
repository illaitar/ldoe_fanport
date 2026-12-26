// PORTED_CLASS: Models.SpellCastChecker.InventorySlotUidSpellCastChecker
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Utility.Logger;
using Models.Maths;
using Models.Model.Spell;

namespace Models.SpellCastChecker
{
    public class InventorySlotUidSpellCastChecker : SpellCastChecker
    {
        // PORTED_RVA: 0x8aea7d0
        public InventorySlotUidSpellCastChecker(ILogger logger)
            : base(logger)
        {
        }

        // PORTED_RVA: 0x8aea800
        public override bool CheckAir(IEntity entity, ISpellDescription newSpellDescription)
        {
            return false;
        }

        // PORTED_RVA: 0x8aea808
        public override bool CheckUid(IEntity entity, ISpellDescription spellDescription, int targetUid)
        {
            return false;
        }

        // PORTED_RVA: 0x8aea810
        public override bool CheckPoint(IEntity entity, ISpellDescription spellDescription, Vector2D point)
        {
            return false;
        }

        // PORTED_RVA: 0x8aea818
        public override bool CheckInventorySlotUid(IEntity entity, ISpellDescription spellDescription, int targetUid, string inventoryId, string slotId)
        {
            if (!spellDescription.SpellTarget.CheckStartCastInventorySlotUid(entity, targetUid, inventoryId, slotId, spellDescription))
            {
                return false;
            }
            if (spellDescription.CustomScript != null)
            {
                return spellDescription.CustomScript.OnCheckInventorySlotUid(entity, spellDescription, targetUid, inventoryId, slotId);
            }
            return true;
        }

        // PORTED_RVA: 0x8aeaacc
        public override bool CheckInventorySlotPoint(IEntity entity, ISpellDescription spellDescription, Vector2D point, string inventoryId, string slotId)
        {
            return false;
        }
    }
}
