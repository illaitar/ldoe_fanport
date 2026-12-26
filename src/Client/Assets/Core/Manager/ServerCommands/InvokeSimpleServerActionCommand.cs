// PORTED_CLASS: Assets.Core.Manager.ServerCommands.InvokeSimpleServerActionCommand
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using Models.Message;

namespace Assets.Core.Manager.ServerCommands
{
    public class InvokeSimpleServerActionCommand : ClientCommand
    {
        private readonly string _actionId;

        // PORTED_RVA: 0x57e3e2c
        public override string Type => "simple_server_action";

        // PORTED_RVA: 0x57e3e6c
        public InvokeSimpleServerActionCommand(Player player, IDictionary<string, object> initNode) : base(player)
        {
            _player = player;
            _actionId = initNode.GetString("server_action_id", "");
        }

        // PORTED_RVA: 0x57e3f14
        public override IMessage GetMessage()
        {
            return new InvokeSimpleServerActionMessage(_actionId);
        }

        // PORTED_RVA: 0x57e3f74
        public override bool CheckValidation(IValue value)
        {
            return true;
        }

        // PORTED_RVA: 0x57e3f7c
        protected override bool Check(IValue value)
        {
            return true;
        }

        // PORTED_RVA: 0x57e3f84
        protected override void OnExecute(IValue value)
        {
        }

        // PORTED_RVA: 0x57e3f88
        protected override void OnFailExecute()
        {
        }

        // PORTED_RVA: 0x57e3f8c
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("type", Type);
            writer.NextValue();
            writer.WriteKeyValue("server_action_id", _actionId);
            writer.WriteDictionaryEnd();
        }
    }
}
