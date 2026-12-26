// PORTED_CLASS: Assets.Core.Models.Builder.Building.ServerIntegration.VoidServerAdapter
#pragma warning disable 1998
using System;
using Assets.Core.Models.Entity;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;

namespace Assets.Core.Models.Builder.Building.ServerIntegration
{
    public class VoidServerAdapter : IServerBuildingAdapter
    {
        private static readonly IServerBuildingAdapter _instance = new VoidServerAdapter();
        private static readonly ValueTuple<IEither<IValue, IValue>, bool> _result = (new Right<IValue, IValue>(new StringValue(string.Empty)), false);

        // PORTED_RVA: 0x5f006ec
        public static IServerBuildingAdapter Instance => _instance;

        // PORTED_RVA: 0x5f00740
        private VoidServerAdapter()
        {
        }

        // PORTED_RVA: 0x5f00748
        public async IAwaiter<ValueTuple<IEither<IValue, IValue>, bool>> UpgradeOnServer(EntityContext context, IServerBuildCommandContext buildContext)
        {
            return _result;
        }

        // PORTED_RVA: 0x5f007f8
        public async IAwaiter<ValueTuple<IEither<IValue, IValue>, bool>> ReplaceOnServer(EntityContext context, IServerBuildCommandContext buildContext)
        {
            return _result;
        }

        // PORTED_RVA: 0x5f008a8
        public async IAwaiter<ValueTuple<IEither<IValue, IValue>, bool>> BuildOnServer(EntityContext context, IServerBuildCommandContext buildContext)
        {
            return _result;
        }

        // PORTED_RVA: 0x5f00958
        public async IAwaiter<ValueTuple<IEither<IValue, IValue>, bool>> MoveOnServer(EntityContext context, IServerBuildCommandContext buildContext)
        {
            return _result;
        }

        // PORTED_RVA: 0x5f00a08
        public async IAwaiter<ValueTuple<IEither<IValue, IValue>, bool>> RemoveOnServer(EntityContext context, IServerBuildCommandContext buildContext)
        {
            return _result;
        }

        // PORTED_RVA: 0x5f00ab8
        public async IAwaiter<ValueTuple<IEither<IValue, IValue>, bool>> UnsetOnServer(EntityContext context, IServerBuildCommandContext buildContext)
        {
            return _result;
        }
    }
}
