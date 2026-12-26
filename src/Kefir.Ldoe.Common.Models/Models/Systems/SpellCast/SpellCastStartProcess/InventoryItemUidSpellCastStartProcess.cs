// PORTED_CLASS: Models.Systems.SpellCast.SpellCastStartProcess.InventoryItemUidSpellCastStartProcess
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Utility.Loggers;
using Models.EntitiesAgent;
using Models.Maths;
using Models.Model.Inventories;
using Models.Model.InventoryItem;
using Models.Model.SelectedEntitiesAgent;
using Models.Model.Spell;
using Models.Model.SpellTarget;
using Models.Model.TargetInput;
using Models.Model.Transform;
using Models.SpellCastChecker;
using Models.SpellCastController;

namespace Models.Systems.SpellCast.SpellCastStartProcess
{
    public class InventoryItemUidSpellCastStartProcess : SpellCastStartProcess
    {
        private readonly ISpellCastChecker _checker;

        // PORTED_RVA: 0x8a8b974
        public InventoryItemUidSpellCastStartProcess(ILoggers loggers)
        {
            _checker = new InventorySlotUidSpellCastChecker(loggers.Get("InventorySlotUidSpellCastChecker"));
        }

        // PORTED_RVA: 0x8a91a5c
        public override bool Check(IEntity caster, ISpellDescription spellDescription, ITargetInput targetInput, ISpellCastController spellCastController)
        {
            if (!_checker.CheckCommon(caster, spellDescription, spellCastController))
            {
                return false;
            }
            return _checker.CheckInventorySlotUid(caster, spellDescription, targetInput.IndexTarget, targetInput.InventoryId, targetInput.SlotId);
        }

        // PORTED_RVA: 0x8a91cf4
        protected override void SetSpellTarget(IEntity caster, ITargetInput targetInput)
        {
            int indexTarget = targetInput.IndexTarget;
            string inventoryId = targetInput.InventoryId;
            string slotId = targetInput.SlotId;
            IInventoryItemDescription itemDescription = GetInventories(caster)[inventoryId].GetSlot(slotId).ItemDescription;
            GetSpellTarget(caster).SetInventorySlotUidTarget(indexTarget, inventoryId, slotId, itemDescription);
        }

        // PORTED_RVA: 0x8a9220c
        protected override Vector2D GetRotatePoint(IEntity caster, ITargetInput targetInput)
        {
            IEntity entityByIndex = GetEntityByIndex(caster, targetInput.IndexTarget);
            return GetTransform(entityByIndex).Position;
        }

        // PORTED_RVA: 0x8a9213c
        private ISpellTarget GetSpellTarget(IEntity entity)
        {
            return entity.Get<ISpellTarget>("st");
        }

        // PORTED_RVA: 0x8a9206c
        private IInventories GetInventories(IEntity entity)
        {
            return entity.Get<IInventories>("inventories");
        }

        // PORTED_RVA: 0x8a9234c
        private IEntity GetEntityByIndex(IEntity entity, int index)
        {
            return GetEntitiesAgent(entity)[index];
        }

        // PORTED_RVA: 0x8a924d0
        private IEntitiesAgent GetEntitiesAgent(IEntity entity)
        {
            return entity.Get<ISelectedEntitiesAgent>("entities_agent").Value;
        }

        // PORTED_RVA: 0x8a92400
        private ITransformModel GetTransform(IEntity entity)
        {
            return entity.Get<ITransformModel>("t");
        }
    }
}
