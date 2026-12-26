// PORTED_CLASS: Assets.Core.Manager.ServerCommands.ConvertResourceCommand
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using Models.Message;

namespace Assets.Core.Manager.ServerCommands
{
    public abstract class ConvertResourceCommand : ClientCommand
    {
        protected abstract string ConverterId { get; }

        // PORTED_RVA: 0x57d9fd8
        protected ConvertResourceCommand(Player player, IDictionary<string, object> initNode) : base(player)
        {
        }

        // PORTED_RVA: 0x57d5950
        protected ConvertResourceCommand(Player player) : base(player)
        {
        }

        // PORTED_RVA: 0x57d9fdc
        protected override bool Check(IValue value)
        {
            return true;
        }

        // PORTED_RVA: 0x57d9fe4
        protected override void OnExecute(IValue value)
        {
        }

        // PORTED_RVA: 0x57d9fe8
        protected override void OnFailExecute()
        {
        }

        // PORTED_RVA: 0x57d9fec
        public override IMessage GetMessage()
        {
            return new ConvertResourceMessage(ConverterId);
        }

        // PORTED_RVA: 0x57da064
        public override bool CheckValidation(IValue value)
        {
            return value.AsString() == "validation_error";
        }

        // PORTED_RVA: 0x57da124
        public override void Serialize(ISerializeWriter writer)
        {
            if (!string.IsNullOrEmpty(Type))
            {
                writer.WriteDictionaryStart();
                writer.WriteKeyValue("type", Type);
                writer.WriteDictionaryEnd();
            }
        }
    }
}
