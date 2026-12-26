// PORTED_CLASS: Models.Entities.Gifts.OutgoingGifts
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.String;
using Models.Model.HybridStorageModel;

namespace Models.Entities.Gifts
{
    public class OutgoingGifts : HybridStorageModel
    {
        private readonly HybridStorageModel _sendingGifts;
        private readonly HybridStorageModel _sentGifts;

        // PORTED_RVA: 0x8c3d1e8
        public OutgoingGifts(string id, IEntity entity)
            : base(id, entity)
        {
            _sendingGifts = _data.AddProperty(new HybridStorageModel("sending_gifts", entity, (propertyId, _) => BuildGift(propertyId, entity)));
            _sentGifts = _data.AddProperty(new HybridStorageModel("sent_gifts", entity, (propertyId, _) => BuildGift(propertyId, entity)));
        }

        // PORTED_RVA: 0x8c46334
        private static IProperty BuildGift(string id, IEntity entity)
        {
            return new String(id, entity, StringDescription.Huge);
        }
    }
}
