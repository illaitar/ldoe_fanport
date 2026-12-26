// PORTED_CLASS: Assets.Core.Models.LootObjects.LootObjects
using System.Collections.Generic;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.TsNow;
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Either;
using Models.Unit;

namespace Assets.Core.Models.LootObjects
{
    public class LootObjects : IndexedCollection<LootObjectModel, LootObjectsContext>
    {
        // PORTED_RVA: 0x5cd1a2c
        public LootObjects(LocationModel locationModel, ITsNow tsNow, LootObjectsContext context, IDictionary<string, object> initNode)
            : base(locationModel, tsNow, context, initNode)
        {
        }

        // PORTED_RVA: 0x5cd1aa4
        protected override IEither<Unit, LootObjectModel> BuildItem(string uid, string descriptionId, IDictionary<string, object> rawData)
        {
            if (!_context.Context.References.LootObjects.TryGetValue(descriptionId, out LootObjectDescription description))
            {
                return new Left<Unit, LootObjectModel>(Unit.unit);
            }
            return new Right<Unit, LootObjectModel>(new LootObjectModel(uid, _context.Context, description, rawData));
        }

        // PORTED_RVA: 0x5cd1c24
        protected override string GetDescriptionId(LootObjectModel item)
        {
            return item.Id;
        }

        // PORTED_RVA: 0x5cd1c38
        protected override string GetItemId(LootObjectModel item)
        {
            return item.LootDescription.Id;
        }

        // PORTED_RVA: 0x5cd1c58
        protected override void OnItemAdded(LootObjectModel item)
        {
        }

        // PORTED_RVA: 0x5cd1c5c
        protected override void OnItemRemoved(LootObjectModel item)
        {
        }
    }
}
