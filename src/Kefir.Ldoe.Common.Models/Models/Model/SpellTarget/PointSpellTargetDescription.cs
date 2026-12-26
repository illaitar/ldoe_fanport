// PORTED_CLASS: Models.Model.SpellTarget.PointSpellTargetDescription
using Framework.Legacy.Ecs.Entity;
using Models.Maths;
using Models.Model.Spell;
using Models.Model.Transform;

namespace Models.Model.SpellTarget
{
    public class PointSpellTargetDescription : SpellTargetDescription
    {
        // PORTED_RVA: 0x8b4c03c
        public PointSpellTargetDescription(string id, string type)
            : base(id, type)
        {
        }

        // PORTED_RVA: 0x8b4c044
        public override bool CheckStartCastUid(IEntity entity, int index, ISpellDescription spell)
        {
            return false;
        }

        // PORTED_RVA: 0x8b4c04c
        public override bool CheckCastUid(IEntity entity, int index, ISpellDescription spell)
        {
            return false;
        }

        // PORTED_RVA: 0x8b4c054
        public override bool CheckStartCastInventorySlotUid(IEntity entity, int index, string inventoryId, string slotId, ISpellDescription spell)
        {
            return false;
        }

        // PORTED_RVA: 0x8b4c05c
        public override bool CheckStartCastPoint(IEntity entity, Vector2D point, ISpellDescription spell)
        {
            Vector2D position = entity.Get<ITransformModel>("t").Position;
            float sqrDistance = Vector2D.SqrDistance(position, point);
            if (sqrDistance > spell.SqrRange)
            {
                entity.Context.Loggers.Get("PointSpellTargetDescription").Debug("spell.SqrRange < sqrDistance");
                return false;
            }
            return true;
        }

        // PORTED_RVA: 0x8b4c4a0
        public override bool CheckStartCastInventorySlotPoint(IEntity entity, Vector2D point, string inventoryId, string slotId, ISpellDescription spell)
        {
            return false;
        }
    }
}
