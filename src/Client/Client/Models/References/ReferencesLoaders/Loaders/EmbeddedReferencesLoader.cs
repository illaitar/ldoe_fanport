// PORTED_CLASS: Client.Models.References.ReferencesLoaders.Loaders.EmbeddedReferencesLoader

using System;
using System.Collections.Generic;
using System.IO;
using Assets.Core.Manager;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.References;

namespace Client.Models.References.ReferencesLoaders.Loaders
{
    public class EmbeddedReferencesLoader : IReferencesLoader
    {
        private readonly byte[] _data;
        private readonly string _checksum;
        private readonly string _storeDirectory;

        // PORTED_RVA: 0x4b43bd8
        public EmbeddedReferencesLoader(byte[] data, string checksum, string storeDirectory)
        {
            _data = data;
            _checksum = checksum;
            _storeDirectory = storeDirectory;
        }

        // PORTED_RVA: 0x4b43c38
        public async IAwaiter<IEither<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>> Load()
        {
            ReferencesAssetsContainer container = await ReferencesHelper.LoadAssetsReferencesContainer();
            if (!DataUtility.Checksum(_data, _checksum))
            {
                return new Left<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>(
                    "wrong_checksum: the references embedded into the build do not match reference_checksum of the embedded config");
            }
            string decompressedPath = Path.Combine(_storeDirectory, _checksum + ".refs.dec");
            string indexPath = Path.Combine(_storeDirectory, _checksum + ".refs.idx");
            if (ChunkedReferencesDiskStoreLoader.TryBuildRepositoriesFromDiskStore(
                _data,
                decompressedPath,
                indexPath,
                out IDictionary<string, object> repositories,
                out bool isFormatMismatch,
                out string error,
                "embedded references"))
            {
                return new Right<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>(
                    new ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>(repositories, container, 0));
            }
            if (isFormatMismatch)
            {
                return new Left<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>(
                    "References format mismatch: " + error);
            }
            return new Right<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>(
                new ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>(
                    ReferencesHelper.GetRepositoriesFromResponse(_data), container, 0));
        }

        // PORTED_RVA: 0x4b43d00
        public IAwaiter<References> CreateReferences(IReferences syncReferences, IGameManagerContext context, IDictionary<string, object> repositories, ReferencesAssetsContainer container)
        {
            return ReferencesHelper.FillReferences(new References(syncReferences), context, repositories, container);
        }
    }
}
