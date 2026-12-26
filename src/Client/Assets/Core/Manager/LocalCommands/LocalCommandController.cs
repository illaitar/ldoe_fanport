// PORTED_CLASS: Assets.Core.Manager.LocalCommands.LocalCommandController
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;

namespace Assets.Core.Manager.LocalCommands
{
    public class LocalCommandController : BaseCoreController
    {
        private readonly GameManager _manager;

        // PORTED_RVA: 0x585f688
        public LocalCommandModel LocalCommandModel { get; private set; }

        // PORTED_RVA: 0x585f698
        public LocalCommandController(GameManager manager)
        {
            _manager = manager;
        }

        // PORTED_RVA: 0x585f6c8
        protected override void OnActivate()
        {
            IDictionary<string, object> initNode = _manager.CryptoManager.LoadLocalCommands();
            LocalCommandModel = new LocalCommandModel(_manager, initNode);
            Attach();
            LocalCommandModel.ExecuteLogicOnInit();
        }

        // PORTED_RVA: 0x585fed4
        public async IAwaiter<Unit> AddAction(ILocalCommand command)
        {
            LocalCommandModel.AddAction(command);
            SaveLocalCommandsFileJob localCommandsJob = _manager.CryptoManager.LocalCommandsJob;
            localCommandsJob.Start();
            await AsyncExtensions.WaitForConditionAsync(() => localCommandsJob.IsDone);
            return Unit.unit;
        }

        // PORTED_RVA: 0x672ca44
        public async IAwaiter<bool> TryExecuteAction<T>(ILocalCommand command, Func<T, IAwaiter<bool>> action, T parameter)
        {
            await AddAction(command);
            bool result = await action(parameter);
            Cancel(command);
            return result;
        }

        // PORTED_RVA: 0x585ffbc
        public void Cancel(ILocalCommand command)
        {
            LocalCommandModel.Cancel(command);
            Save();
        }

        // PORTED_RVA: 0x585fdec
        private void Attach()
        {
            LocalCommandModel.OnExecuted += OnExecute;
        }

        // PORTED_RVA: 0x5860104
        private void Detach()
        {
            LocalCommandModel.OnExecuted -= OnExecute;
        }

        // PORTED_RVA: 0x586022c
        private void OnExecute()
        {
            Save();
        }

        // PORTED_RVA: 0x5860038
        private void Save()
        {
            _manager.CryptoManager.LocalCommandsJob.Start();
        }

        // PORTED_RVA: 0x5860230
        protected override void OnDeactivate()
        {
            Detach();
        }
    }
}
