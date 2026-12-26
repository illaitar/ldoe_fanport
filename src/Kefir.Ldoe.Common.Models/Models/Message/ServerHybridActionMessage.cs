// PORTED_CLASS: Models.Message.ServerHybridActionMessage
using System.Collections.Generic;
using Framework.Legacy.Core.Property;
using Models.Extensions;
using Models.HybridActions;
using Models.Property;

namespace Models.Message
{
    public class ServerHybridActionMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly IntProperty _actionId = new IntProperty("action_id", 0);
        private readonly ValueDictionaryProperty _args = new ValueDictionaryProperty("args");
        private readonly StringProperty _actionGuid = new StringProperty("action_guid");

        public ServerHybridActionsIds ActionId
        {
            // PORTED_RVA: 0x8b214a8
            get => (ServerHybridActionsIds)_actionId.Value;
        }

        // PORTED_RVA: 0x8b214f0
        public ServerHybridActionMessage(ServerHybridActionsIds serverActionId, IDictionary<string, object> args = null, string actionGuid = "")
            : base("server_hybrid_action")
        {
            AddProperties();
            _actionId.Value = (int)serverActionId;
            _actionGuid.Value = actionGuid;
            if (args != null)
            {
                foreach (KeyValuePair<string, object> arg in args)
                {
                    _args.Add(arg.Key, arg.Value.ConvertToIValue());
                }
            }
        }

        // PORTED_RVA: 0x8b21980
        private void AddProperties()
        {
            _data.AddProperty(_actionId);
            _data.AddProperty(_args);
            _data.AddProperty(_actionGuid);
        }
    }
}
