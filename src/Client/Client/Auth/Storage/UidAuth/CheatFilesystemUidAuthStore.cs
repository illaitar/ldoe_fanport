// PORTED_CLASS: Client.Auth.Storage.UidAuth.CheatFilesystemUidAuthStore
using Client.Cheats;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;

namespace Client.Auth.Storage.UidAuth
{
    public class CheatFilesystemUidAuthStore : IUidAuthStore
    {
        private readonly IUidAuthStore _store;

        // PORTED_RVA: 0x5358a10
        public CheatFilesystemUidAuthStore(IUidAuthStore store)
        {
            _store = store;
        }

        // PORTED_RVA: 0x5358a40
        public IAwaiter<IValue> GetUidAuth()
        {
            return _store.GetUidAuth();
        }

        // PORTED_RVA: 0x5358ae0
        public async IAwaiter<IEither<IValue, IValue>> SaveUidAuth(IValue data)
        {
            if (CheatPrefs.GetInt("fail_filesystem_save") > 0)
            {
                return new Left<IValue, IValue>(new StringValue("cheat_fail"));
            }

            return await _store.SaveUidAuth(data);
        }

        // PORTED_RVA: 0x5358bc8
        public async IAwaiter<IEither<IValue, IValue>> DeleteUidAuth()
        {
            if (CheatPrefs.GetInt("fail_filesystem_delete") > 0)
            {
                return new Left<IValue, IValue>(new StringValue("cheat_fail"));
            }

            return await _store.DeleteUidAuth();
        }
    }
}
