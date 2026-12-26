// PORTED_CLASS: Models.Entities.ResourceItemEntity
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
using Models.Model.BoolModel;
using Models.Model.CharacterDescription;
using Models.Model.HealthHistory;
using Models.Model.SelectedBattleAgent;
using Models.Model.SelectedEntitiesAgent;
using Models.Model.State;
using Models.Model.Transform;

namespace Models.Entities
{
    public class ResourceItemEntity : Entity<IEntityDescription>, IResourceItemEntity, IEntity, IDescribedModel<IEntityDescription>, IModel, IProperty, IIdentified, IDescribed<IEntityDescription>
    {
        private readonly ISelectedEntitiesAgent EntitiesAgent;
        private readonly ISelectedBattleAgent BattleAgent;
        private readonly IModels<IState> States;
        private readonly IBoolModel RemoveFlag;

        // PORTED_RVA: 0x8c2a558
        public ISelectedModel<ICharacterDescription> Character { get; }

        // PORTED_RVA: 0x8c2a560
        public ITransformModel Transform { get; }

        // PORTED_RVA: 0x8c2a568
        public IResource Health { get; }

        // PORTED_RVA: 0x8c2a570
        public IHealthHistory HealthHistory { get; }

        // PORTED_RVA: 0x8c29d90
        public ResourceItemEntity(string id, IEntityDescription description, IEntityContext context)
            : base(id, description, context)
        {
            var references = context.References;
            var allKeysStrategy = new AllKeysStrategy();

            var characters = references.Get<ICharacterDescription>("characters");
            var resources = references.Get<IResourceDescription>("resources");
            var states = references.Get<IStateDescription>("states");
            var healthDescription = resources.Get<IStaticResourceDescription>("health");

            Character = AddProperty(new SelectedModel<ICharacterDescription>("d", this, characters));
            Transform = AddProperty(new TransformModel("t", this));
            EntitiesAgent = AddProperty(new SelectedEntitiesAgent("entities_agent", this));
            BattleAgent = AddProperty(new SelectedBattleAgent("battle_agent", this));
            Health = AddProperty(new StaticResource("h", this, healthDescription));
            HealthHistory = AddProperty(new HealthHistory("hh", this));
            States = AddProperty(new LazyModels<IStateDescription, IState>("sts", this, states, allKeysStrategy));
            RemoveFlag = AddProperty(new BoolModel("remove_flag", this));
        }
    }
}
