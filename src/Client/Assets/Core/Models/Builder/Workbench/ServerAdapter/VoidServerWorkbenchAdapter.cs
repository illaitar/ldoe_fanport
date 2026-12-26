// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.ServerAdapter.VoidServerWorkbenchAdapter
using System;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Entity;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using Models.Message;

namespace Assets.Core.Models.Builder.Workbench.ServerAdapter
{
    public class VoidServerWorkbenchAdapter : IServerWorkbenchAdapter
    {
        private static VoidServerWorkbenchAdapter _instance;
        private static ValueTuple<IEither<IValue, IValue>, bool> _result;

        // PORTED_RVA: 0x5ea6bb4
        public static IServerWorkbenchAdapter Instance => _instance ??= new VoidServerWorkbenchAdapter();

        // PORTED_RVA: 0x5eafbc4
        static VoidServerWorkbenchAdapter()
        {
            _result = new ValueTuple<IEither<IValue, IValue>, bool>(
                new Right<IValue, IValue>(new NullValue()), false);
        }

        // PORTED_RVA: 0x5eaf8c0
        public VoidServerWorkbenchAdapter()
        {
        }

        // PORTED_RVA: 0x5eaf8c8
        public async IAwaiter<ValueTuple<IEither<IValue, IValue>, bool>> Start(
            EntityContext context,
            IServerWorkbenchCommandContext buildContext)
        {
            return _result;
        }

        // PORTED_RVA: 0x5eaf978
        public async IAwaiter<ValueTuple<IEither<IValue, IValue>, bool>> Stop(
            EntityContext context,
            IServerWorkbenchCommandContext buildContext)
        {
            return _result;
        }

        // PORTED_RVA: 0x5eafa28
        public async IAwaiter<ValueTuple<IEither<IValue, IValue>, bool>> MoveProgressOnce(
            EntityContext context,
            IServerWorkbenchCommandContext buildContext)
        {
            return _result;
        }

        // PORTED_RVA: 0x5eafad8
        public IMessage GetSkipMessage(
            string gridId,
            string workbenchGuid,
            string resourceId,
            int skipAmount,
            string actionGuid)
        {
            return new DecreaseResourceMessage(resourceId, skipAmount);
        }

        // PORTED_RVA: 0x5eafb44
        public IClientCommand GetSkipByAdsCommand(
            EntityContext context,
            IServerWorkbenchCommandContext buildContext)
        {
            return new SpendAdImpressionCommand(context.Player);
        }

        // PORTED_RVA: 0x5eafbbc
        public bool CheckFinishRecipe(
            EntityContext context,
            IServerWorkbenchCommandContext buildContext)
        {
            return true;
        }

        // PORTED_RVA: 0x690d82c
        public async IAwaiter<bool> SyncRecipe<TWorkbench>(TWorkbench clientWorkbench)
            where TWorkbench : IWorkbench, IWorkbenchDataSynchronizer
        {
            return true;
        }
    }
}
