// PORTED_CLASS: Assets.Core.ConfirmedAction.ConfirmedActionHandler
namespace Assets.Core.ConfirmedAction
{
    public class ConfirmedActionHandler
    {
        private readonly global::Assets.Core.Manager.ISaveProvider _saveProvider;
        private readonly global::Assets.Core.Manager.RequestManager _requestManager;
        private global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue>> _confirmRequest;
        private global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue>> _confirmAfterSaveRequest;

        // PORTED_RVA: 0x576c95c
        public ConfirmedActionHandler(global::Assets.Core.Manager.ISaveProvider saveProvider, global::Assets.Core.Manager.RequestManager requestManager)
        {
            _saveProvider = saveProvider;
            _requestManager = requestManager;
        }

        // PORTED_RVA: 0x576c370
        public global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue>> ConfirmAfterSave(global::Framework.Legacy.Core.Message.IMessage confirmationMessage, global::Assets.Core.Any.SimpleCancellationToken cancellationToken)
        {
            if (_confirmAfterSaveRequest == null)
            {
                _confirmAfterSaveRequest = InnerConfirmAfterSave(confirmationMessage, cancellationToken);
            }

            return _confirmAfterSaveRequest;
        }

        // PORTED_RVA: 0x576ca9c
        public void ConfirmImmediately(global::Framework.Legacy.Core.Message.IMessage confirmationMessage, global::Assets.Core.Any.SimpleCancellationToken cancellationToken)
        {
            if (_confirmRequest != null)
            {
                return;
            }

            _confirmRequest = ConfirmWithRetry(confirmationMessage, cancellationToken);
        }

        // PORTED_RVA: 0x576c9a0
        private async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue>> InnerConfirmAfterSave(global::Framework.Legacy.Core.Message.IMessage confirmationMessage, global::Assets.Core.Any.SimpleCancellationToken cancellationToken)
        {
            try
            {
                global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue> saveResult = await _saveProvider.ForceSaveAndWaitServerAck(cancellationToken);
                if (saveResult.IsLeft)
                {
                    return saveResult;
                }

                if (cancellationToken.IsCancelled)
                {
                    return global::Models.Extensions.ValueExtensions.Consts.EmptyLeft;
                }

                if (_confirmRequest == null)
                {
                    _confirmRequest = ConfirmWithRetry(confirmationMessage, cancellationToken);
                }

                return await _confirmRequest;
            }
            finally
            {
                _confirmAfterSaveRequest = null;
            }
        }

        // PORTED_RVA: 0x576cadc
        private async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue>> ConfirmWithRetry(global::Framework.Legacy.Core.Message.IMessage confirmationMessage, global::Assets.Core.Any.SimpleCancellationToken cancellationToken)
        {
            global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue> result = global::Models.Extensions.ValueExtensions.Consts.EmptyLeft;
            try
            {
                if (_requestManager?.BtlConnection?.UdpHost?.UdpUserWrapper == null)
                {
                    return new global::Framework.Legacy.Core.Either.Left<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue>(
                        new global::Framework.Legacy.Core.Value.StringValue("offline"));
                }

                while (result.IsLeft)
                {
                    result = await global::Client.Helpers.CoopSyncHelper.SendMessage(_requestManager, confirmationMessage, global::Client.Helpers.CoopSyncHelper.MessageTarget.User);
                    if (cancellationToken.IsCancelled)
                    {
                        return global::Models.Extensions.ValueExtensions.Consts.EmptyLeft;
                    }

                    if (result.IsRight)
                    {
                        return result;
                    }

                    await global::Assets.Core.Extensions.AsyncExtensions.WaitForDelay(global::System.TimeSpan.FromSeconds(3.0));
                    if (cancellationToken.IsCancelled)
                    {
                        return global::Models.Extensions.ValueExtensions.Consts.EmptyLeft;
                    }
                }

                return result;
            }
            finally
            {
                _confirmRequest = null;
            }
        }
    }
}
