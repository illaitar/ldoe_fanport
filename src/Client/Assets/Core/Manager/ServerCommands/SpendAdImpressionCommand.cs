// PORTED_CLASS: Assets.Core.Manager.ServerCommands.SpendAdImpressionCommand
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using Models.Message;

namespace Assets.Core.Manager.ServerCommands
{
    public class SpendAdImpressionCommand : ClientCommand
    {
        // PORTED_RVA: 0x57ebabc
        public override string Type => "spend_ad_impression";

        // PORTED_RVA: 0x57ebafc
        public SpendAdImpressionCommand(Player player, IDictionary<string, object> initNode) : base(player)
        {
        }

        // PORTED_RVA: 0x57ebb04
        public SpendAdImpressionCommand(Player player) : base(player)
        {
        }

        // PORTED_RVA: 0x57ebb0c
        protected override bool Check(IValue value)
        {
            return true;
        }

        // PORTED_RVA: 0x57ebb14
        protected override void OnExecute(IValue value)
        {
        }

        // PORTED_RVA: 0x57ebb18
        protected override void OnFailExecute()
        {
        }

        // PORTED_RVA: 0x57ebb1c
        public override bool CheckValidation(IValue value)
        {
            return value.AsString() == "validation_error";
        }

        // PORTED_RVA: 0x57ebbdc
        public override IMessage GetMessage()
        {
            return new IncreaseResourceWithMaximumMessage("ad_impressions", 1);
        }

        // PORTED_RVA: 0x57ebc4c
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("type", Type);
            writer.WriteDictionaryEnd();
        }
    }
}
