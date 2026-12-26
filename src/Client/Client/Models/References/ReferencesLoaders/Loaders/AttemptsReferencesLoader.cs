// PORTED_CLASS: Client.Models.References.ReferencesLoaders.Loaders.AttemptsReferencesLoader

using System;
using System.Collections.Generic;
using Assets.Core.Manager;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.References;

namespace Client.Models.References.ReferencesLoaders.Loaders
{
    public class AttemptsReferencesLoader : IReferencesLoader
    {
        private readonly IReferencesLoader _loader;
        private readonly int _maxAttempts;

        // PORTED_RVA: 0x4b4127c
        public AttemptsReferencesLoader(IReferencesLoader loader, int maxAttempts)
        {
            _loader = loader;
            _maxAttempts = maxAttempts;
        }

        // PORTED_RVA: 0x4b412b8
        public async IAwaiter<IEither<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>> Load()
        {
            string error = string.Empty;
            for (int attempt = 0; attempt < _maxAttempts; attempt++)
            {
                IEither<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>> result = await _loader.Load();
                if (result.IsRight)
                {
                    return new Right<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>(
                        new ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>(
                            result.AsRight.Item1,
                            result.AsRight.Item2,
                            result.AsRight.Item3 + attempt));
                }
                error = result.AsLeft;
            }
            return new Left<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>(error);
        }

        // PORTED_RVA: 0x4b41384
        public IAwaiter<References> CreateReferences(IReferences syncReferences, IGameManagerContext context, IDictionary<string, object> repositories, ReferencesAssetsContainer container)
        {
            return _loader.CreateReferences(syncReferences, context, repositories, container);
        }
    }
}
