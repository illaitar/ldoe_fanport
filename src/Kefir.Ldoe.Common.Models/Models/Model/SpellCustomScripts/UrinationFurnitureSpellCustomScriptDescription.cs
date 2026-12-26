// PORTED_CLASS: Models.Model.SpellCustomScripts.UrinationFurnitureSpellCustomScriptDescription
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Resource;
using Framework.Legacy.Resource.Limited;
using Models.Maths;
using Models.Model.Spell;

namespace Models.Model.SpellCustomScripts
{
    public class UrinationFurnitureSpellCustomScriptDescription : SpellCustomScriptDescription
    {
        private readonly string _urineLevelResource;
        private readonly int _minNeedLevel;

        // PORTED_RVA: 0x8b554e4
        public UrinationFurnitureSpellCustomScriptDescription(string id, string type, string urineLevelResource, int minNeedLevel)
            : base(id, type)
        {
            _urineLevelResource = urineLevelResource;
            _minNeedLevel = minNeedLevel;
        }

        // PORTED_RVA: 0x8b55520
        public override bool OnCheckUid(IEntity caster, ISpellDescription spellDescription, int targetUid)
        {
            return CheckUrineLevel(GetUrineLevelResource(caster).Amount);
        }

        // PORTED_RVA: 0x8b555e4
        public IResource GetUrineLevelResource(IEntity entity)
        {
            return entity.Get<LimitedResource>(_urineLevelResource);
        }

        // PORTED_RVA: 0x8b556a4
        public bool CheckUrineLevel(long urineLevel)
        {
            return urineLevel >= _minNeedLevel;
        }

        // PORTED_RVA: 0x8b556b4
        public override bool OnCheckAir(IEntity caster, ISpellDescription spellDescription)
        {
            return false;
        }

        // PORTED_RVA: 0x8b556bc
        public override bool OnCheckPoint(IEntity caster, ISpellDescription spellDescription, Vector2D point)
        {
            return false;
        }

        // PORTED_RVA: 0x8b556c4
        public override bool OnCheckInventorySlotUid(IEntity caster, ISpellDescription spellDescription, int targetUid, string inventoryId, string slotId)
        {
            return false;
        }

        // PORTED_RVA: 0x8b556cc
        public override bool OnCheckInventorySlotPoint(IEntity caster, ISpellDescription spellDescription, Vector2D point, string inventoryId, string slotId)
        {
            return false;
        }
    }
}
