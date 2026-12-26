// PORTED_CLASS: Assets.Core.Models.Transport.IndexedTransportModels
using System.Collections.Generic;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.TsNow;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Either;
using Models.Unit;

namespace Assets.Core.Models.Transport
{
    public class IndexedTransportModels : IndexedCollection<TransportModel, TransportModelsContext>
    {
        // PORTED_RVA: 0x5b81020
        public IndexedTransportModels(LocationModel locationModel, ITsNow tsNow, TransportModelsContext context, IDictionary<string, object> initNode)
            : base(locationModel, tsNow, context, initNode)
        {
        }

        // PORTED_RVA: 0x5b81098
        protected override IEither<Unit, TransportModel> BuildItem(string uid, string descriptionId, IDictionary<string, object> rawData)
        {
            if (!_context.Descriptions.TryGetValue(descriptionId, out TransportDescription description))
            {
                return new Left<Unit, TransportModel>(Unit.unit);
            }

            string id = rawData.GetString("id", string.Empty);
            TransportModel model = new TransportModel(id, _context.Context, description, rawData);
            return new Right<Unit, TransportModel>(model);
        }

        // PORTED_RVA: 0x5b82d9c
        protected override string GetItemId(TransportModel item)
        {
            return item.Id;
        }

        // PORTED_RVA: 0x5b82db0
        protected override void OnItemAdded(TransportModel item)
        {
        }

        // PORTED_RVA: 0x5b82db4
        protected override void OnItemRemoved(TransportModel item)
        {
        }

        // PORTED_RVA: 0x5b82db8
        protected override string GetDescriptionId(TransportModel item)
        {
            return item.TransportDescription.Id;
        }
    }
}
