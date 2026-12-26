// PORTED_CLASS: Models.Entities.Gifts.GiftProperty
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Strategy;
using Models.Model.HybridStorageModel;

namespace Models.Entities.Gifts
{
    public class GiftProperty : HybridStorageModel
    {
        private readonly StringProperty _externalReward = new StringProperty("er");
        private readonly StringProperty _senderUid = new StringProperty("su");
        private readonly StringProperty _senderTagName = new StringProperty("tn");
        private readonly LongProperty _senderTagIndex = new LongProperty("ti");
        private readonly StringProperty _destinationUid = new StringProperty("du");
        private readonly StringProperty _destinationTagName = new StringProperty("dtn");
        private readonly LongProperty _destinationTagIndex = new LongProperty("dti");

        // PORTED_RVA: 0x8c45aa0
        public string ExternalReward => _externalReward.Value;

        // PORTED_RVA: 0x8c45ae8
        public string SenderTagName => _senderTagName.Value;

        // PORTED_RVA: 0x8c45b30
        public GiftProperty(string id, IEntity entity, IStrategy strategy = null)
            : base(id, entity, null, strategy)
        {
            AddProperties();
        }

        // PORTED_RVA: 0x8c45d7c
        private void AddProperties()
        {
            _data.AddProperty(_externalReward);
            _data.AddProperty(_senderUid);
            _data.AddProperty(_senderTagName);
            _data.AddProperty(_senderTagIndex);
            _data.AddProperty(_destinationUid);
            _data.AddProperty(_destinationTagName);
            _data.AddProperty(_destinationTagIndex);
        }
    }
}
