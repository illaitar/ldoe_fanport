// PORTED_CLASS: Models.SpellCastChecker.InventorySlotPointSpellCastChecker
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Utility.Logger;
using Models.Maths;
using Models.Model.Spell;

namespace Models.SpellCastChecker
{
    public class InventorySlotPointSpellCastChecker : SpellCastChecker
    {
        // PORTED_RVA: 0x8aea4b4
        public InventorySlotPointSpellCastChecker(ILogger logger)
            : base(logger)
        {
        }

        // PORTED_RVA: 0x8aea4e4
        public override bool CheckAir(IEntity entity, ISpellDescription newSpellDescription)
        {
            return false;
        }

        // PORTED_RVA: 0x8aea4ec
        public override bool CheckUid(IEntity entity, ISpellDescription newSpellDescription, int targetUid)
        {
            return false;
        }

        // PORTED_RVA: 0x8aea4f4
        public override bool CheckPoint(IEntity entity, ISpellDescription newSpellDescription, Vector2D point)
        {
            return false;
        }

        // PORTED_RVA: 0x8aea4fc
        public override bool CheckInventorySlotUid(IEntity entity, ISpellDescription spellDescription, int targetUid, string inventoryId, string slotId)
        {
            return false;
        }

        // PORTED_RVA: 0x8aea504
        public override bool CheckInventorySlotPoint(IEntity entity, ISpellDescription spellDescription, Vector2D point, string inventoryId, string slotId)
        {
            if (!spellDescription.SpellTarget.CheckStartCastInventorySlotPoint(entity, point, inventoryId, slotId, spellDescription))
            {
                return false;
            }
            if (spellDescription.CustomScript != null)
            {
                return spellDescription.CustomScript.OnCheckInventorySlotPoint(entity, spellDescription, point, inventoryId, slotId);
            }
            return true;
        }
    }
}
