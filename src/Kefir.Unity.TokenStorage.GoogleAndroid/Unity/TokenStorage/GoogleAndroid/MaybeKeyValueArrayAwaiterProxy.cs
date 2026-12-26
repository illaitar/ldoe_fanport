// PORTED_CLASS: Unity.TokenStorage.GoogleAndroid.MaybeKeyValueArrayAwaiterProxy
using System.Collections.Generic;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Maybe;
using UnityEngine;

namespace Unity.TokenStorage.GoogleAndroid
{
    public class MaybeKeyValueArrayAwaiterProxy : AndroidJavaProxy
    {
        private readonly Awaiter<IEither<string, IMaybe<Dictionary<string, string>>>> _awaiter;

        // PORTED_RVA: 0x8c5f6a0
        public IAwaiter<IEither<string, IMaybe<Dictionary<string, string>>>> Awaiter => _awaiter;

        // PORTED_RVA: 0x8c5f354
        public MaybeKeyValueArrayAwaiterProxy(Awaiter<IEither<string, IMaybe<Dictionary<string, string>>>> awaiter)
            : base("com.kfg.storage.blockstore.api.MaybeKeyValueArrayAwaiter")
        {
            _awaiter = awaiter;
        }

        // PORTED_RVA: 0x8c5f6a8
        public void Complete()
        {
            _awaiter.Complete(new Right<string, IMaybe<Dictionary<string, string>>>(new Nothing<Dictionary<string, string>>()));
        }

        // PORTED_RVA: 0x8c5f78c
        public void Complete(AndroidJavaObject[] result)
        {
            var dictionary = new Dictionary<string, string>();
            for (int i = 0; i < result.Length; i++)
            {
                var item = result[i];
                string key = item.Get<string>("key");
                string value = item.Get<string>("value");
                dictionary[key] = value;
            }

            _awaiter.Complete(new Right<string, IMaybe<Dictionary<string, string>>>(new Just<Dictionary<string, string>>(dictionary)));
        }

        // PORTED_RVA: 0x8c5f98c
        public void Fail(string message)
        {
            _awaiter.Complete(new Left<string, IMaybe<Dictionary<string, string>>>(message));
        }
    }
}
