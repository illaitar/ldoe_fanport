// PORTED_CLASS: Models.Entities.LootContainerEntity
using System.Collections.Generic;
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Ecs.Resource;
using Framework.Legacy.Ecs.Strategy;
using Framework.Legacy.Ecs.String;
using Framework.Legacy.Resource.Static;
using Models.Model.Appearance;
using Models.Model.AppearanceDescription;
using Models.Model.BoolModel;
using Models.Model.Byte;
using Models.Model.CharacterDescription;
using Models.Model.HealthHistory;
using Models.Model.Int;
using Models.Model.Inventories;
using Models.Model.Inventory;
using Models.Model.LocationTriggers;
using Models.Model.Long;
using Models.Model.RadiationBackground;
using Models.Model.SelectedBattleAgent;
using Models.Model.SelectedEntitiesAgent;
using Models.Model.SelectedSkin;
using Models.Model.SkinGroup;
using Models.Model.State;
using Models.Model.StringSetModel;
using Models.Model.Tag;
using Models.Model.Transform;

namespace Models.Entities
{
    public class LootContainerEntity : Entity<IEntityDescription>, ILootContainerEntity, IEntity, IDescribedModel<IEntityDescription>, IModel, IProperty, IIdentified, IDescribed<IEntityDescription>
    {
        private readonly IInventories Inventories;
        private readonly ISelectedEntitiesAgent EntitiesAgent;
        private readonly ISelectedBattleAgent BattleAgent;
        private readonly IModels<IState> States;
        private readonly IBoolModel RemoveFlag;
        private readonly ISelectedModel<IRadiationBackgroundDescription> RadiationBackground;
        private readonly IStringSetModel EquipSlots;
        private readonly IString PId;
        private readonly ISelectedModel<ICharacterDescription> PD;
        private readonly IString BindId;
        private readonly IString BindPartyId;
        private readonly ILong BindTs;
        private readonly LocationTriggersModel LocationTriggers;

        // PORTED_RVA: 0x8c27880
        public ISelectedModel<ICharacterDescription> Character { get; }

        // PORTED_RVA: 0x8c27888
        public ITransformModel Transform { get; }

        // PORTED_RVA: 0x8c27890
        public IInt NavCell { get; }

        // PORTED_RVA: 0x8c27898
        public IByte NavNode { get; }

        // PORTED_RVA: 0x8c278a0
        public IResource Health { get; }

        // PORTED_RVA: 0x8c278a8
        public IHealthHistory HealthHistory { get; }

        // PORTED_RVA: 0x8c278b0
        public IAppearance Appearance { get; }

        // PORTED_RVA: 0x8c278b8
        public IModels<ISelectedSkin> Skins { get; }

        // PORTED_RVA: 0x8c278c0
        public ITagModel Tag { get; }

        // PORTED_RVA: 0x8c262e0
        public LootContainerEntity(string id, IEntityDescription description, IEntityContext context)
            : base(id, description, context)
        {
            var references = context.References;
            var allKeysStrategy = new AllKeysStrategy();

            var characters = references.Get<ICharacterDescription>("characters");
            var resources = references.Get<IResourceDescription>("resources");
            var inventories = references.Get<IInventoryDescription>("inventories");
            var states = references.Get<IStateDescription>("states");
            var radiationBackgrounds = references.Get<IRadiationBackgroundDescription>("radiation_backgrounds");
            var strings = references.Get<IStringDescription>("strings");
            var appearanceDescriptions = references.Get<IAppearanceDescription>("appearance");
            var skins = references.Get<ISkinGroupDescription>("skins");
            var tags = references.Get<ITagDescription>("tags");

            var healthDescription = resources.Get<IStaticResourceDescription>("health");
            var entityIdDescription = strings["entity_id"];
            var appearanceDescription = appearanceDescriptions["0"];
            var tagDescription = tags["0"];

            Character = AddProperty(new SelectedModel<ICharacterDescription>("d", this, characters));
            var inventoriesProxy = new ProxyCollection<IInventoryDescription>(inventories, new List<string> { "loot_object" });
            Inventories = AddProperty(new Inventories("inventories", this, inventoriesProxy, allKeysStrategy));
            Transform = AddProperty(new TransformModel("t", this));
            NavCell = AddProperty(new Int("nav_cell", this));
            NavNode = AddProperty(new Byte("nav_node", this));
            EntitiesAgent = AddProperty(new SelectedEntitiesAgent("entities_agent", this));
            BattleAgent = AddProperty(new SelectedBattleAgent("battle_agent", this));
            Health = AddProperty(new StaticResource("h", this, healthDescription));
            HealthHistory = AddProperty(new HealthHistory("hh", this));
            var statesProxy = new ProxyCollection<IStateDescription>(states, new List<string> { "invulnerability" });
            States = AddProperty(new LazyModels<IStateDescription, IState>("sts", this, statesProxy, allKeysStrategy));
            RemoveFlag = AddProperty(new BoolModel("remove_flag", this));
            RadiationBackground = AddProperty(new SelectedModel<IRadiationBackgroundDescription>("radiation_background", this, radiationBackgrounds));
            EquipSlots = AddProperty(new StringSetModel("equip_slots", this));
            PId = AddProperty(new Framework.Legacy.Ecs.String.String("pid", this, entityIdDescription));
            PD = AddProperty(new SelectedModel<ICharacterDescription>("pd", this, characters));
            BindId = AddProperty(new Framework.Legacy.Ecs.String.String("bind_id", this, entityIdDescription));
            BindPartyId = AddProperty(new Framework.Legacy.Ecs.String.String("bind_party_id", this, entityIdDescription));
            BindTs = AddProperty(new Long("bind_ts", this));
            Appearance = AddProperty(new Appearance("appearance", this, appearanceDescription));
            Skins = AddProperty(new LazyModels<ISkinGroupDescription, ISelectedSkin>("skins", this, skins, allKeysStrategy));
            Tag = AddProperty(new TagModel("tag", this, tagDescription));
            LocationTriggers = AddProperty(new LocationTriggersModel("location_triggers", this));
        }
    }
}
