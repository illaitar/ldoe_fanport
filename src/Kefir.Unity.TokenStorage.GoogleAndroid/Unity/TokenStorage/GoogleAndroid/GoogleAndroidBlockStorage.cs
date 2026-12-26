// PORTED_CLASS: Unity.TokenStorage.GoogleAndroid.GoogleAndroidBlockStorage
using System;
using System.Collections.Generic;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Maybe;
using Framework.Core.Unit;
using Unity.TokenStorage.Core;
using UnityEngine;

namespace Unity.TokenStorage.GoogleAndroid
{
    public class GoogleAndroidBlockStorage : IDataStorage
    {
        private readonly AndroidJavaObject _javaBlockStoreObject;

        // PORTED_RVA: 0x8c5eb80
        public GoogleAndroidBlockStorage()
        {
            var unityBridge = new AndroidJavaClass("com.kfg.storage.blockstore.api.UnityBridge");
            unityBridge.CallStatic("getMainThread");
            var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            var currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
            _javaBlockStoreObject = new AndroidJavaObject("com.kfg.storage.blockstore.api.BlockStore", currentActivity);
        }

        // PORTED_RVA: 0x8c5edc0
        public IAwaiter<IEither<string, Unit>> Put(string key, string value)
        {
            var proxy = new UnitOrErrorAwaiterProxy(new Awaiter<IEither<string, Unit>>());
            _javaBlockStoreObject.Call("Write", key, value, proxy);
            return proxy.Awaiter;
        }

        // PORTED_RVA: 0x8c5f008
        public IAwaiter<IEither<string, IMaybe<string>>> Get(string key)
        {
            var proxy = new MaybeStringOrErrorAwaiterProxy(new Awaiter<IEither<string, IMaybe<string>>>());
            _javaBlockStoreObject.Call("Read", key, proxy);
            return proxy.Awaiter;
        }

        // PORTED_RVA: 0x8c5f210
        public IAwaiter<IEither<string, IMaybe<Dictionary<string, string>>>> GetAll()
        {
            var proxy = new MaybeKeyValueArrayAwaiterProxy(new Awaiter<IEither<string, IMaybe<Dictionary<string, string>>>>());
            _javaBlockStoreObject.Call("ReadAll", proxy);
            return proxy.Awaiter;
        }

        // PORTED_RVA: 0x8c5f3e0
        public IAwaiter<IEither<string, Unit>> Delete(string key)
        {
            var proxy = new UnitOrErrorAwaiterProxy(new Awaiter<IEither<string, Unit>>());
            _javaBlockStoreObject.Call("Delete", key, proxy);
            return proxy.Awaiter;
        }

        // PORTED_RVA: 0x8c5f55c
        public IAwaiter<IEither<string, Unit>> DeleteAll()
        {
            var proxy = new UnitOrErrorAwaiterProxy(new Awaiter<IEither<string, Unit>>());
            _javaBlockStoreObject.Call("DeleteAll", proxy);
            return proxy.Awaiter;
        }
    }
}
