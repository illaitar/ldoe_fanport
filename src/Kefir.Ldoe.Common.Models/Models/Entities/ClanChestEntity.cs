// PORTED_CLASS: Models.Entities.ClanChestEntity
using System.Collections.Generic;
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Ecs.Resource;
using Framework.Legacy.Ecs.Strategy;
using Framework.Legacy.Resource.Static;
using Models.Model.CharacterDescription;
using Models.Model.Inventories;
using Models.Model.Inventory;
using Models.Model.Transform;

namespace Models.Entities
{
    public class ClanChestEntity : Entity<IEntityDescription>, IClanChestEntity, IEntity, IDescribedModel<IEntityDescription>, IModel, IProperty, IIdentified, IDescribed<IEntityDescription>
    {
        private readonly IResource Health;
        private readonly IInventories Inventories;

        // PORTED_RVA: 0x8c212bc
        public ISelectedModel<ICharacterDescription> Character { get; }

        // PORTED_RVA: 0x8c212c4
        public ITransformModel Transform { get; }

        // PORTED_RVA: 0x8c20be0
        public ClanChestEntity(string id, IEntityDescription description, IEntityContext context)
            : base(id, description, context)
        {
            var references = context.References;
            var allKeysStrategy = new AllKeysStrategy();

            var characters = references.Get<ICharacterDescription>("characters");
            var resources = references.Get<IResourceDescription>("resources");
            var inventories = references.Get<IInventoryDescription>("inventories");
            var healthDescription = resources.Get<IStaticResourceDescription>("health");

            Character = AddProperty(new SelectedModel<ICharacterDescription>("d", this, characters));
            Health = AddProperty(new StaticResource("h", this, healthDescription));
            Transform = AddProperty(new TransformModel("t", this));
            var inventoriesProxy = new ProxyCollection<IInventoryDescription>(inventories, new List<string> { "clan_chest" });
            Inventories = AddProperty(new Inventories("inventories", this, inventoriesProxy, allKeysStrategy));
        }
    }
}
