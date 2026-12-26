// PORTED_CLASS: Models.Entities.Gifts.IncomingGifts
using System.Collections.Generic;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Strategy;
using Models.Model.HybridStorageModel;

namespace Models.Entities.Gifts
{
    public class IncomingGifts : HybridStorageModel
    {
        private static readonly IStrategy _incomingGiftsStrategy;

        // PORTED_RVA: 0x8c46004
        static IncomingGifts()
        {
            _incomingGiftsStrategy = new DefinitionsStrategy(
                new Dictionary<Definition, IStrategy>
                {
                    {
                        Definition.Client,
                        new ExceptStrategy(new string[] { "du", "dtn", "dti", "su" })
                    },
                    {
                        Definition.Database,
                        new ExceptStrategy(new string[] { "du", "dtn", "dti" })
                    }
                });
        }

        // PORTED_RVA: 0x8c3d100
        public IncomingGifts(string id, IEntity entity)
            : base(id, entity, (propertyId, _) => BuildPropertyFactory(propertyId, entity))
        {
        }

        // PORTED_RVA: 0x8c45f68
        private static IProperty BuildPropertyFactory(string id, IEntity entity)
        {
            return new GiftProperty(id, entity, _incomingGiftsStrategy);
        }
    }
}
