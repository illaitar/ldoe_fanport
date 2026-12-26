// PORTED_CLASS: Client.LdoeKeyStore.CheatKeyStoreWrapper
namespace Client.LdoeKeyStore
{
    public class CheatKeyStoreWrapper : global::Client.LdoeKeyStore.IKeyStoreWrapper
    {
        private readonly global::Client.LdoeKeyStore.IKeyStoreWrapper _keyStoreWrapper;
        private const int _timeout = 4;

        // PORTED_RVA: 0x4eb0f44
        public CheatKeyStoreWrapper(global::Client.LdoeKeyStore.IKeyStoreWrapper keyStoreWrapper)
        {
            _keyStoreWrapper = keyStoreWrapper;
        }

        // PORTED_RVA: 0x4eb0f74
        public async global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<string, global::Framework.Core.Unit.Unit>> Put(string key, string value)
        {
            await TimeoutIfSet("timeout_put");
            if (global::Client.Cheats.CheatPrefs.GetInt("fail_put", 0) > 0)
            {
                return new global::Framework.Core.Either.Left<string, global::Framework.Core.Unit.Unit>("cheat_fail");
            }

            return await _keyStoreWrapper.Put(key, value);
        }

        // PORTED_RVA: 0x4eb1070
        public async global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<string, global::Framework.Core.Maybe.IMaybe<string>>> Get(string key)
        {
            await TimeoutIfSet("timeout_get");
            if (global::Client.Cheats.CheatPrefs.GetInt("fail_get", 0) > 0)
            {
                return new global::Framework.Core.Either.Left<string, global::Framework.Core.Maybe.IMaybe<string>>("cheat_fail");
            }

            if (global::Client.Cheats.CheatPrefs.GetInt("fail_get_corrupt", 0) > 0)
            {
                return new global::Framework.Core.Either.Right<string, global::Framework.Core.Maybe.IMaybe<string>>(
                    new global::Framework.Core.Maybe.Just<string>("___not_valid_base64___"));
            }

            return await _keyStoreWrapper.Get(key);
        }

        // PORTED_RVA: 0x4eb1158
        public async global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<string, global::Framework.Core.Unit.Unit>> Delete(string key)
        {
            await TimeoutIfSet("timeout_delete");
            if (global::Client.Cheats.CheatPrefs.GetInt("fail_delete", 0) > 0)
            {
                return new global::Framework.Core.Either.Left<string, global::Framework.Core.Unit.Unit>("cheat_fail");
            }

            return await _keyStoreWrapper.Delete(key);
        }

        // PORTED_RVA: 0x4eb1240
        public global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<string, global::Framework.Core.Maybe.IMaybe<global::System.Collections.Generic.Dictionary<string, string>>>> GetAll()
        {
            return _keyStoreWrapper.GetAll();
        }

        // PORTED_RVA: 0x4eb12e4
        public async global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Either.IEither<string, global::Framework.Core.Unit.Unit>> DeleteAll()
        {
            await TimeoutIfSet("timeout_delete");
            if (global::Client.Cheats.CheatPrefs.GetInt("fail_delete", 0) > 0)
            {
                return new global::Framework.Core.Either.Left<string, global::Framework.Core.Unit.Unit>("cheat_fail");
            }

            return await _keyStoreWrapper.DeleteAll();
        }

        // PORTED_RVA: 0x4eb13ac
        private static async global::Framework.Async.Awaiter.IAwaiter<global::Framework.Core.Unit.Unit> TimeoutIfSet(string flagKey)
        {
            if (global::Client.Cheats.CheatPrefs.GetInt(flagKey, 0) > 0)
            {
                await global::Assets.Core.Extensions.AsyncExtensions.ContinueInMainThread(global::System.Threading.Tasks.Task.Delay(_timeout * 1000));
            }

            return global::Framework.Core.Unit.Unit.unit;
        }
    }
}
