// PORTED_CLASS: Models.Message.InvokeSimpleServerActionMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class InvokeSimpleServerActionMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _serverAction = new StringProperty("server_action");

        // PORTED_RVA: 0x8b1e7dc
        public InvokeSimpleServerActionMessage(string serverAction)
            : base("invoke_simple_server_action")
        {
            AddProperties();
            _serverAction.Value = serverAction;
        }

        // PORTED_RVA: 0x8b1e8c4
        private void AddProperties()
        {
            _data.AddProperty(_serverAction);
        }
    }
}
