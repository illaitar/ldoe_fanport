// PORTED_CLASS: Client.Models.References.ReferencesLoaders.Loaders.ReferencesLoader

using System;
using System.Collections.Generic;
using System.IO;
using Assets.Core.Manager;
using Assets.Core.Manager.Requests;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.References;
using UnityEngine;

namespace Client.Models.References.ReferencesLoaders.Loaders
{
    public class ReferencesLoader : IReferencesLoader
    {
        private readonly GameManager _manager;
        private readonly List<string> _referenceUrls;
        private readonly string _checksum;
        private readonly float _timeOut;
        private int _referenceIndex;
        private int _countError;
        private static readonly string PathToCachedReferences;

        // PORTED_RVA: 0x4b47340
        static ReferencesLoader()
        {
            PathToCachedReferences = Path.Combine(Application.persistentDataPath, "72b993c2dc36a0949b7e4f725450a9ec.bytes");
        }

        // PORTED_RVA: 0x4b46f90
        public ReferencesLoader(GameManager manager, List<string> referenceUrls, string checksum, float timeOut)
        {
            _manager = manager;
            _referenceUrls = referenceUrls;
            _checksum = checksum;
            _timeOut = timeOut;
            _referenceIndex = 0;
        }

        // PORTED_RVA: 0x4b47008
        public static void ClearCachedReferences()
        {
            File.Delete(Path.Combine(Application.persistentDataPath, "72b993c2dc36a0949b7e4f725450a9ec.bytes"));
        }

        // PORTED_RVA: 0x4b470b0
        // PORTED_RVA: 0x4b47410
        public async IAwaiter<IEither<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>> Load()
        {
            ReferencesAssetsContainer container = await ReferencesHelper.LoadAssetsReferencesContainer();
            if (File.Exists(PathToCachedReferences))
            {
                byte[] bytes = await File.ReadAllBytesAsync(PathToCachedReferences);
                if (DataUtility.Checksum(bytes, _checksum))
                {
                    string decPath = Path.Combine(Application.persistentDataPath, _checksum + ".refs.dec");
                    string idxPath = Path.Combine(Application.persistentDataPath, _checksum + ".refs.idx");
                    if (ChunkedReferencesDiskStoreLoader.TryBuildRepositoriesFromDiskStore(bytes, decPath, idxPath, out IDictionary<string, object> repositories, out bool isFormatMismatch, out string error, "chunked references"))
                    {
                        return new Right<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>(
                            new ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>(repositories, container, 0));
                    }

                    if (isFormatMismatch)
                    {
                        return new Left<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>("References format mismatch: " + error);
                    }

                    return new Right<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>(
                        new ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>(ReferencesHelper.GetRepositoriesFromResponse(bytes), container, 0));
                }
            }

            return await LoadRemotely(container);
        }

        // PORTED_RVA: 0x4b4717c
        public static void ResetCache()
        {
            ReferencesHelper.ResetCacheResponse(PathToCachedReferences);
        }

        // PORTED_RVA: 0x4b471d8
        // PORTED_RVA: 0x4b47ea8
        private async IAwaiter<IEither<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>> LoadRemotely(ReferencesAssetsContainer container)
        {
            string url = _referenceUrls[_referenceIndex++ % _referenceUrls.Count];
            GetByteRequest request = (GetByteRequest)await _manager.RequestManager.SendGetBytesRequest(_timeOut, url, null, null, false);
            string reqError = request.GetError();
            if (!string.IsNullOrEmpty(reqError))
            {
                return new Left<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>(reqError);
            }

            byte[] response = request.GetByteResponse();
            ReferencesHelper.CacheResponse(PathToCachedReferences, response);
            string decPath = Path.Combine(Application.persistentDataPath, _checksum + ".refs.dec");
            string idxPath = Path.Combine(Application.persistentDataPath, _checksum + ".refs.idx");
            if (ChunkedReferencesDiskStoreLoader.TryBuildRepositoriesFromDiskStore(response, decPath, idxPath, out IDictionary<string, object> repositories, out bool isFormatMismatch, out string error, "chunked references"))
            {
                return new Right<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>(
                    new ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>(repositories, container, 0));
            }

            if (isFormatMismatch)
            {
                return new Left<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>("References format mismatch: " + error);
            }

            try
            {
                IEither<string, IDictionary<string, object>> parsed = ReferencesHelper.ParseResponse(response, _checksum);
                if (parsed.IsLeft)
                {
                    return new Left<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>(parsed.AsLeft);
                }

                return new Right<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>(
                    new ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>(parsed.AsRight, container, 0));
            }
            catch (Exception ex)
            {
                return new Left<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>(ex.ToString());
            }
        }

        // PORTED_RVA: 0x4b472c0
        public IAwaiter<References> CreateReferences(IReferences syncReferences, IGameManagerContext context, IDictionary<string, object> repositories, ReferencesAssetsContainer container)
        {
            return ReferencesHelper.FillReferences(new References(syncReferences), context, repositories, container);
        }
    }
}
