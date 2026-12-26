// PORTED_CLASS: Models.Model.SpellCustomScripts.LootFurnitureSpellCustomScriptDescription
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Resource;
using Framework.Legacy.Resource.Limited;
using Models.BattleAgent;
using Models.EntitiesAgent;
using Models.Maths;
using Models.Model.BoolModel;
using Models.Model.Contracts.Contract;
using Models.Model.DescriptionModel;
using Models.Model.FurnitureDescription;
using Models.Model.SelectedBattleAgent;
using Models.Model.SelectedEntitiesAgent;
using Models.Model.Spell;

namespace Models.Model.SpellCustomScripts
{
    public class LootFurnitureSpellCustomScriptDescription : SpellCustomScriptDescription
    {
        private IContractDescription Contract { get; }

        // PORTED_RVA: 0x8b5239c
        public IResourceDescription LimitResource { get; }

        // PORTED_RVA: 0x8b52358
        public LootFurnitureSpellCustomScriptDescription(string id, string type, IResourceDescription limitResource, IContractDescription contract)
            : base(id, type)
        {
            LimitResource = limitResource;
            Contract = contract;
        }

        // PORTED_RVA: 0x8b523a4
        public override bool OnCheckUid(IEntity caster, ISpellDescription spellDescription, int targetUid)
        {
            IEntity target = GetEntitiesAgent(caster)[targetUid];
            return TargetCheck(target) && SelfCheck(caster);
        }

        // PORTED_RVA: 0x8b525d8
        private bool TargetCheck(IEntity target)
        {
            return GetFurniture(target).LootResource != null;
        }

        // PORTED_RVA: 0x8b52690
        private bool SelfCheck(IEntity caster)
        {
            return CheckApartment(caster) && CheckVisitor(caster) && CheckLoot(caster) && CheckLimit(caster);
        }

        // PORTED_RVA: 0x8b52834
        private bool CheckApartment(IEntity caster)
        {
            return GetBattleAgent(caster).BattleDescription.IsApartment;
        }

        // PORTED_RVA: 0x8b52954
        private bool CheckVisitor(IEntity caster)
        {
            return !GetIsApartmentOwner(caster).Value;
        }

        // PORTED_RVA: 0x8b52a0c
        private bool CheckLoot(IEntity caster)
        {
            return !GetIsApartmentLooted(caster).Value;
        }

        // PORTED_RVA: 0x8b52ac4
        private bool CheckLimit(IEntity caster)
        {
            LimitedResource resource = GetResources(caster).Get<LimitedResource>(LimitResource.Id);
            return resource.Amount < resource.Description.Maximum;
        }

        // PORTED_RVA: 0x8b53060
        public override bool OnCheckAir(IEntity caster, ISpellDescription spellDescription)
        {
            return false;
        }

        // PORTED_RVA: 0x8b53068
        public override bool OnCheckPoint(IEntity caster, ISpellDescription spellDescription, Vector2D point)
        {
            return false;
        }

        // PORTED_RVA: 0x8b53070
        public override bool OnCheckInventorySlotUid(IEntity caster, ISpellDescription spellDescription, int targetUid, string inventoryId, string slotId)
        {
            return false;
        }

        // PORTED_RVA: 0x8b53078
        public override bool OnCheckInventorySlotPoint(IEntity caster, ISpellDescription spellDescription, Vector2D point, string inventoryId, string slotId)
        {
            return false;
        }

        // PORTED_RVA: 0x8b52494
        private IEntitiesAgent GetEntitiesAgent(IEntity entity)
        {
            return entity.Get<ISelectedEntitiesAgent>("entities_agent").Value;
        }

        // PORTED_RVA: 0x8b526ec
        private IFurnitureDescription GetFurniture(IEntity entity)
        {
            return entity.Get<IDescriptionModel<IFurnitureDescription>>("furniture").Description;
        }

        // PORTED_RVA: 0x8b52cac
        private IBattleAgent GetBattleAgent(IEntity entity)
        {
            return entity.Get<ISelectedBattleAgent>("battle_agent").Value;
        }

        // PORTED_RVA: 0x8b52df0
        private IBoolModel GetIsApartmentOwner(IEntity entity)
        {
            return entity.Get<IBoolModel>("is_apartment_owner");
        }

        // PORTED_RVA: 0x8b52ec0
        private IBoolModel GetIsApartmentLooted(IEntity entity)
        {
            return entity.Get<IBoolModel>("is_apartment_looted");
        }

        // PORTED_RVA: 0x8b52f90
        private IModels<IResource> GetResources(IEntity entity)
        {
            return entity.Get<IModels<IResource>>("resources");
        }
    }
}
