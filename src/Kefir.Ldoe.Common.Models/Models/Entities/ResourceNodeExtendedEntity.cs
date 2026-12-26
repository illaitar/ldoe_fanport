// PORTED_CLASS: Models.Entities.ResourceNodeExtendedEntity
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Ecs.Strategy;
using Models.Model.BehaviorTreeMemory;
using Models.Model.SearchTarget;
using Models.Model.SelectedRegularGridAgent;
using Models.Model.SelectedSpellCastController;
using Models.Model.Spell;
using Models.Model.SpellSlot;
using Models.Model.SpellTarget;
using Models.Model.SpellTargetsSettingsDescription;
using Models.Model.Stats;

namespace Models.Entities
{
    public class ResourceNodeExtendedEntity : ResourceNodeEntity, IResourceNodeExtendedEntity, IResourceNodeEntity, IEntity, IDescribedModel<IEntityDescription>, IModel, IProperty, IIdentified, IDescribed<IEntityDescription>
    {
        private readonly ISelectedRegularGridAgent RegularGridAgent;
        private readonly IStats Stats;
        private readonly ISelectedSpell SelectedSpell;
        private readonly ISpellTarget SpellTarget;
        private readonly ISelectedSpellCastController SpellCastController;
        private readonly IModels<ISpellSlot> SpellSlots;
        private readonly IBehaviorTreeMemory BehaviorTreeMemory;
        private readonly ISearchTarget SearchTarget;

        // PORTED_RVA: 0x8c2b070
        public ResourceNodeExtendedEntity(string id, IEntityDescription description, IEntityContext context)
            : base(id, description, context)
        {
            var allKeysStrategy = new AllKeysStrategy();
            var references = context.References;
            var spellTargetsSettings = references.Get<ISpellTargetsSettingsDescription>("spell_targets_settings");
            var spellSlots = references.Get<ISpellSlotDescription>("spell_slots");
            var spellTargetsSettingDescription = spellTargetsSettings["default"];

            RegularGridAgent = AddProperty(new SelectedRegularGridAgent("regular_grid_agent", this));
            Stats = AddProperty(new Stats("stats", this));
            SelectedSpell = AddProperty(new SelectedSpell("sp", this));
            SpellTarget = AddProperty(new SpellTarget("st", this, spellTargetsSettingDescription));
            SpellCastController = AddProperty(new SelectedSpellCastController("spell_cast_controller", this));
            SpellSlots = AddProperty(new LazyModels<ISpellSlotDescription, ISpellSlot>("spell_slots", this, spellSlots, allKeysStrategy));
            BehaviorTreeMemory = AddProperty(new BehaviorTreeMemory("memory", this));
            SearchTarget = AddProperty(new SearchTarget("search_target", this));
        }
    }
}
