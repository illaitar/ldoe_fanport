// PORTED_CLASS: Assets.Core.Manager.ServerCommands.DeprecatedCommand
using System;
using Assets.Core.Any;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;

namespace Assets.Core.Manager.ServerCommands
{
    public class DeprecatedCommand : ClientCommand
    {
        // PORTED_RVA: 0x57dbe48
        public override string Type => "deprecated";

        // PORTED_RVA: 0x57dbe88
        public DeprecatedCommand() : base(null)
        {
        }

        // PORTED_RVA: 0x57dbe90
        protected override bool Check(IValue value)
        {
            return false;
        }

        // PORTED_RVA: 0x57dbe98
        protected override void OnExecute(IValue value)
        {
        }

        // PORTED_RVA: 0x57dbe9c
        protected override void OnFailExecute()
        {
        }

        // PORTED_RVA: 0x57dbea0
        public override IMessage GetMessage()
        {
            throw new InvalidOperationException();
        }

        // PORTED_RVA: 0x57dbed8
        public override bool CheckValidation(IValue value)
        {
            return true;
        }

        // PORTED_RVA: 0x57dbee0
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteDictionaryEnd();
        }
    }
}
