// PORTED_CLASS: Assets.Core.Manager.ServerCommands.ServerCommandModel
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Ecs.Resource;

namespace Assets.Core.Manager.ServerCommands
{
    public class ServerCommandModel : IServerCommandModel
    {
        private readonly IResource _serverDataVersion;
        private readonly Player _player;
        private readonly HashSet<IClientCommand> _commandsInQueue = new HashSet<IClientCommand>();
        private long _clientDataVersion;
        private Awaiter<(IEither<IValue, IValue>, bool)> _commandAwaiter;
        private IServerCommandProcessor _serverCommandProcessor;

        // PORTED_RVA: 0x57f097c
        public event ServerAddedAction OnActionAdded;

        // PORTED_RVA: 0x57f0ab4
        public event Action OnCommandDenied;

        // PORTED_RVA: 0x57f0bec
        public event Action OnActionClear;

        // PORTED_RVA: 0x57f0d24
        public event Action OnExecuted;

        // PORTED_RVA: 0x57f0e5c
        public event Action OnFailExecuted;

        // PORTED_RVA: 0x57f0f94
        public ServerCommandModelCheatConfig CheatConfig { get; set; } = new ServerCommandModelCheatConfig(false);

        // PORTED_RVA: 0x57f0fa4
        public IEither<IValue, IValue> StandardRight { get; } = new Right<IValue, IValue>(new NullValue());

        // PORTED_RVA: 0x57f0fac
        public IEither<IValue, IValue> StandardLeft { get; } = new Left<IValue, IValue>(new StringValue("Client command is not invoked"));

        // PORTED_RVA: 0x57f0fb4
        public bool IsSerializable => true;

        // PORTED_RVA: 0x57f0fbc
        public bool IsEmpty => ClientCommand == null;

        // PORTED_RVA: 0x57f0fcc
        public IClientCommand ClientCommand { get; private set; }

        // PORTED_RVA: 0x57f0fdc
        public ServerCommandModel(Player player, IDictionary<string, object> initNode)
        {
            _player = player;
            _clientDataVersion = initNode.GetLong("version", 0L);
            _serverDataVersion = player.Context.SyncModels.UserModel.Resources["resources_version"];
            _commandAwaiter = new Awaiter<(IEither<IValue, IValue>, bool)>();
            _commandAwaiter.Complete((StandardRight, false));
            if (initNode.ContainsKey("action"))
            {
                IDictionary<string, object> node = initNode.GetNode("action");
                ClientCommand = FactoryManager.Factory.Build<IClientCommand>(node.GetString("type", ""), new object[] { player, node });
            }
        }

        // PORTED_RVA: 0x57f1664
        public void Attach(IServerCommandProcessor serverCommandProcessor)
        {
            _serverCommandProcessor = serverCommandProcessor;
            if (ClientCommand != null && _clientDataVersion != _serverDataVersion.Amount)
            {
                _ = AddAction(ClientCommand);
            }
            else
            {
                ClientCommand = null;
            }
        }

        // PORTED_RVA: 0x57f184c
        public long GetVersion()
        {
            return _clientDataVersion;
        }

        // PORTED_RVA: 0x57f1854
        public void SetVersion(long version)
        {
            _clientDataVersion = version;
        }

        // PORTED_RVA: 0x57f185c
        public bool ContainsCommand(Predicate<IClientCommand> predicate)
        {
            if (!predicate(ClientCommand))
            {
                return _commandsInQueue.Contains(predicate);
            }
            return true;
        }

        // PORTED_RVA: 0x57f1764
        public async IAwaiter<(IEither<IValue, IValue>, bool)> AddAction(IClientCommand command)
        {
            _commandsInQueue.Add(command);
            while (!_commandAwaiter.IsCompleted)
            {
                await WaitForCompletion();
            }
            ClientCommand = command;
            _commandsInQueue.Remove(command);
            ClientCommand.Added();
            if (_serverCommandProcessor == null || CheatConfig.FailAllNewCommands)
            {
                FailExecute();
                Clear();
                return (StandardLeft, true);
            }
            _commandAwaiter = new Awaiter<(IEither<IValue, IValue>, bool)>();
            _clientDataVersion = _serverDataVersion.Amount;
            _player.Save();
            _serverCommandProcessor.InvokeCommand(ClientCommand);
            OnActionAdded?.Invoke(command);
            (IEither<IValue, IValue>, bool) result = await WaitForCompletion();
            Clear();
            return result;
        }

        // PORTED_RVA: 0x57f18dc
        public async IAwaiter<(IEither<IValue, IValue>, bool)> WaitForCompletion()
        {
            return await _commandAwaiter;
        }

        // PORTED_RVA: 0x57f19a4
        public void Complete(IServerCommandCompleteData completeData)
        {
            switch (completeData.CommandState)
            {
                case ServerCommandCompleteState.Denied:
                    Denied();
                    break;
                case ServerCommandCompleteState.FailExecute:
                    FailExecute();
                    break;
                case ServerCommandCompleteState.Execute:
                    Execute(completeData.Value);
                    break;
            }
            _clientDataVersion = _serverDataVersion.Amount;
            PrivateComplete(completeData.SuccessData);
        }

        // PORTED_RVA: 0x57f1e24
        private void PrivateComplete(IEither<IValue, IValue> success)
        {
            bool item = false;
            if (success.IsLeft)
            {
                string text = success.AsLeft.AsString(string.Empty);
                if (!string.IsNullOrEmpty(text))
                {
                    item = text == "disconnect" || text == "not_connected" || text.Contains("timeout");
                }
            }
            _commandAwaiter?.Complete((success, item));
        }

        // PORTED_RVA: 0x57f20bc
        private void Clear()
        {
            ClientCommand = null;
            _player.Save();
            OnActionClear?.Invoke();
        }

        // PORTED_RVA: 0x57f1bc4
        private void Denied()
        {
            ClientCommand.Denied();
            OnCommandDenied?.Invoke();
        }

        // PORTED_RVA: 0x57f211c
        public bool CheckValidation(IValue value)
        {
            return ClientCommand.CheckValidation(value);
        }

        // PORTED_RVA: 0x57f1c8c
        private void FailExecute()
        {
            ClientCommand.FailExecute();
            OnFailExecuted?.Invoke();
        }

        // PORTED_RVA: 0x57f1d54
        private void Execute(IValue value)
        {
            ClientCommand.Execute(value);
            OnExecuted?.Invoke();
        }

        // PORTED_RVA: 0x57f21c8
        public void Detach(IServerCommandProcessor serverCommandProcessor)
        {
            _serverCommandProcessor = null;
        }

        // PORTED_RVA: 0x57f21d4
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("version", _clientDataVersion);
            if (ClientCommand != null)
            {
                writer.NextValue();
                writer.WriteKeyValue("action", ClientCommand);
            }
            writer.WriteDictionaryEnd();
        }
    }
}
