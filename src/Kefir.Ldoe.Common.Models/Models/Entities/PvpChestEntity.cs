// PORTED_CLASS: Models.Entities.PvpChestEntity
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
using Framework.Legacy.Resource.Static;
using Models.Model.Byte;
using Models.Model.CharacterDescription;
using Models.Model.GridObstacleDescription;
using Models.Model.Int;
using Models.Model.Inventories;
using Models.Model.Inventory;
using Models.Model.Long;
using Models.Model.SelectedBattleAgent;
using Models.Model.State;
using Models.Model.Transform;

namespace Models.Entities
{
    public class PvpChestEntity : Entity<IEntityDescription>, IPvpChestEntity, IEntity, IDescribedModel<IEntityDescription>, IModel, IProperty, IIdentified, IDescribed<IEntityDescription>
    {
        private readonly ISelectedBattleAgent BattleAgent;

        // PORTED_RVA: 0x8c298a0
        public ISelectedModel<ICharacterDescription> Character { get; }

        // PORTED_RVA: 0x8c298a8
        public ITransformModel Transform { get; }

        // PORTED_RVA: 0x8c298b0
        public IInt NavCell { get; }

        // PORTED_RVA: 0x8c298b8
        public IByte NavNode { get; }

        // PORTED_RVA: 0x8c298c0
        public ISelectedModel<IGridObstacleDescription> Obstacle { get; }

        // PORTED_RVA: 0x8c298c8
        public IResource Health { get; }

        // PORTED_RVA: 0x8c298d0
        public IModels<IState> States { get; }

        // PORTED_RVA: 0x8c298d8
        public IInventories Inventories { get; }

        // PORTED_RVA: 0x8c298e0
        public ILong UnlockTs { get; }

        // PORTED_RVA: 0x8c28c54
        public PvpChestEntity(string id, IEntityDescription description, IEntityContext context)
            : base(id, description, context)
        {
            var references = context.References;
            var allKeysStrategy = new AllKeysStrategy();

            var characters = references.Get<ICharacterDescription>("characters");
            var gridObstacles = references.Get<IGridObstacleDescription>("grid_obstacles");
            var resources = references.Get<IResourceDescription>("resources");
            var states = references.Get<IStateDescription>("states");
            var inventories = references.Get<IInventoryDescription>("inventories");
            var healthDescription = resources.Get<IStaticResourceDescription>("health");

            Character = AddProperty(new SelectedModel<ICharacterDescription>("d", this, characters));
            Transform = AddProperty(new TransformModel("t", this));
            NavCell = AddProperty(new Int("nav_cell", this));
            NavNode = AddProperty(new Byte("nav_node", this));
            Obstacle = AddProperty(new SelectedModel<IGridObstacleDescription>("obstacle", this, gridObstacles));
            Health = AddProperty(new StaticResource("h", this, healthDescription));
            var statesProxy = new ProxyCollection<IStateDescription>(states, new List<string> { "invulnerability", "locked" });
            States = AddProperty(new LazyModels<IStateDescription, IState>("sts", this, statesProxy, allKeysStrategy));
            var inventoriesProxy = new ProxyCollection<IInventoryDescription>(inventories, new List<string> { "chest" });
            Inventories = AddProperty(new Inventories("inventories", this, inventoriesProxy, allKeysStrategy));
            BattleAgent = AddProperty(new SelectedBattleAgent("battle_agent", this));
            UnlockTs = AddProperty(new Long("unlock_ts", this));
        }
    }
}
