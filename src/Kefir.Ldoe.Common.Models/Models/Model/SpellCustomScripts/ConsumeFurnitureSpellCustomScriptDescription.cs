// PORTED_CLASS: Models.Model.SpellCustomScripts.ConsumeFurnitureSpellCustomScriptDescription
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Resource.Limited;
using Models.Maths;
using Models.Model.Spell;

namespace Models.Model.SpellCustomScripts
{
    public class ConsumeFurnitureSpellCustomScriptDescription : SpellCustomScriptDescription
    {
        // PORTED_RVA: 0x8b52228
        public string NeedResource { get; }

        // PORTED_RVA: 0x8b52230
        public int NeedThreshold { get; }

        // PORTED_RVA: 0x8b521e4
        public ConsumeFurnitureSpellCustomScriptDescription(string id, string type, string needResource, int needThreshold)
            : base(id, type)
        {
            NeedResource = needResource;
            NeedThreshold = needThreshold;
        }

        // PORTED_RVA: 0x8b52238
        public override bool OnCheckUid(IEntity caster, ISpellDescription spellDescription, int targetUid)
        {
            return SelfCheck(caster);
        }

        // PORTED_RVA: 0x8b5223c
        private bool SelfCheck(IEntity caster)
        {
            return CheckResource(caster);
        }

        // PORTED_RVA: 0x8b52240
        private bool CheckResource(IEntity caster)
        {
            return GetNeedResource(caster).Amount < NeedThreshold;
        }

        // PORTED_RVA: 0x8b52338
        public override bool OnCheckAir(IEntity caster, ISpellDescription spellDescription)
        {
            return false;
        }

        // PORTED_RVA: 0x8b52340
        public override bool OnCheckPoint(IEntity caster, ISpellDescription spellDescription, Vector2D point)
        {
            return false;
        }

        // PORTED_RVA: 0x8b52348
        public override bool OnCheckInventorySlotUid(IEntity caster, ISpellDescription spellDescription, int targetUid, string inventoryId, string slotId)
        {
            return false;
        }

        // PORTED_RVA: 0x8b52350
        public override bool OnCheckInventorySlotPoint(IEntity caster, ISpellDescription spellDescription, Vector2D point, string inventoryId, string slotId)
        {
            return false;
        }

        // PORTED_RVA: 0x8b52278
        public LimitedResource GetNeedResource(IEntity entity)
        {
            return entity.Get<LimitedResource>(NeedResource);
        }
    }
}
