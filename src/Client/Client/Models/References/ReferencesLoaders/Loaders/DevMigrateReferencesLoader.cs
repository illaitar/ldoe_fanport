// PORTED_CLASS: Client.Models.References.ReferencesLoaders.Loaders.DevMigrateReferencesLoader

using System;
using System.Collections.Generic;
using System.IO;
using Assets.Core.Helpers;
using Assets.Core.Manager;
using fastJSON;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.References;
using UnityEngine;
using Utils;

namespace Client.Models.References.ReferencesLoaders.Loaders
{
    public class DevMigrateReferencesLoader : IReferencesLoader
    {
        private readonly IReferencesLoader _loader;

        // PORTED_RVA: 0x4b42580
        public DevMigrateReferencesLoader(IReferencesLoader loader)
        {
            _loader = loader;
        }

        // PORTED_RVA: 0x4b425b0
        private IDictionary<string, object> DevMigrateRepositories(IDictionary<string, object> repositories)
        {
            UiTestSettingsContainer.CallOnDevMigrateRepositories(repositories);
            if (Options.IsSupportBuild && File.Exists(Application.streamingAssetsPath + "/player.json"))
            {
                IDictionary<string, object> playerFile = (IDictionary<string, object>)JSON.Parse(File.ReadAllText(Application.streamingAssetsPath + "/player.json"), false);
                IDictionary<string, object> playerNode = (IDictionary<string, object>)playerFile["player"];
                playerNode["socket_uid"] = "";
                playerNode["socket_auth"] = "";
                repositories["player"] = playerFile;
            }
            return repositories;
        }

        // PORTED_RVA: 0x4b42974
        public async IAwaiter<IEither<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>> Load()
        {
            IEither<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>> result = await _loader.Load();
            if (result.IsLeft)
            {
                return result;
            }
            return new Right<string, ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>>(
                new ValueTuple<IDictionary<string, object>, ReferencesAssetsContainer, int>(
                    DevMigrateRepositories(result.AsRight.Item1),
                    result.AsRight.Item2,
                    result.AsRight.Item3));
        }

        // PORTED_RVA: 0x4b42a3c
        public IAwaiter<References> CreateReferences(IReferences syncReferences, IGameManagerContext context, IDictionary<string, object> repositories, ReferencesAssetsContainer container)
        {
            return _loader.CreateReferences(syncReferences, context, repositories, container);
        }
    }
}
