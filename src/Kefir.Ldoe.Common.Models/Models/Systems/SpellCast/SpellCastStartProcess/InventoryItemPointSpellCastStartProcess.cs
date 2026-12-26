// PORTED_CLASS: Models.Systems.SpellCast.SpellCastStartProcess.InventoryItemPointSpellCastStartProcess
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Utility.Loggers;
using Models.Maths;
using Models.Model.Inventories;
using Models.Model.InventoryItem;
using Models.Model.Spell;
using Models.Model.SpellTarget;
using Models.Model.TargetInput;
using Models.SpellCastChecker;
using Models.SpellCastController;

namespace Models.Systems.SpellCast.SpellCastStartProcess
{
    public class InventoryItemPointSpellCastStartProcess : SpellCastStartProcess
    {
        private readonly ISpellCastChecker _checker;

        // PORTED_RVA: 0x8a8ba84
        public InventoryItemPointSpellCastStartProcess(ILoggers loggers)
        {
            _checker = new InventorySlotPointSpellCastChecker(loggers.Get("InventorySlotPointSpellCastChecker"));
        }

        // PORTED_RVA: 0x8a911e8
        public override bool Check(IEntity caster, ISpellDescription spellDescription, ITargetInput targetInput, ISpellCastController spellCastController)
        {
            if (!_checker.CheckCommon(caster, spellDescription, spellCastController))
            {
                return false;
            }
            return _checker.CheckInventorySlotPoint(caster, spellDescription, targetInput.PointTarget, targetInput.InventoryId, targetInput.SlotId);
        }

        // PORTED_RVA: 0x8a91494
        protected override void SetSpellTarget(IEntity caster, ITargetInput targetInput)
        {
            Vector2D pointTarget = targetInput.PointTarget;
            string inventoryId = targetInput.InventoryId;
            string slotId = targetInput.SlotId;
            IInventoryItemDescription itemDescription = GetInventories(caster)[inventoryId].GetSlot(slotId).ItemDescription;
            GetSpellTarget(caster).SetInventorySlotPointTarget(pointTarget, inventoryId, slotId, itemDescription);
        }

        // PORTED_RVA: 0x8a919bc
        protected override Vector2D GetRotatePoint(IEntity caster, ITargetInput targetInput)
        {
            return targetInput.PointTarget;
        }

        // PORTED_RVA: 0x8a918ec
        private ISpellTarget GetSpellTarget(IEntity entity)
        {
            return entity.Get<ISpellTarget>("st");
        }

        // PORTED_RVA: 0x8a9181c
        private IInventories GetInventories(IEntity entity)
        {
            return entity.Get<IInventories>("inventories");
        }
    }
}
