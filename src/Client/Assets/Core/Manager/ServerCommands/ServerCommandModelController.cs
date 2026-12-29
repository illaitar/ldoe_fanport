// PORTED_CLASS: Assets.Core.Manager.ServerCommands.ServerCommandModelController
using Assets.Core.Manager.BtlConnectManager;
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;
using Framework.Legacy.Ecs.Resource;
using LdoeClient.Callbacks;
using LdoeClient.Models;

namespace Assets.Core.Manager.ServerCommands
{
    public sealed class ServerCommandModelController : IServerCommandModelController, IServerCommandProcessor
    {
        private IServerCommandModel _serverCommandModel;
        private IBtlConnection _btlConnection;
        private IResource _resourcesVersion;
        private bool _inited;
        private IUserModel _userModel;
        private GameManager _manager;
        private Awaiter<bool> _syncChanged = new Awaiter<bool>();

        // PORTED_RVA: 0x57edddc
        public ServerCommandModelController()
        {
            _syncChanged.Complete(true);
        }

        // PORTED_RVA: 0x57ede94
        public void Init(GameManager manager, Player player, IBtlConnection btlConnection)
        {
            if (!_inited)
            {
                _manager = manager;
                _inited = true;
                _userModel = player.Context.SyncModels.UserModel;
                _btlConnection = btlConnection;
                _serverCommandModel = player.ServerCommandModel;
                _resourcesVersion = _userModel.Resources["resources_version"];
                ExecuteLogicOnInit();
                Attach();
            }
        }

        // PORTED_RVA: 0x57ee504
        private void Attach()
        {
            _resourcesVersion.AmountChanged += OnResourceVersionChanged;
            _serverCommandModel.Attach(this);
        }

        // PORTED_RVA: 0x57ee0e8
        private void ExecuteLogicOnInit()
        {
            if (!_serverCommandModel.IsEmpty)
            {
                if (_resourcesVersion.Amount > _serverCommandModel.GetVersion())
                {
                    _serverCommandModel.Complete(new ServerCommandCompleteData(ServerCommandCompleteState.Execute, new StringValue("fail"), _serverCommandModel.StandardLeft));
                }
                else
                {
                    _serverCommandModel.Complete(new ServerCommandCompleteData(ServerCommandCompleteState.Empty, null, _serverCommandModel.StandardRight));
                }
            }
        }

        // PORTED_RVA: 0x57ee6a8
        private void ExecuteLogicAfterFail()
        {
            if (!_serverCommandModel.IsEmpty)
            {
                if (_resourcesVersion.Amount > _serverCommandModel.GetVersion())
                {
                    _serverCommandModel.Complete(new ServerCommandCompleteData(ServerCommandCompleteState.Execute, new StringValue("fail"), _serverCommandModel.StandardLeft));
                }
                else if (_serverCommandModel.ClientCommand.ReconnectAttempts > 0)
                {
                    _serverCommandModel.ClientCommand.SubtractReconnectAttempts();
                    StartCommand(_serverCommandModel.ClientCommand);
                }
                else
                {
                    _serverCommandModel.Complete(new ServerCommandCompleteData(ServerCommandCompleteState.Denied, null, _serverCommandModel.StandardLeft));
                }
            }
        }

        // PORTED_RVA: 0x57eefac
        public void InvokeCommand(IClientCommand command)
        {
            _manager.CryptoManager.PatchJob.Start();
            StartCommand(command);
        }

        // PORTED_RVA: 0x57eece8
        private void StartCommand(IClientCommand command)
        {
            if (_syncChanged.IsCompleted)
            {
                _syncChanged = new Awaiter<bool>();
            }
            if (_manager != null && (_manager.SyncGameManager == null || !_manager.SyncGameManager.IsInited))
            {
                ExecuteOfflineCommand(command);
                return;
            }
            _btlConnection.UdpHost.SendMessage(command.GetMessage(), new SimpleCallbacks(Ack, Fail));
        }

        private void ExecuteOfflineCommand(IClientCommand command)
        {
            IMessage message = command?.GetMessage();
            if (message == null)
            {
                Fail(new StringValue("validation_error"));
                return;
            }

            if (message.Type == "decrease_resource")
            {
                IValue packed = message.To(ReplicationSettings.Default);
                string resourceId = packed?.TryGetNode(1)?.AsString(string.Empty) ?? string.Empty;
                int amount = packed?.TryGetNode(2)?.AsInt(0) ?? 0;

                if (amount <= 0)
                {
                    _resourcesVersion.Amount++;
                    Ack(new NullValue());
                    return;
                }

                if (!string.IsNullOrEmpty(resourceId)
                    && _userModel != null
                    && _userModel.Resources.TryGetValue(resourceId, out IResource resource)
                    && resource.Amount >= amount)
                {
                    resource.Amount -= amount;
                    _resourcesVersion.Amount++;
                    _manager.SyncGameManager?.SaveOfflineEnergy();
                    Ack(new NullValue());
                    return;
                }

                Fail(new StringValue("validation_error"));
                return;
            }

            Fail(new StringValue("validation_error"));
        }

        // PORTED_RVA: 0x57eeff8
        private void Ack(IValue value)
        {
            if (_inited)
            {
                _serverCommandModel.Complete(new ServerCommandCompleteData(ServerCommandCompleteState.Execute, value, new Right<IValue, IValue>(value)));
            }
        }

        // PORTED_RVA: 0x57ef168
        private async void Fail(IValue value)
        {
            if (_inited)
            {
                if (_serverCommandModel.CheckValidation(value))
                {
                    _serverCommandModel.Complete(new ServerCommandCompleteData(ServerCommandCompleteState.FailExecute, value, new Left<IValue, IValue>(value)));
                    return;
                }
                await _syncChanged;
                ExecuteLogicAfterFail();
            }
        }

        // PORTED_RVA: 0x57ef228
        private static void DebugFailValue(IServerCommandModel serverCommandModel, IValue value)
        {
            if (!serverCommandModel.IsEmpty)
            {
                _ = serverCommandModel.ClientCommand.Type;
            }
        }

        // PORTED_RVA: 0x57ef3a8
        private void OnResourceVersionChanged(IResource resource, long oldvalue, long newvalue)
        {
            OnSyncChanged();
        }

        // PORTED_RVA: 0x57ef3ac
        private void OnSyncChanged()
        {
            _syncChanged.Complete(true);
        }

        // PORTED_RVA: 0x57ef400
        private void Detach()
        {
            _resourcesVersion.AmountChanged -= OnResourceVersionChanged;
            _serverCommandModel.Detach(this);
        }

        // PORTED_RVA: 0x57ef570
        public void Dispose()
        {
            if (_inited)
            {
                _inited = false;
                Detach();
            }
        }
    }
}
