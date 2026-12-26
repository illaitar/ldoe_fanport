// PORTED_CLASS: Assets.Core.Manager.ServerCommands.InvokeServerHybridActionCommand
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using Models.Message;

namespace Assets.Core.Manager.ServerCommands
{
    public class InvokeServerHybridActionCommand : ClientCommand
    {
        private readonly new Player _player;
        private readonly HybridActionContext _context;
        private readonly string _actionGuid;

        // PORTED_RVA: 0x57e37e8
        public override string Type => "client_server_hybrid";

        // PORTED_RVA: 0x57e3828
        public InvokeServerHybridActionCommand(Player player, HybridActionContext context) : this(player, context, Guid.NewGuid().ToString())
        {
        }

        // PORTED_RVA: 0x57e3880
        public InvokeServerHybridActionCommand(Player player, HybridActionContext context, string actionGuid) : base(player)
        {
            _player = player;
            _context = context;
            _actionGuid = actionGuid;
        }

        // PORTED_RVA: 0x57e38dc
        public InvokeServerHybridActionCommand(Player player, IDictionary<string, object> initNode) : base(player)
        {
            _player = player;
            _context = new HybridActionContext(initNode.TryGetNode("action"));
            _actionGuid = initNode.GetString("action_guid", "");
        }

        // PORTED_RVA: 0x57e39f0
        protected override bool Check(IValue value)
        {
            return _context.Check(_player);
        }

        // PORTED_RVA: 0x57e3a0c
        protected override void OnExecute(IValue value)
        {
            _context.OnExecute(_player);
        }

        // PORTED_RVA: 0x57e3a28
        protected override void OnFailExecute()
        {
            _context.OnFail(_player);
        }

        // PORTED_RVA: 0x57e3a44
        public override bool CheckValidation(IValue value)
        {
            return true;
        }

        // PORTED_RVA: 0x57e3a4c
        public override IMessage GetMessage()
        {
            return new ServerHybridActionMessage(_context.ServerActionId, _context.ServerActionArgs, _actionGuid);
        }

        // PORTED_RVA: 0x57e3ad0
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("type", Type);
            writer.NextValue();
            writer.WriteKeyValue("action", _context);
            writer.NextValue();
            writer.WriteKeyValue("action_guid", _actionGuid);
            writer.WriteDictionaryEnd();
        }
    }
}
