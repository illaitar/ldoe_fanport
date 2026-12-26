// PORTED_CLASS: Models.SpellCastChecker.AirSpellCastChecker
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Utility.Logger;
using Models.Maths;
using Models.Model.Spell;

namespace Models.SpellCastChecker
{
    public class AirSpellCastChecker : SpellCastChecker
    {
        // PORTED_RVA: 0x8aea2a4
        public AirSpellCastChecker(ILogger logger)
            : base(logger)
        {
        }

        // PORTED_RVA: 0x8aea304
        public override bool CheckAir(IEntity entity, ISpellDescription newSpellDescription)
        {
            if (newSpellDescription.CustomScript != null)
            {
                return newSpellDescription.CustomScript.OnCheckAir(entity, newSpellDescription);
            }
            return true;
        }

        // PORTED_RVA: 0x8aea494
        public override bool CheckUid(IEntity entity, ISpellDescription newSpellDescription, int targetUid)
        {
            return false;
        }

        // PORTED_RVA: 0x8aea49c
        public override bool CheckPoint(IEntity entity, ISpellDescription newSpellDescription, Vector2D point)
        {
            return false;
        }

        // PORTED_RVA: 0x8aea4a4
        public override bool CheckInventorySlotUid(IEntity entity, ISpellDescription spellDescription, int targetUid, string inventoryId, string slotId)
        {
            return false;
        }

        // PORTED_RVA: 0x8aea4ac
        public override bool CheckInventorySlotPoint(IEntity entity, ISpellDescription spellDescription, Vector2D point, string inventoryId, string slotId)
        {
            return false;
        }
    }
}
