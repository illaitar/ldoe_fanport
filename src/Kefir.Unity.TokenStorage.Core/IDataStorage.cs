// PORTED_CLASS: Unity.TokenStorage.Core.IDataStorage
using System.Collections.Generic;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Maybe;
using Framework.Core.Unit;

namespace Unity.TokenStorage.Core
{
    public interface IDataStorage
    {
        IAwaiter<IEither<string, Unit>> Delete(string key);
        IAwaiter<IEither<string, Unit>> DeleteAll();
        IAwaiter<IEither<string, IMaybe<string>>> Get(string key);
        IAwaiter<IEither<string, IMaybe<Dictionary<string, string>>>> GetAll();
        IAwaiter<IEither<string, Unit>> Put(string key, string value);
    }
}
