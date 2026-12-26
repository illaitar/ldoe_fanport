// PORTED_CLASS: Models.Model.SpellCustomScripts.MultipleSpellCustomScriptDescription
using System.Collections.Generic;
using System.Linq;
using Framework.Legacy.Ecs.Entity;
using Models.Maths;
using Models.Model.Spell;

namespace Models.Model.SpellCustomScripts
{
    public class MultipleSpellCustomScriptDescription : SpellCustomScriptDescription
    {
        private readonly IEnumerable<ISpellCustomScriptDescription> _scripts;

        // PORTED_RVA: 0x8b530b0
        public IEnumerable<ISpellCustomScriptDescription> Scripts => _scripts;

        // PORTED_RVA: 0x8b53080
        public MultipleSpellCustomScriptDescription(string id, string type, IEnumerable<ISpellCustomScriptDescription> scripts)
            : base(id, type)
        {
            _scripts = scripts;
        }

        // PORTED_RVA: 0x8b530b8
        public override bool OnCheckAir(IEntity caster, ISpellDescription spellDescription)
        {
            return _scripts.All(script => script.OnCheckAir(caster, spellDescription));
        }

        // PORTED_RVA: 0x8b531bc
        public override bool OnCheckUid(IEntity caster, ISpellDescription spellDescription, int targetUid)
        {
            return _scripts.All(script => script.OnCheckUid(caster, spellDescription, targetUid));
        }

        // PORTED_RVA: 0x8b532d0
        public override bool OnCheckPoint(IEntity caster, ISpellDescription spellDescription, Vector2D point)
        {
            return _scripts.All(script => script.OnCheckPoint(caster, spellDescription, point));
        }

        // PORTED_RVA: 0x8b533e8
        public override bool OnCheckInventorySlotUid(IEntity caster, ISpellDescription spellDescription, int targetUid, string inventoryId, string slotId)
        {
            return _scripts.All(script => script.OnCheckInventorySlotUid(caster, spellDescription, targetUid, inventoryId, slotId));
        }

        // PORTED_RVA: 0x8b5352c
        public override bool OnCheckInventorySlotPoint(IEntity caster, ISpellDescription spellDescription, Vector2D point, string inventoryId, string slotId)
        {
            return _scripts.All(script => script.OnCheckInventorySlotPoint(caster, spellDescription, point, inventoryId, slotId));
        }
    }
}
