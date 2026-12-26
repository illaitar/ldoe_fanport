// PORTED_CLASS: Assets.Core.Manager.ServerCommands.ClientCommand
using Assets.Core.Any;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;

namespace Assets.Core.Manager.ServerCommands
{
    public abstract class ClientCommand : IClientCommand, ISerializableObject
    {
        protected Player _player;

        // PORTED_RVA: 0x57d833c
        public bool IsSerializable => true;

        // PORTED_RVA: 0x57d8344
        public int ReconnectAttempts { get; private set; }

        public abstract string Type { get; }

        // PORTED_RVA: 0x57d8354
        public CommandStatus CurrentStatus { get; private set; }

        // PORTED_RVA: 0x57d8364
        protected virtual int MaxReconnectAttempts => 0;

        // PORTED_RVA: 0x57d5c20
        protected ClientCommand(Player player)
        {
            _player = player;
            SetReconnectAttemptsNumber();
        }

        // PORTED_RVA: 0x57d836c
        private void SetReconnectAttemptsNumber()
        {
            ReconnectAttempts = MaxReconnectAttempts;
        }

        public abstract void Serialize(ISerializeWriter writer);

        protected abstract bool Check(IValue value);

        protected abstract void OnExecute(IValue value);

        protected abstract void OnFailExecute();

        // PORTED_RVA: 0x57d8390
        protected virtual void OnDeniedExecute()
        {
        }

        // PORTED_RVA: 0x57d8394
        public void FailExecute()
        {
            CurrentStatus = CommandStatus.ValidationFail;
            OnFailExecute();
        }

        public abstract bool CheckValidation(IValue value);

        public abstract IMessage GetMessage();

        // PORTED_RVA: 0x57d83ac
        public void Execute(IValue value)
        {
            if (Check(value))
            {
                OnExecute(value);
            }
            CurrentStatus = CommandStatus.Success;
        }

        // PORTED_RVA: 0x57d83fc
        public void Added()
        {
            CurrentStatus = CommandStatus.Running;
            OnAdded();
        }

        // PORTED_RVA: 0x57d8414
        protected virtual void OnAdded()
        {
        }

        // PORTED_RVA: 0x57d8418
        public void SubtractReconnectAttempts()
        {
            ReconnectAttempts--;
        }

        // PORTED_RVA: 0x57d8428
        public void Denied()
        {
            CurrentStatus = CommandStatus.Denied;
            OnDeniedExecute();
        }
    }
}
