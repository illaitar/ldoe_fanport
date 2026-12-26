// PORTED_CLASS: Assets.Core.Manager.LocalCommands.ClientLocalCommand
using System.Collections.Generic;
using Assets.Core.Any;
using Extensions;
using Assets.Core.Factory;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Entity;

namespace Assets.Core.Manager.LocalCommands
{
    public class ClientLocalCommand : LocalCommand
    {
        private const string CommandKey = "command";
        private readonly IClientCommand _clientCommand;

        // PORTED_RVA: 0x585bb80
        public override string Type => "client_local_command";

        // PORTED_RVA: 0x585bbc0
        public ClientLocalCommand(GameManager manager, IDictionary<string, object> initNode) : base(manager, initNode)
        {
            if (initNode.ContainsKey("command"))
            {
                IDictionary<string, object> node = initNode.GetNode("command");
                _clientCommand = FactoryManager.Factory.Build<IClientCommand>(node.GetString("type", ""), new object[] { manager.Player, node });
            }
        }

        // PORTED_RVA: 0x585be34
        public ClientLocalCommand(IEntity entity, IClientCommand clientCommand) : base(entity)
        {
            _clientCommand = clientCommand;
        }

        // PORTED_RVA: 0x585be60
        public override void Execute()
        {
            Entity.Context.Player.ServerCommandModel.AddAction(_clientCommand);
            OnExecute();
        }

        // PORTED_RVA: 0x585bfa0
        protected override void OnSerialize(ISerializeWriter writer)
        {
            writer.NextValue();
            writer.WriteKeyValue("command", _clientCommand);
        }
    }
}
