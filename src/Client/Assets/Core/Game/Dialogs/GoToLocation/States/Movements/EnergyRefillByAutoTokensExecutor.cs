// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.States.Movements.EnergyRefillByAutoTokensExecutor
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;

namespace Assets.Core.Game.Dialogs.GoToLocation.States.Movements
{
    public sealed class EnergyRefillByAutoTokensExecutor
    {
        private readonly Player _player;
        private readonly IServerCommandModel _commandModel;
        private readonly IClientCommand _onCompleteCommand;

        // PORTED_RVA: 0x5015fc4
        public EnergyRefillByAutoTokensExecutor(GameManager manager, IClientCommand onCompleteCommand)
        {
            _player = manager.Player;
            _commandModel = manager.Player.ServerCommandModel;
            _onCompleteCommand = onCompleteCommand;
        }

        // PORTED_RVA: 0x5016018
        public async IAwaiter<Unit> Execute()
        {
            _player.GlobalMapMovement.SetLock(true);
            FillEnergyByAutoTokensCommand command = new FillEnergyByAutoTokensCommand(_player);
            await _commandModel.AddAction(command);
            if (command.CurrentStatus == CommandStatus.Success)
            {
                await _commandModel.AddAction(_onCompleteCommand);
            }
            _player.GlobalMapMovement.SetLock(false);
            return Unit.unit;
        }
    }
}
