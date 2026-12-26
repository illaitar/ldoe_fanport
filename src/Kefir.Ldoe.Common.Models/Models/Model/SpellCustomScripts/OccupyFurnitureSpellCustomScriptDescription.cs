// PORTED_CLASS: Models.Model.SpellCustomScripts.OccupyFurnitureSpellCustomScriptDescription
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using Models.EntitiesAgent;
using Models.Maths;
using Models.Model.FurnitureDescription;
using Models.Model.Int;
using Models.Model.SelectedEntitiesAgent;
using Models.Model.Spell;
using Models.Model.UseSlots;

namespace Models.Model.SpellCustomScripts
{
    public class OccupyFurnitureSpellCustomScriptDescription : SpellCustomScriptDescription
    {
        private readonly bool _isInteract;

        // PORTED_RVA: 0x8b53a60
        public OccupyFurnitureSpellCustomScriptDescription(string id, string type, bool isInteract)
            : base(id, type)
        {
            _isInteract = isInteract;
        }

        // PORTED_RVA: 0x8b53a88
        public override bool OnCheckUid(IEntity caster, ISpellDescription spellDescription, int targetUid)
        {
            return CheckSelf(caster) && CheckTarget(caster, targetUid);
        }

        // PORTED_RVA: 0x8b53acc
        private bool CheckSelf(IEntity caster)
        {
            return GetUseFurnitureEntityIndex(caster).Value < 0;
        }

        // PORTED_RVA: 0x8b53b80
        private bool CheckTarget(IEntity caster, int targetUid)
        {
            IEntity target = GetEntitiesAgent(caster)[targetUid];
            IFurnitureDescription furniture = GetFurniture(target);
            int useSlotsCount = furniture.UseSlotsCount;
            if (useSlotsCount > 0 && furniture.InteractSpellsAvailable == _isInteract)
            {
                return GetUseSlots(target).OccupiedSlotsCount < useSlotsCount;
            }
            return false;
        }

        // PORTED_RVA: 0x8b53ea0
        private IEntitiesAgent GetEntitiesAgent(IEntity entity)
        {
            return entity.Get<ISelectedEntitiesAgent>("entities_agent").Value;
        }

        // PORTED_RVA: 0x8b53fe4
        private IFurnitureDescription GetFurniture(IEntity entity)
        {
            return entity.Get<ISelectedModel<IFurnitureDescription>>("furniture").Value;
        }

        // PORTED_RVA: 0x8b5412c
        private IUseSlots GetUseSlots(IEntity entity)
        {
            return entity.Get<IUseSlots>("furniture_use_slots");
        }

        // PORTED_RVA: 0x8b53dd0
        private IInt GetUseFurnitureEntityIndex(IEntity entity)
        {
            return entity.Get<IInt>("use_furniture_entity_index");
        }

        // PORTED_RVA: 0x8b541fc
        public override bool OnCheckAir(IEntity caster, ISpellDescription spellDescription)
        {
            return false;
        }

        // PORTED_RVA: 0x8b54204
        public override bool OnCheckPoint(IEntity caster, ISpellDescription spellDescription, Vector2D point)
        {
            return false;
        }

        // PORTED_RVA: 0x8b5420c
        public override bool OnCheckInventorySlotUid(IEntity caster, ISpellDescription spellDescription, int targetUid, string inventoryId, string slotId)
        {
            return false;
        }

        // PORTED_RVA: 0x8b54214
        public override bool OnCheckInventorySlotPoint(IEntity caster, ISpellDescription spellDescription, Vector2D point, string inventoryId, string slotId)
        {
            return false;
        }
    }
}
