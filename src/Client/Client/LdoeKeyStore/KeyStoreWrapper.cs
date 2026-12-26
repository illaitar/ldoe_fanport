// PORTED_CLASS: Client.LdoeKeyStore.KeyStoreWrapper
namespace Client.LdoeKeyStore
{
    public class KeyStoreWrapper : global::Client.LdoeKeyStore.IKeyStoreWrapper
    {
        private readonly global::Assets.Core.Any.IStorePlatformProvider _storePlatformProvider;
        private readonly global::Unity.TokenStorage.Core.IDataStorage _dataStorage;

        // PORTED_RVA: 0x4eb36f4
        public KeyStoreWrapper(global::Assets.Core.Any.IStorePlatformProvider storePlatformProvider, global::Unity.TokenStorage.Core.IDataStorage dataStorage)
        {
            _storePlatformProvider = storePlatformProvider;
            _dataStorage = dataStorage;
        }

        // PORTED_RVA: 0x4eb3738
        public async global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<string, global::Framework.Core.Unit.Unit>> Put(string key, string value)
        {
            if (_storePlatformProvider.IsIos())
            {
                await global::Assets.Core.Extensions.AsyncExtensions.ContinueInMainThread(_dataStorage.Delete(key));
            }

            global::Framework.Core.Either.IEither<string, global::Framework.Core.Unit.Unit> result = await _dataStorage.Put(key, value);
            await global::Assets.Core.Extensions.MainThreadSynchronizer.WaitForMainThread();
            return result;
        }

        // PORTED_RVA: 0x4eb3838
        public async global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<string, global::Framework.Core.Maybe.IMaybe<string>>> Get(string key)
        {
            return await global::Assets.Core.Extensions.AsyncExtensions.ContinueInMainThread(_dataStorage.Get(key));
        }

        // PORTED_RVA: 0x4eb3920
        public async global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<string, global::Framework.Core.Unit.Unit>> Delete(string key)
        {
            return await global::Assets.Core.Extensions.AsyncExtensions.ContinueInMainThread(_dataStorage.Delete(key));
        }

        // PORTED_RVA: 0x4eb3a08
        public async global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<string, global::Framework.Core.Maybe.IMaybe<global::System.Collections.Generic.Dictionary<string, string>>>> GetAll()
        {
            return await global::Assets.Core.Extensions.AsyncExtensions.ContinueInMainThread(_dataStorage.GetAll());
        }

        // PORTED_RVA: 0x4eb3ad0
        public async global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<string, global::Framework.Core.Unit.Unit>> DeleteAll()
        {
            return await global::Assets.Core.Extensions.AsyncExtensions.ContinueInMainThread(_dataStorage.DeleteAll());
        }
    }
}
