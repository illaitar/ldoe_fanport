// PORTED_CLASS: Client.Models.References.ReferencesLoaders.Loaders.OverriddenReferencesLoader

using System;
using System.Collections.Generic;
using System.IO;
using Assets.Core.Manager;
using Client.Models.References.ReferencesLoaders.EditorJSONLoader;
using fastJSON;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.References;

namespace Client.Models.References.ReferencesLoaders.Loaders
{
    public class OverriddenReferencesLoader : IReferencesLoader
    {
        private readonly IReferencesLoader _loader;
        private readonly string _overriddenReferencesRootPath;

        // PORTED_RVA: 0x4b457dc
        public OverriddenReferencesLoader(IReferencesLoader loader, string overriddenReferencesRootPath)
        {
            _loader = loader;
            _overriddenReferencesRootPath = overriddenReferencesRootPath;
        }

        // PORTED_RVA: 0x4b45820
        // PORTED_RVA: 0x4b45bd8
        public async IAwaiter<IEither<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>> Load()
        {
            IEither<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>> response = await _loader.Load();
            string path = _overriddenReferencesRootPath + "references.json";
            if (File.Exists(path))
            {
                try
                {
                    IDictionary<string, object> attributes = JSON.Parse(File.ReadAllText(path), true) as IDictionary<string, object>;
                    IDictionary<string, object> overridden = await new JsonReferencesLoader(_overriddenReferencesRootPath).LoadAsync(attributes);
                    ClearAuthData(overridden);
                    foreach (KeyValuePair<string, object> item in overridden)
                    {
                        if (response.AsRight.Item1.ContainsKey(item.Key))
                        {
                            response.AsRight.Item1[item.Key] = item.Value;
                        }
                    }
                }
                catch (Exception)
                {
                }
            }

            return response;
        }

        // PORTED_RVA: 0x4b458ec
        private void ClearAuthData(IDictionary<string, object> references)
        {
            if (references.TryGetValue("player", out object playerObj) &&
                playerObj is IDictionary<string, object> playerDict &&
                playerDict.TryGetValue("player", out object innerObj) &&
                innerObj is IDictionary<string, object> innerDict)
            {
                if (innerDict.ContainsKey("socket_uid"))
                {
                    innerDict["socket_uid"] = "";
                }

                if (innerDict.ContainsKey("socket_auth"))
                {
                    innerDict["socket_auth"] = "";
                }
            }
        }

        // PORTED_RVA: 0x4b45b04
        IAwaiter<References> IReferencesLoader.CreateReferences(IReferences syncReferences, IGameManagerContext context, IDictionary<string, object> repositories, ReferencesAssetsContainer container)
        {
            return _loader.CreateReferences(syncReferences, context, repositories, container);
        }
    }
}
