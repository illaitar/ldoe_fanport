// PORTED_CLASS: Models.SpellCastChecker.PointSpellCastChecker
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Utility.Logger;
using Models.Maths;
using Models.Model.Spell;

namespace Models.SpellCastChecker
{
    public class PointSpellCastChecker : SpellCastChecker
    {
        // PORTED_RVA: 0x8aeaad4
        public PointSpellCastChecker(ILogger logger)
            : base(logger)
        {
        }

        // PORTED_RVA: 0x8aeab04
        public override bool CheckAir(IEntity entity, ISpellDescription newSpellDescription)
        {
            return false;
        }

        // PORTED_RVA: 0x8aeab0c
        public override bool CheckUid(IEntity entity, ISpellDescription newSpellDescription, int targetUid)
        {
            return false;
        }

        // PORTED_RVA: 0x8aeab14
        public override bool CheckPoint(IEntity entity, ISpellDescription newSpellDescription, Vector2D point)
        {
            if (!newSpellDescription.SpellTarget.CheckStartCastPoint(entity, point, newSpellDescription))
            {
                return false;
            }
            if (newSpellDescription.CustomScript != null)
            {
                return newSpellDescription.CustomScript.OnCheckPoint(entity, newSpellDescription, point);
            }
            return true;
        }

        // PORTED_RVA: 0x8aeadbc
        public override bool CheckInventorySlotUid(IEntity entity, ISpellDescription spellDescription, int targetUid, string inventoryId, string slotId)
        {
            return false;
        }

        // PORTED_RVA: 0x8aeadc4
        public override bool CheckInventorySlotPoint(IEntity entity, ISpellDescription spellDescription, Vector2D point, string inventoryId, string slotId)
        {
            return false;
        }
    }
}
