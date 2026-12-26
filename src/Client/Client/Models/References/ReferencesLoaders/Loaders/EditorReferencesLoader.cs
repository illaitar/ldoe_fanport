// PORTED_CLASS: Client.Models.References.ReferencesLoaders.Loaders.EditorReferencesLoader

using System;
using System.Collections.Generic;
using Assets.Core.Manager;
using Client.Models.References.ReferencesLoaders.UnityCached;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.References;

namespace Client.Models.References.ReferencesLoaders.Loaders
{
    public class EditorReferencesLoader : IReferencesLoader
    {
        // PORTED_RVA: 0x4b43598
        public EditorReferencesLoader()
        {
        }

        // PORTED_RVA: 0x4b43198
        public async IAwaiter<IEither<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>> Load()
        {
            IDictionary<string, object> repositories = await UnityCacheReferencesLoader.Load();
            ReferencesAssetsContainer container = await ReferencesHelper.LoadAssetsReferencesContainer();
            return new Right<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>(
                new ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>(repositories, container, 0));
        }

        // PORTED_RVA: 0x4b43250
        public IAwaiter<References> CreateReferences(IReferences syncReferences, IGameManagerContext context, IDictionary<string, object> repositories, ReferencesAssetsContainer container)
        {
            if (CheckToUpdateReferences(UnityCacheReferencesLoader.UpdatedReferences))
            {
                References instance = References.Instance;
                instance.UpdatePlayerNode(context, UnityCacheReferencesLoader.UpdatedReferences);
                return CompletedAwaiter.Of(instance);
            }
            return ReferencesHelper.FillReferences(new References(syncReferences), context, repositories, container);
        }

        // PORTED_RVA: 0x4b43394
        private bool CheckToUpdateReferences(IDictionary<string, object> repositories)
        {
            return References.Instance != null && repositories.Count == 1;
        }
    }
}
