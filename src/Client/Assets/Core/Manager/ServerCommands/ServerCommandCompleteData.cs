// PORTED_CLASS: Assets.Core.Manager.ServerCommands.ServerCommandCompleteData
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;

namespace Assets.Core.Manager.ServerCommands
{
    public struct ServerCommandCompleteData : IServerCommandCompleteData
    {
        // PORTED_RVA: 0x57f0964
        public ServerCommandCompleteState CommandState { get; }

        // PORTED_RVA: 0x57f096c
        public IValue Value { get; }

        // PORTED_RVA: 0x57f0974
        public IEither<IValue, IValue> SuccessData { get; }

        // PORTED_RVA: 0x57ee670
        public ServerCommandCompleteData(ServerCommandCompleteState commandState, IValue value, IEither<IValue, IValue> successData)
        {
            CommandState = commandState;
            Value = value;
            SuccessData = successData;
        }
    }
}
