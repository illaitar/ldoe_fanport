// PORTED_CLASS: Models.SpellCastChecker.UidSpellCastChecker
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Utility.Logger;
using Models.Maths;
using Models.Model.Spell;

namespace Models.SpellCastChecker
{
    public class UidSpellCastChecker : SpellCastChecker
    {
        // PORTED_RVA: 0x8aeb6c4
        public UidSpellCastChecker(ILogger logger)
            : base(logger)
        {
        }

        // PORTED_RVA: 0x8aeb6f4
        public override bool CheckAir(IEntity entity, ISpellDescription newSpellDescription)
        {
            return false;
        }

        // PORTED_RVA: 0x8aeb6fc
        public override bool CheckUid(IEntity entity, ISpellDescription newSpellDescription, int targetUid)
        {
            if (!newSpellDescription.SpellTarget.CheckStartCastUid(entity, targetUid, newSpellDescription))
            {
                return false;
            }
            if (newSpellDescription.CustomScript != null)
            {
                return newSpellDescription.CustomScript.OnCheckUid(entity, newSpellDescription, targetUid);
            }
            return true;
        }

        // PORTED_RVA: 0x8aeb988
        public override bool CheckPoint(IEntity entity, ISpellDescription newSpellDescription, Vector2D point)
        {
            return false;
        }

        // PORTED_RVA: 0x8aeb990
        public override bool CheckInventorySlotUid(IEntity entity, ISpellDescription spellDescription, int targetUid, string inventoryId, string slotId)
        {
            return false;
        }

        // PORTED_RVA: 0x8aeb998
        public override bool CheckInventorySlotPoint(IEntity entity, ISpellDescription spellDescription, Vector2D point, string inventoryId, string slotId)
        {
            return false;
        }
    }
}
