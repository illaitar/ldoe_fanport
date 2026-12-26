// PORTED_CLASS: Client.Models.References.ReferencesLoaders.Loaders.MobileLocalReferencesLoader

using System;
using System.Collections.Generic;
using Assets.Core.Manager;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.References;
using UnityEngine;

namespace Client.Models.References.ReferencesLoaders.Loaders
{
    public class MobileLocalReferencesLoader : IReferencesLoader
    {
        private IDictionary<string, object> _loadedRepositories;

        // PORTED_RVA: 0x4b44bdc
        public MobileLocalReferencesLoader()
        {
            _loadedRepositories = EmptyRaw.Default;
        }

        // PORTED_RVA: 0x4b44a94
        public async IAwaiter<IEither<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>> Load()
        {
            _loadedRepositories = ReferencesHelper.GetRepositoriesFromResponse(global::UnityEngine.Resources.Load<TextAsset>("r14").bytes);
            ReferencesAssetsContainer container = await ReferencesHelper.LoadAssetsReferencesContainer();
            return new Right<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>(
                new ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>(_loadedRepositories, container, 0));
        }

        // PORTED_RVA: 0x4b44b5c
        public IAwaiter<References> CreateReferences(IReferences syncReferences, IGameManagerContext context, IDictionary<string, object> repositories, ReferencesAssetsContainer container)
        {
            return ReferencesHelper.FillReferences(new References(syncReferences), context, repositories, container);
        }
    }
}
