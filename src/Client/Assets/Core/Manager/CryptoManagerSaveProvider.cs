using Assets.Core.Any;
using Assets.Core.Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Extensions;

namespace Assets.Core.Manager
{
    public class CryptoManagerSaveProvider : ISaveProvider
    {
        private readonly CryptoManager _cryptoManager;

        public CryptoManagerSaveProvider(CryptoManager cryptoManager)
        {
            _cryptoManager = cryptoManager;
        }

        public void Save()
        {
            CryptoManager.SetDirty();
        }

        public async IAwaiter<IEither<IValue, IValue>> ForceSaveAndWaitServerAck(SimpleCancellationToken cancellationToken)
        {
            if (_cryptoManager.IsSendSaveRestricted)
            {
                CryptoManager.SetForcedSave();
                return ValueExtensions.Consts.EmptyRight;
            }

            long targetVersion = _cryptoManager.LastBlobSaveVersion.GetValueOrDefault() + 1;
            long currentVersion = _cryptoManager.LastBlobSaveVersion.GetValueOrDefault();
            while (currentVersion < targetVersion)
            {
                CryptoManager.SetForcedSave();
                IEither<IValue, IValue> result = await _cryptoManager.WaitForSaveSendSuccess();
                if (cancellationToken.IsCancelled)
                {
                    return ValueExtensions.Consts.OperationCanceledLeft;
                }

                if (result.IsLeft)
                {
                    await AsyncExtensions.WaitForFrames(60);
                    if (cancellationToken.IsCancelled)
                    {
                        return ValueExtensions.Consts.OperationCanceledLeft;
                    }
                }
                else
                {
                    currentVersion = _cryptoManager.LastBlobSaveVersion.GetValueOrDefault();
                    if (currentVersion >= targetVersion)
                    {
                        break;
                    }

                    await AsyncExtensions.WaitForFrames(60);
                    if (cancellationToken.IsCancelled)
                    {
                        return ValueExtensions.Consts.OperationCanceledLeft;
                    }
                }
            }

            return ValueExtensions.Consts.EmptyRight;
        }
    }
}
