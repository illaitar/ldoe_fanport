// PORTED_CLASS: Models.Entities.PartyRoom.PartyChatMessage
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using Models.Model.ChatMessage;
using Models.Model.HybridStorageModel;

namespace Models.Entities.PartyRoom
{
    public class PartyChatMessage : HybridStorageModel, IChatMessage, IModel, IProperty, IIdentified
    {
        private readonly StringProperty _partyMemberIndex = new StringProperty("i");
        private readonly StringProperty _message = new StringProperty("m");
        private readonly BoolProperty _isSystem = new BoolProperty("s");
        private readonly StringProperty _additional = new StringProperty("a");

        // PORTED_RVA: 0x8c43024
        public string Index => _partyMemberIndex.Value;

        // PORTED_RVA: 0x8c4306c
        public string Text => _message.Value;

        // PORTED_RVA: 0x8c430b4
        public bool IsSystem => _isSystem.Value;

        // PORTED_RVA: 0x8c430fc
        public string Additional => _additional.Value;

        // PORTED_RVA: 0x8c43144
        public PartyChatMessage(string id, IEntity entity)
            : base(id, entity)
        {
            AddProperties();
        }

        // PORTED_RVA: 0x8c432d4
        private void AddProperties()
        {
            AddProperty(_partyMemberIndex);
            AddProperty(_message);
            AddProperty(_isSystem);
            AddProperty(_additional);
        }
    }
}
