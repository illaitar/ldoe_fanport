using Assets.Core.Any;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Extensions;

namespace Assets.Core.Manager
{
    public class RealSaveProvider : ISaveProvider
    {
        public static readonly RealSaveProvider Instance = new RealSaveProvider();
        private static readonly IAwaiter<IEither<IValue, IValue>> ForcedSaveAck = CompletedAwaiter.Of(ValueExtensions.Consts.EmptyRight);

        public void Save()
        {
            CryptoManager.SetDirty();
        }

        public IAwaiter<IEither<IValue, IValue>> ForceSaveAndWaitServerAck(SimpleCancellationToken cancellationToken)
        {
            CryptoManager.SetForcedSave();
            return ForcedSaveAck;
        }

        public RealSaveProvider()
        {
        }
    }
}
