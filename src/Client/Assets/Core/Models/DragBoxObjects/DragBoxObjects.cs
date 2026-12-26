// PORTED_CLASS: Assets.Core.Models.DragBoxObjects.DragBoxObjects
using System.Collections.Generic;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.TsNow;
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Either;
using Models.Unit;

namespace Assets.Core.Models.DragBoxObjects
{
    public class DragBoxObjects : IndexedCollection<DragBoxObjectModel, DragBoxObjectsContext>
    {
        // PORTED_RVA: 0x5dfc418
        public DragBoxObjects(LocationModel locationModel, ITsNow tsNow, DragBoxObjectsContext context, IDictionary<string, object> initNode)
            : base(locationModel, tsNow, context, initNode)
        {
        }

        // PORTED_RVA: 0x5dfc490
        protected override IEither<Unit, DragBoxObjectModel> BuildItem(string uid, string descriptionId, IDictionary<string, object> rawData)
        {
            if (!_context.Descriptions.TryGetValue(descriptionId, out DragBoxObjectDescription description))
            {
                return new Left<Unit, DragBoxObjectModel>(Unit.unit);
            }
            return new Right<Unit, DragBoxObjectModel>(new DragBoxObjectModel(descriptionId, _context.Context, _tsNow, description, rawData));
        }

        // PORTED_RVA: 0x5dfc5f8
        protected override string GetDescriptionId(DragBoxObjectModel item)
        {
            return item.Id;
        }

        // PORTED_RVA: 0x5dfc60c
        protected override string GetItemId(DragBoxObjectModel item)
        {
            return item.Id;
        }

        // PORTED_RVA: 0x5dfc620
        protected override void OnItemAdded(DragBoxObjectModel item)
        {
        }

        // PORTED_RVA: 0x5dfc624
        protected override void OnItemRemoved(DragBoxObjectModel item)
        {
        }
    }
}
