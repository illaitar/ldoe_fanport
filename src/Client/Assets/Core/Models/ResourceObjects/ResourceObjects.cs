// PORTED_CLASS: Assets.Core.Models.ResourceObjects.ResourceObjects
using System.Collections.Generic;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.TsNow;
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Either;
using Models.Unit;

namespace Assets.Core.Models.ResourceObjects
{
    public class ResourceObjects : IndexedCollection<ResourceObjectModel, ResourceObjectContext>
    {
        // PORTED_RVA: 0x5c42d3c
        public ResourceObjects(LocationModel locationModel, ITsNow tsNow, ResourceObjectContext context, IDictionary<string, object> initNode)
            : base(locationModel, tsNow, context, initNode)
        {
        }

        // PORTED_RVA: 0x5c42db4
        protected override IEither<Unit, ResourceObjectModel> BuildItem(string uid, string descriptionId, IDictionary<string, object> rawData)
        {
            if (!_context.Descriptions.TryGetValue(descriptionId, out ResourceObjectDescription description))
            {
                return new Left<Unit, ResourceObjectModel>(Unit.unit);
            }
            return new Right<Unit, ResourceObjectModel>(new ResourceObjectModel(descriptionId, description, rawData));
        }

        // PORTED_RVA: 0x5c42efc
        protected override string GetDescriptionId(ResourceObjectModel item)
        {
            return item.Id;
        }

        // PORTED_RVA: 0x5c42f10
        protected override string GetItemId(ResourceObjectModel item)
        {
            return item.Id;
        }

        // PORTED_RVA: 0x5c42f24
        protected override void OnItemAdded(ResourceObjectModel item)
        {
        }

        // PORTED_RVA: 0x5c42f28
        protected override void OnItemRemoved(ResourceObjectModel item)
        {
        }
    }
}
