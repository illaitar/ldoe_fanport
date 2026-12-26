// PORTED_CLASS: Models.Entities.QuickRatingGroupEntity
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.Model;
using Models.Model.ChatMessages;
using Models.Model.IndexesModel;
using Models.Model.QuickRatingItems;

namespace Models.Entities
{
    public class QuickRatingGroupEntity : Entity<IEntityDescription>, IQuickRatingGroupEntity, IEntity, IDescribedModel<IEntityDescription>, IModel, IProperty, IIdentified, IDescribed<IEntityDescription>
    {
        private readonly IIndexesModel IndexesModel;

        // PORTED_RVA: 0x8c29ad0
        public IQuickRatingItems QuickRatingItems { get; }

        // PORTED_RVA: 0x8c29ad8
        public IChatMessages ChatMessages { get; }

        // PORTED_RVA: 0x8c298e8
        public QuickRatingGroupEntity(string id, IEntityDescription description, IEntityContext context)
            : base(id, description, context)
        {
            QuickRatingItems = AddProperty(new QuickRatingItems("qr_items", this));
            IndexesModel = AddProperty(new IndexesModel("indexes", this));
            ChatMessages = AddProperty(new ChatMessages("chat", this));
        }
    }
}
