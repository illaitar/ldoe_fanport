// PORTED_CLASS: Client.Models.References.ReferencesLoaders.Loaders.UITestRemoteNoCachedReferencesLoader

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
    public class UITestRemoteNoCachedReferencesLoader : IReferencesLoader
    {
        private readonly GameManager _manager;
        private readonly List<string> _referenceUrls;
        private readonly string _checksum;
        private readonly float _timeOut;
        private int _referenceIndex;

        // PORTED_RVA: 0x4b49184
        public UITestRemoteNoCachedReferencesLoader(GameManager manager, List<string> referenceUrls, string checksum, float timeOut)
        {
            _manager = manager;
            _referenceUrls = referenceUrls;
            _checksum = checksum;
            _timeOut = timeOut;
            _referenceIndex = 0;
        }

        // PORTED_RVA: 0x4b491fc
        // PORTED_RVA: 0x4b49348
        public async IAwaiter<IEither<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>> Load()
        {
            ReferencesAssetsContainer container = await ReferencesHelper.LoadAssetsReferencesContainer();
            string url = _referenceUrls[_referenceIndex++ % _referenceUrls.Count];
            GetByteRequest request = (GetByteRequest)await _manager.RequestManager.SendGetBytesRequest(_timeOut, url, null, null, false);
            string reqError = request.GetError();
            if (!string.IsNullOrEmpty(reqError))
            {
                return new Left<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>(reqError);
            }

            byte[] response = request.GetByteResponse();
            if (!DataUtility.Checksum(response, _checksum))
            {
                return new Left<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>("wrong_checksum");
            }

            string decPath = Path.Combine(Application.persistentDataPath, _checksum + ".refs.dec");
            string idxPath = Path.Combine(Application.persistentDataPath, _checksum + ".refs.idx");
            if (ChunkedReferencesDiskStoreLoader.TryBuildRepositoriesFromDiskStore(response, decPath, idxPath, out IDictionary<string, object> repositories, out bool isFormatMismatch, out string error, "UITest chunked references"))
            {
                return new Right<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>(
                    new ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>(repositories, container, 0));
            }

            if (isFormatMismatch)
            {
                return new Left<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>("References format mismatch: " + error);
            }

            IEither<string, IDictionary<string, object>> parsed = ReferencesHelper.ParseResponse(response, _checksum);
            if (parsed.IsLeft)
            {
                return new Left<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>(parsed.AsLeft);
            }

            return new Right<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>(
                new ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>(parsed.AsRight, container, 0));
        }

        // PORTED_RVA: 0x4b492c8
        public IAwaiter<References> CreateReferences(IReferences syncReferences, IGameManagerContext context, IDictionary<string, object> repositories, ReferencesAssetsContainer container)
        {
            return ReferencesHelper.FillReferences(new References(syncReferences), context, repositories, container);
        }
    }
}
